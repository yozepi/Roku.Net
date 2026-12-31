using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace yozepi.Roku.Infrastructure
{
    internal static class WifiUtils
    {
        /// <summary>
        /// Gets the IPv4 addresses of the Wi-Fi adapters that are connected.
        /// </summary>
        public static IEnumerable<IPAddress> ConnectedAddresses(IEnumerable<NetworkInterface> adapters)
        {
            return adapters
                .Where(a => a.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 && a.OperationalStatus == OperationalStatus.Up)
                .SelectMany(a => a.GetIPProperties().UnicastAddresses)
                .Select(u => u.Address)
                .Where(address => address.AddressFamily == AddressFamily.InterNetwork);
        }
    }
}
