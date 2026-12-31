using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using yozepi.Roku.Infrastructure;

namespace yozepi.Roku
{
    /// <summary>
    /// The result of a command, such as a keypress or an application launch.
    /// </summary>
    public class CommandResponse : ICommandResponse
    {
        internal CommandResponse(IRokuResponse rokuResponse)
        {
            IsSuccess = rokuResponse.StatusCode == HttpStatusCode.OK;
            StatusCode = rokuResponse.StatusCode;
            StatusDescription = rokuResponse.StatusDescription;
        }

        /// <inheritdoc/>
        public bool IsSuccess { get; }

        /// <inheritdoc/>
        public HttpStatusCode StatusCode { get; }

        /// <inheritdoc/>
        public string StatusDescription { get; }

    }
}
