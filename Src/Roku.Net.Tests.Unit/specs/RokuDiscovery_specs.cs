using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Roku.Net.Tests.Unit;
using Rssdp;
using Rssdp.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using yozepi.Roku;
using yozepi.Roku.Infrastructure;
using FluentAssertions;

namespace Roku.Net.Tests.Unit.specs
{
    [TestClass]
    public class RokuDiscovery_specs : nSpecTestHarness
    {
        [TestMethod]
        public void RokuDiscoverySpecs()
        {
            this.RunMySpecs();
        }

        RokuDiscovery subject;

        Mock<ISsdpDeviceLocator> deviceLocator = null;
        List<ISsdpDeviceLocator> deviceLocators = null;
        Mock<IRokuRequestFactory> requestFactory = null;
        Mock<IRokuRequest> rokuRequest = null;

        string roku1 = "http://198.1.0.1";
        string roku2 = "http://198.1.0.2";

        void DiscoverAsync_Method()
        {
            IList<IRokuRemote> results = null;

            it["should return a list of roku devices discovered on the local network"] = () =>
            {
                results.Count.Should().Be(2);
            };

            context["when a roku is in limited mode"] = () =>
            {
                before = () =>
                {
                    rokuRequest.Setup(m => m.GetResponseAsync(UrlUtils.DeviceInfoUrlFor(new Uri(roku2)), "GET"))
                        .ReturnsAsync(() => TestHelper.BuildRokuResponse("DeviceInfoLimited.xml"));
                    rokuRequest.Setup(m => m.GetResponseAsync(UrlUtils.AppsUrlFor(new Uri(roku2)), "GET"))
                        .ReturnsAsync(() => TestHelper.BuildRokuResponse(statusCode: HttpStatusCode.Forbidden));
                };

                it["should include it, flagged as limited, with an empty app list"] = () =>
                {
                    results.Count.Should().Be(2);
                    results[0].Info.IsLimited.Should().BeFalse();
                    results[0].Apps.Should().NotBeEmpty();
                    results[1].Info.IsLimited.Should().BeTrue();
                    results[1].Info.FriendlyDeviceName.Should().Be("Roku Express");
                    results[1].Apps.Should().BeEmpty();
                };
            };

            context["when the app list fails for another reason"] = () =>
            {
                before = () =>
                    rokuRequest.Setup(m => m.GetResponseAsync(UrlUtils.AppsUrlFor(new Uri(roku2)), "GET"))
                        .ReturnsAsync(() => TestHelper.BuildRokuResponse(statusCode: HttpStatusCode.InternalServerError));

                it["should skip that roku"] = () => results.Count.Should().Be(1);
            };

            context["when two adapters find the same rokus"] = () =>
            {
                before = () => deviceLocators.Add(deviceLocator.Object);

                it["should return each roku once"] = () => results.Count.Should().Be(2);
            };

            context["when there is no connected Wi-Fi adapter"] = () =>
            {
                before = () => deviceLocators.Clear();

                it["should return an empty list"] = () => results.Should().BeEmpty();
            };

            context["when a roku can't be reached"] = () =>
            {
                before = () =>
                    rokuRequest.Setup(m => m.GetResponseAsync(UrlUtils.DeviceInfoUrlFor(new Uri(roku1)), "GET"))
                        .ThrowsAsync(new HttpRequestException());

                it["should skip it and still return the others"] = () =>
                {
                    results.Count.Should().Be(1);
                    results[0].Url.Should().Be(new Uri(roku2));
                };
            };

            actAsync = async () =>
            {
                subject = new RokuDiscovery(() => deviceLocators, requestFactory.Object);
                results = await subject.DiscoverAsync();
            };

            before = () =>
            {
                InitializeMocks();
            };
        }

        void DiscoverAsync_Method_with_an_IP_address()
        {
            before = () => InitializeMocks();

            it["should throw if the roku can't be reached"] = () =>
            {
                rokuRequest.Setup(m => m.GetResponseAsync(It.IsAny<string>(), "GET"))
                    .ThrowsAsync(new HttpRequestException());
                subject = new RokuDiscovery(() => deviceLocators, requestFactory.Object);

                Func<Task> act = () => subject.DiscoverAsync(IPAddress.Parse("198.1.0.1"));

                act.ShouldThrow<HttpRequestException>();
            };
        }

        void InitializeMocks()
        {

            var discoveredRokus = new List<DiscoveredSsdpDevice>
                        {
                            new DiscoveredSsdpDevice(RokuDiscovery.RokuSSDPSearchTarget, new HttpResponseMessage().Headers)
                            {
                                DescriptionLocation = new Uri(roku1),
                                Usn = "uuid:roku:ecp:SERIAL1"
                            },
                            new DiscoveredSsdpDevice(RokuDiscovery.RokuSSDPSearchTarget, new HttpResponseMessage().Headers)
                            {
                                DescriptionLocation = new Uri(roku2),
                                Usn = "uuid:roku:ecp:SERIAL2"
                            }
                        };

            deviceLocator = new Mock<ISsdpDeviceLocator>();
            deviceLocator.Setup(m => m.SearchAsync(RokuDiscovery.RokuSSDPSearchTarget))
                .ReturnsAsync(() => discoveredRokus);
            deviceLocator.As<IDisposable>().Setup(m => m.Dispose());
            deviceLocators = new List<ISsdpDeviceLocator> { deviceLocator.Object };


            rokuRequest = new Mock<IRokuRequest>();
            foreach (var roku in discoveredRokus)
            {
                rokuRequest.Setup(m => m.GetResponseAsync(UrlUtils.DeviceInfoUrlFor(roku.DescriptionLocation), "GET"))
                    .ReturnsAsync(() => TestHelper.BuildRokuResponse("DeviceInfo.xml"));

                rokuRequest.Setup(m => m.GetResponseAsync(UrlUtils.AppsUrlFor(roku.DescriptionLocation), "GET"))
                    .ReturnsAsync(() => TestHelper.BuildRokuResponse("Apps.xml"));
            }

            requestFactory = new Mock<IRokuRequestFactory>();
            requestFactory.Setup(m => m.Create())
                .Returns(() => rokuRequest.Object);
        }
    }
}
