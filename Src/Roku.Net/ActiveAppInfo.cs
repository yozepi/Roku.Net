using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Xml.Serialization;

namespace yozepi.Roku
{
    /// <summary>
    /// The result of a call to <see cref="IRokuRemote.GetActiveAppAsync"/>.
    /// See the <see href="https://developer.roku.com/dev/docs/external-control-api">Roku External Control Protocol documentation</see>.
    /// </summary>
    [XmlRoot("active-app")]
    public class ActiveAppInfo: ICommandResponse
    {
        /// <summary>
        /// The application currently running on the Roku. Null if the request was not successful.
        /// </summary>
        /// <remarks>
        /// How the Home screen is reported depends on the Roku software version. Newer versions return an application
        /// whose <see cref="RokuApp.AppType"/> is "home". Older versions return an application with an Id of 0 and the text "Roku".
        /// </remarks>
        [XmlElement("app")]
        public RokuApp App { get; set; }

        /// <summary>
        /// The screensaver currently showing, or null if there isn't one.
        /// </summary>
        [XmlElement("screensaver")]
        public RokuScreenSaver ScreenSaver { get; set; }

        /// <inheritdoc/>
        [XmlIgnore]
        public bool IsSuccess { get; internal set; }

        /// <inheritdoc/>
        [XmlIgnore]
        public HttpStatusCode StatusCode { get; internal set; }

        /// <inheritdoc/>
        [XmlIgnore]
        public string StatusDescription { get; internal set; }
    }
}
