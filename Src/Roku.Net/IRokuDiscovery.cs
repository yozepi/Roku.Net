using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace yozepi.Roku
{
    /// <summary>
    /// Used to discover Roku devices on your local network.
    /// See the <see href="https://developer.roku.com/dev/docs/external-control-api">Roku External Control Protocol documentation</see>.
    /// </summary>
    public interface IRokuDiscovery
    {
        /// <summary>
        /// Scans your local network over Wi-Fi and returns an <see cref="IRokuRemote"/> for each Roku found.
        /// </summary>
        /// <returns>The Rokus found, in no particular order. The list is empty if there are none.</returns>
        /// <remarks>
        /// Only connected Wi-Fi adapters are searched. On a computer that isn't using Wi-Fi the list is always empty;
        /// use <see cref="DiscoverAsync(IPAddress)"/> instead.
        ///
        /// Rokus that restrict external control are included, with an empty <see cref="IRokuRemote.Apps"/> list.
        /// See <see cref="RokuInfo.IsLimited"/>. Rokus that return any other error, or can't be reached, are left out.
        /// </remarks>
        Task<IList<IRokuRemote>> DiscoverAsync();

        /// <summary>
        /// Connects to the Roku at a known IP address, without scanning the network.
        /// </summary>
        /// <param name="rokuIp">The IP address of the Roku.</param>
        /// <returns>The Roku at that address, or null if it returned an error.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="rokuIp"/> is null.</exception>
        /// <exception cref="HttpRequestException">Nothing could be reached at that address, or it did not respond within 10 seconds.</exception>
        Task<IRokuRemote> DiscoverAsync(IPAddress rokuIp) ;

    }
}
