using Rssdp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using Rssdp.Infrastructure;
using yozepi.Roku.Infrastructure;

namespace yozepi.Roku
{
    /// <summary>
    /// Used to discover Roku devices on your local network.
    /// See the <see href="https://developer.roku.com/dev/docs/external-control-api">Roku External Control Protocol documentation</see>.
    /// </summary>
    public class RokuDiscovery : IRokuDiscovery
    {
        internal const string RokuSSDPSearchTarget = "roku:ecp";

        private Func<IEnumerable<ISsdpDeviceLocator>> _ssdpDeviceLocatorFactory;
        private IRokuRequestFactory _requestFactory;
        private Uri[] rokuIps;

        /// <summary>
        /// Creates an instance that searches the local network over Wi-Fi.
        /// </summary>
        public RokuDiscovery()
            : this(CreateWifiLocators, new RokuRequestFactory())
        { }

        //This constructor is used internally for unit testing.
        internal RokuDiscovery(Func<IEnumerable<ISsdpDeviceLocator>> ssdpDeviceLocatorFactory, IRokuRequestFactory requestFactory)
        {
            _ssdpDeviceLocatorFactory = ssdpDeviceLocatorFactory;
            _requestFactory = requestFactory;
        }

        private static IEnumerable<ISsdpDeviceLocator> CreateWifiLocators()
        {
            return WifiUtils.ConnectedAddresses(NetworkInterface.GetAllNetworkInterfaces()).Select(CreateLocator);
        }

        // Without a local address, the operating system picks the adapter and can choose a disconnected one.
        internal static ISsdpDeviceLocator CreateLocator(IPAddress localAddress)
        {
            return new SsdpDeviceLocator(new SsdpCommunicationsServer(new SocketFactory(localAddress.ToString())));
        }


        /// <inheritdoc/>
        public async Task<IList<IRokuRemote>> DiscoverAsync()
        {
            var deviceLocators = _ssdpDeviceLocatorFactory().ToArray();
            try
            {
                var foundDevices = await Task.WhenAll(deviceLocators.Select(l => l.SearchAsync(RokuSSDPSearchTarget)));
                rokuIps = foundDevices
                    .SelectMany(devices => devices)
                    .Select(d => d.DescriptionLocation)
                    .Distinct().ToArray();
            }

            finally
            {
                foreach (var asDisposable in deviceLocators.OfType<IDisposable>())
                    asDisposable.Dispose();
            }

            var rokus = new List<IRokuRemote>();
            foreach (var rokuIp in rokuIps)
            {
                try
                {
                    var rokuRemote = await BuildRokuDataAsync(rokuIp);
                    if (rokuRemote != null)
                    {
                        rokus.Add(rokuRemote);
                    }
                }
                catch (HttpRequestException)
                {
                    // One unreachable Roku shouldn't hide the others.
                }
            }

            return rokus;
        }

        /// <inheritdoc/>
        public async Task<IRokuRemote> DiscoverAsync(IPAddress rokuIp)
        {
            if (rokuIp == null)
                throw new ArgumentNullException("rokuIp");

            var rokuUri = new Uri($"http://{rokuIp}:8060", UriKind.Absolute);
            var rokuRemote = await BuildRokuDataAsync(rokuUri);
            return rokuRemote;
        }


        private async Task<IRokuRemote> BuildRokuDataAsync(Uri rokuUri)
        {
            var infoRequest = _requestFactory.Create();
            var appsRequest = _requestFactory.Create();

            using (var infoResponse = await infoRequest.GetResponseAsync(UrlUtils.DeviceInfoUrlFor(rokuUri), "GET"))
            using (var appsResponse = await appsRequest.GetResponseAsync(UrlUtils.AppsUrlFor(rokuUri), "GET"))
            {
                // Rokus in limited mode return their device info but refuse the application list.
                var appsForbidden = appsResponse.StatusCode == HttpStatusCode.Forbidden;

                if (infoResponse.StatusCode != HttpStatusCode.OK || (appsResponse.StatusCode != HttpStatusCode.OK && !appsForbidden))
                {
                    return null; //TODO: throw?
                }

                var result = new RokuRemote(
                    requestFactory: _requestFactory,
                    uri: rokuUri,
                    info: ConversionUtils.XmlToInstance<RokuInfo>(infoResponse.GetResponseStream()),
                    apps: appsForbidden
                        ? new List<RokuApp>()
                        : ConversionUtils.XmlToInstance<RokuAppContainer>(appsResponse.GetResponseStream()).Apps
                );
                return result;
            }
        }
    }
}
