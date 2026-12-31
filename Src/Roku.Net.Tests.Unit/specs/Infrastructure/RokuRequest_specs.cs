using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using yozepi.Roku.Infrastructure;

namespace Roku.Net.Tests.Unit.specs.Infrastructure
{
    [TestClass]
    public class RokuRequest_specs : nSpecTestHarness
    {
        [TestMethod]
        public void RokuRequestSpecs()
        {
            this.RunMySpecs();
        }

        void GetResponseAsync_Method()
        {
            string method = null;
            string reply = null;
            string sentHeaders = null;
            HttpStatusCode? statusCode = null;
            string statusDescription = null;
            string contentType = null;
            string body = null;

            before = () =>
            {
                method = "GET";
                reply = "HTTP/1.1 200 OK\r\nContent-Type: text/xml\r\nContent-Length: 7\r\nConnection: close\r\n\r\n<apps/>";
            };

            actAsync = async () =>
            {
                var listener = new TcpListener(IPAddress.Loopback, 0);
                listener.Start();
                try
                {
                    var server = RespondAsync(listener, reply);
                    using (var response = await new RokuRequest().GetResponseAsync(UrlFor(listener), method))
                    {
                        statusCode = response.StatusCode;
                        statusDescription = response.StatusDescription;
                        contentType = response.ContentType;
                        body = new StreamReader(response.GetResponseStream()).ReadToEnd();
                    }
                    sentHeaders = await server;
                }
                finally
                {
                    listener.Stop();
                }
            };

            it["should return the status, content type and body"] = () =>
            {
                sentHeaders.Should().StartWith("GET / HTTP/1.1");
                statusCode.Should().Be(HttpStatusCode.OK);
                statusDescription.Should().Be("OK");
                contentType.Should().Be("text/xml");
                body.Should().Be("<apps/>");
            };

            context["when the method is POST"] = () =>
            {
                before = () => method = "POST";

                it["should send an empty body"] = () =>
                {
                    sentHeaders.Should().StartWith("POST / HTTP/1.1");
                    sentHeaders.Should().Contain("Content-Length: 0");
                };
            };

            context["when the roku refuses the request"] = () =>
            {
                before = () => reply = "HTTP/1.1 403 Forbidden\r\nContent-Length: 0\r\nConnection: close\r\n\r\n";

                it["should return the error status instead of throwing"] = () =>
                {
                    statusCode.Should().Be(HttpStatusCode.Forbidden);
                    statusDescription.Should().Be("Forbidden");
                };
            };
        }

        void GetResponseAsync_Method_when_there_is_no_response()
        {
            TcpListener listener = null;

            before = () =>
            {
                listener = new TcpListener(IPAddress.Loopback, 0);
                listener.Start();
            };

            after = () => listener.Stop();

            it["should throw HttpRequestException if the connection is refused"] = () =>
            {
                var url = UrlFor(listener);
                listener.Stop();

                Func<Task> act = () => new RokuRequest().GetResponseAsync(url, "GET");

                act.ShouldThrow<HttpRequestException>();
            };

            it["should throw HttpRequestException if the request times out"] = () =>
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromMilliseconds(200) })
                {
                    Func<Task> act = () => new RokuRequest(client).GetResponseAsync(UrlFor(listener), "GET");

                    act.ShouldThrow<HttpRequestException>().WithInnerException<OperationCanceledException>();
                }
            };
        }

        static string UrlFor(TcpListener listener)
        {
            return $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/";
        }

        static async Task<string> RespondAsync(TcpListener listener, string reply)
        {
            using (var client = await listener.AcceptTcpClientAsync())
            {
                var stream = client.GetStream();
                var reader = new StreamReader(stream, Encoding.ASCII);
                var headers = new StringBuilder();
                string line;
                while (!string.IsNullOrEmpty(line = await reader.ReadLineAsync()))
                {
                    headers.AppendLine(line);
                }
                var bytes = Encoding.ASCII.GetBytes(reply);
                await stream.WriteAsync(bytes, 0, bytes.Length);
                return headers.ToString();
            }
        }
    }
}
