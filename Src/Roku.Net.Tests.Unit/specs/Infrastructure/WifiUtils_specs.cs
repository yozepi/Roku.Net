using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using yozepi.Roku.Infrastructure;

namespace Roku.Net.Tests.Unit.specs.Infrastructure
{
    [TestClass]
    public class WifiUtils_specs : nSpecTestHarness
    {
        [TestMethod]
        public void WifiUtilsSpecs()
        {
            this.RunMySpecs();
        }

        void ConnectedAddresses_Method()
        {
            it["should return only IPv4 addresses of connected Wi-Fi adapters"] = () =>
            {
                var adapters = new[]
                {
                    BuildAdapter(NetworkInterfaceType.Ethernet, OperationalStatus.Up, "192.168.1.30"),
                    BuildAdapter(NetworkInterfaceType.Wireless80211, OperationalStatus.Down, "169.254.1.1"),
                    BuildAdapter(NetworkInterfaceType.Wireless80211, OperationalStatus.Up, "fe80::1", "192.168.1.31"),
                };

                WifiUtils.ConnectedAddresses(adapters).Should().Equal(IPAddress.Parse("192.168.1.31"));
            };
        }

        static NetworkInterface BuildAdapter(NetworkInterfaceType type, OperationalStatus status, params string[] addresses)
        {
            var infos = addresses.Select(a =>
            {
                var info = new Mock<UnicastIPAddressInformation>();
                info.Setup(m => m.Address).Returns(IPAddress.Parse(a));
                return info.Object;
            }).ToList();

            var collection = new Mock<UnicastIPAddressInformationCollection>();
            collection.Setup(m => m.GetEnumerator()).Returns(() => infos.GetEnumerator());

            var properties = new Mock<IPInterfaceProperties>();
            properties.Setup(m => m.UnicastAddresses).Returns(collection.Object);

            var adapter = new Mock<NetworkInterface>();
            adapter.Setup(m => m.NetworkInterfaceType).Returns(type);
            adapter.Setup(m => m.OperationalStatus).Returns(status);
            adapter.Setup(m => m.GetIPProperties()).Returns(properties.Object);
            return adapter.Object;
        }
    }
}
