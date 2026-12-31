using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;

namespace yozepi.Roku.Infrastructure
{
    internal class RokuResponse : IRokuResponse
    {
        private readonly HttpResponseMessage _httpResponse;
        private readonly Stream _content;

        internal RokuResponse(HttpResponseMessage httpResponse, Stream content)
        {
            _httpResponse = httpResponse;
            _content = content;
        }
        public HttpStatusCode StatusCode => _httpResponse.StatusCode;
        public string StatusDescription => _httpResponse.ReasonPhrase;
        public string ContentType => _httpResponse.Content.Headers.ContentType?.ToString() ?? string.Empty;
        public Stream GetResponseStream()
        {
            return _content;
        }

            #region IDisposable Support
        private bool _isDesposed = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!_isDesposed)
            {
                if (disposing)
                {
                    _httpResponse.Dispose();
                }

                _isDesposed = true;
            }
        }
        public void Dispose()
        {
            Dispose(true);
         }
        #endregion
    }
}
