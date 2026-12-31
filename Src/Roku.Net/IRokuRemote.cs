using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace yozepi.Roku
{
    /// <summary>
    /// Controls a particular Roku.
    /// See the <see href="https://developer.roku.com/dev/docs/external-control-api">Roku External Control Protocol documentation</see>.
    /// </summary>
    /// <remarks>
    /// Use <see cref="IRokuDiscovery.DiscoverAsync()"/> to get an instance for each Roku on your local network.
    ///
    /// When a Roku refuses a request, the result's IsSuccess property is false; no exception is thrown.
    /// </remarks>
    public interface IRokuRemote
    {
        /// <summary>
        /// The applications installed on this Roku when it was discovered.
        /// Empty if the Roku refuses to share the list. See <see cref="RokuInfo.IsLimited"/>.
        /// </summary>
        IList<RokuApp> Apps { get;}

        /// <summary>
        /// Detailed information about the Roku and its capabilities, as of when it was discovered.
        /// </summary>
        RokuInfo Info { get;}

        /// <summary>
        /// The URL of the Roku device.
        /// </summary>
        Uri Url { get; }

        /// <summary>
        /// Gets the application currently running on this Roku.
        /// </summary>
        /// <returns>The active application. IsSuccess is true if the request was successful.</returns>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        Task<ActiveAppInfo> GetActiveAppAsync();

        /// <summary>
        /// Gets the icon for an application.
        /// </summary>
        /// <param name="appId">The Roku application Id.</param>
        /// <returns>The icon. IsSuccess is true if the request was successful.</returns>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        /// <remarks>
        /// Refused if the Roku restricts external control. See <see cref="RokuInfo.IsLimited"/>.
        /// </remarks>
        Task<AppIcon> GetAppIconAsync(int appId);

        /// <summary>
        /// Presses and holds a key.
        /// </summary>
        /// <param name="key">The key to send to the Roku.</param>
        /// <returns>The outcome of the command. IsSuccess is true if the Roku accepted it.</returns>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        /// <remarks>
        /// Similar to pressing and holding the equivalent key on a Roku remote.
        /// The Roku behaves as though the key is held until <see cref="KeyUpAsync"/> is called.
        ///
        /// Refused if the Roku restricts external control. See <see cref="RokuInfo.IsLimited"/>.
        /// </remarks>
        Task<ICommandResponse> KeyDownAsync(CommandKeys key);

        /// <summary>
        /// Presses and holds a character key while an on-screen keyboard is showing.
        /// </summary>
        /// <param name="key">The character to send to the Roku.</param>
        /// <returns>The outcome of the command. IsSuccess is true if the Roku accepted it.</returns>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        /// <remarks>
        /// Similar to pressing and holding the equivalent key on a Roku remote.
        /// The Roku behaves as though the key is held until <see cref="KeyUpAsync"/> is called.
        ///
        /// Refused if the Roku restricts external control. See <see cref="RokuInfo.IsLimited"/>.
        /// </remarks>
        Task<ICommandResponse> KeyDownAsync(char key);

        /// <summary>
        /// Releases the key held by the last successful KeyDownAsync call.
        /// </summary>
        /// <returns>The outcome of the command. IsSuccess is true if the Roku accepted it.</returns>
        /// <exception cref="InvalidOperationException">No key is being held.</exception>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        Task<ICommandResponse> KeyUpAsync();

        /// <summary>
        /// Presses and releases a key.
        /// </summary>
        /// <param name="key">The key to send to the Roku.</param>
        /// <returns>The outcome of the command. IsSuccess is true if the Roku accepted it.</returns>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        /// <remarks>
        /// Similar to pressing and releasing the equivalent key on a Roku remote.
        ///
        /// Refused if the Roku restricts external control. See <see cref="RokuInfo.IsLimited"/>.
        /// </remarks>
        Task<ICommandResponse> KeypressAsync(CommandKeys key);

        /// <summary>
        /// Presses and releases a character key while an on-screen keyboard is showing.
        /// </summary>
        /// <param name="key">The character to send to the Roku.</param>
        /// <returns>The outcome of the command. IsSuccess is true if the Roku accepted it.</returns>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        /// <remarks>
        /// Similar to pressing and releasing the equivalent key on a Roku remote.
        ///
        /// Refused if the Roku restricts external control. See <see cref="RokuInfo.IsLimited"/>.
        /// </remarks>
        Task<ICommandResponse> KeypressAsync(char key);

        /// <summary>
        /// Launches an application on the Roku.
        /// </summary>
        /// <param name="appId">The Roku application Id. See <see cref="Apps"/>.</param>
        /// <returns>The outcome of the command. IsSuccess is true if the Roku accepted it.</returns>
        /// <exception cref="HttpRequestException">The Roku could not be reached, or did not respond within 10 seconds.</exception>
        Task<ICommandResponse> LaunchAppAsync(int appId);
    }
}