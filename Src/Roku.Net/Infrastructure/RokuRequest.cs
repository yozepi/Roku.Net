using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace yozepi.Roku.Infrastructure
{
    internal class RokuRequest : IRokuRequest
    {
        // Shared because a client per request would exhaust the available sockets.
        private static readonly HttpClient _sharedClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        private readonly HttpClient _client;

        public RokuRequest()
            : this(_sharedClient)
        { }

        //This constructor is used internally for unit testing.
        internal RokuRequest(HttpClient client)
        {
            _client = client;
        }

        public async Task<IRokuResponse> GetResponseAsync(string url, string method)
        {
            using (var request = new HttpRequestMessage(new HttpMethod(method), url))
            {
                if (request.Method == HttpMethod.Post)
                {
                    // Without content, some platforms leave out the Content-Length header.
                    request.Content = new ByteArrayContent(new byte[0]);
                }

                try
                {
                    // SendAsync reads the whole body, so the timeout covers it too.
                    var response = await _client.SendAsync(request);
                    return new RokuResponse(response, await response.Content.ReadAsStreamAsync());
                }
                catch (OperationCanceledException ex)
                {
                    // HttpClient reports a timeout as a cancellation, and nothing else can cancel this request.
                    throw new HttpRequestException($"The Roku did not respond within {_client.Timeout.TotalSeconds} seconds.", ex);
                }
            }
        }
    }
}
