using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using yozepi.Roku.Infrastructure;

namespace yozepi.Roku
{
    /// <summary>
    /// The result of a call to <see cref="IRokuRemote.GetAppIconAsync(int)"/>.
    /// See the <see href="https://developer.roku.com/dev/docs/external-control-api">Roku External Control Protocol documentation</see>.
    /// </summary>
    public class AppIcon: ICommandResponse
    {
        internal AppIcon(int appId, string contentType, byte[] image, IRokuResponse rokuResponse)
            :this(rokuResponse)
        {
            this.AppId = appId;
            this.ContentType = contentType;
            this.Image = image;
        }

        internal AppIcon(IRokuResponse rokuResponse)
        {
            IsSuccess = rokuResponse.StatusCode == HttpStatusCode.OK;
            StatusCode = rokuResponse.StatusCode;
            StatusDescription = rokuResponse.StatusDescription;
        }

        /// <summary>
        /// The Roku application Id the icon belongs to. 0 if the request was not successful.
        /// </summary>
        public int AppId { get; private set; }

        /// <summary>
        /// The content type of the image, such as "image/jpeg". Null if the request was not successful.
        /// </summary>
        public string ContentType { get; private set; }

        /// <summary>
        /// The image data. Null if the request was not successful.
        /// </summary>
        public byte[] Image { get; private set; }

        /// <inheritdoc/>
        public bool IsSuccess { get; internal set; }

        /// <inheritdoc/>
        public HttpStatusCode StatusCode { get; internal set; }

        /// <inheritdoc/>
        public string StatusDescription { get; internal set; }
    }
}
