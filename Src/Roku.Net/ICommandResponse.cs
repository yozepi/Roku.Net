using System.Net;

namespace yozepi.Roku
{
    /// <summary>
    /// The outcome of a request sent to a Roku.
    /// </summary>
    public interface ICommandResponse
    {
        /// <summary>
        /// True if the Roku answered with HTTP status 200 (OK).
        /// </summary>
        bool IsSuccess { get; }

        /// <summary>
        /// The HTTP status code returned by the Roku.
        /// A Roku that restricts external control may return 403 (Forbidden). See <see cref="RokuInfo.IsLimited"/>.
        /// </summary>
        HttpStatusCode StatusCode { get; }

        /// <summary>
        /// The HTTP status description returned by the Roku.
        /// </summary>
        string StatusDescription { get; }
    }
}