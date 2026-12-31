using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace yozepi.Roku
{
    /// <summary>
    /// Detailed information about a Roku device and its capabilities, as reported by the device.
    /// See the <see href="https://developer.roku.com/dev/docs/external-control-api">Roku External Control Protocol documentation</see>.
    /// </summary>
    /// <remarks>
    /// String properties are null, and other properties have their default value, when the Roku doesn't report them.
    /// </remarks>
    [XmlRoot("device-info")]
    public class RokuInfo
    {
        /// <summary>
        /// The unique device name (UDN) of the Roku.
        /// </summary>
        [XmlElement("udn")]
        public string Udn { get; set; }

        /// <summary>
        /// The serial number of the Roku.
        /// </summary>
        [XmlElement("serial-number")]
        public string SerialNumber { get; set; }

        /// <summary>
        /// The device Id of the Roku.
        /// </summary>
        [XmlElement("device-id")]
        public string Id { get; set; }

        /// <summary>
        /// The model number, such as "4200X".
        /// </summary>
        [XmlElement("model-number")]
        public string ModelNumber { get; set; }

        /// <summary>
        /// The MAC address of the Wi-Fi adapter.
        /// </summary>
        [XmlElement("wifi-mac")]
        public string WifiMacAddress { get; set; }

        /// <summary>
        /// The name the user gave the Roku. Empty or null if the user hasn't named it, so check it with
        /// <see cref="string.IsNullOrWhiteSpace(string)"/> before falling back to <see cref="FriendlyDeviceName"/>.
        /// </summary>
        [XmlElement("user-device-name")]
        public string UserDeviceName { get; set; }

        /// <summary>
        /// The display name reported by the Roku. Unlike <see cref="UserDeviceName"/>, it is available when the user hasn't named the device.
        /// Older Roku software may not report it.
        /// </summary>
        [XmlElement("friendly-device-name")]
        public string FriendlyDeviceName { get; set; }

        /// <summary>
        /// The Roku's "Control by mobile apps" setting, such as "enabled" or "limited".
        /// Null if the Roku doesn't report it.
        /// </summary>
        [XmlElement("ecp-setting-mode")]
        public string EcpSettingMode { get; set; }

        /// <summary>
        /// True if the Roku restricts external control.
        /// </summary>
        /// <remarks>
        /// A limited Roku refuses key commands, application icons and the application list. To allow them, set
        /// Settings &gt; System &gt; Advanced system settings &gt; Control by mobile apps to "Enabled" on the Roku.
        /// </remarks>
        [XmlIgnore]
        public bool IsLimited => string.Equals(EcpSettingMode, "limited", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// The type of network connection, such as "wifi" or "ethernet".
        /// </summary>
        [XmlElement("network-type")]
        public string NetworkType { get; set; }

        /// <summary>
        /// The Roku software version, such as "9.3.0".
        /// </summary>
        [XmlElement("software-version")]
        public string SoftwareVersion { get; set; }

        /// <summary>
        /// The Roku software build number.
        /// </summary>
        [XmlElement("software-build")]
        public string SoftwareBuild { get; set; }

        /// <summary>
        /// True if the Roku reports itself as a secure device.
        /// </summary>
        [XmlElement("secure-device")]
        public bool IsSecureDevice { get; set; }

        /// <summary>
        /// The language code, such as "en".
        /// </summary>
        [XmlElement("language")]
        public string Language { get; set; }

        /// <summary>
        /// The country code, such as "US".
        /// </summary>
        [XmlElement("country")]
        public string Country { get; set; }

        /// <summary>
        /// The locale, such as "en_US".
        /// </summary>
        [XmlElement("locale")]
        public string Locale { get; set; }

        /// <summary>
        /// The time zone name, such as "US/Pacific".
        /// </summary>
        [XmlElement("time-zone")]
        public string TimeZone { get; set; }

        /// <summary>
        /// The offset from UTC in minutes, such as -480 for US Pacific Standard Time.
        /// </summary>
        [XmlElement("time-zone-offset")]
        public int TimeZoneOffset { get; set; }

        /// <summary>
        /// The power state, such as "PowerOn" or "Suspend".
        /// </summary>
        [XmlElement("power-mode")]
        public string PowerMode { get; set; }

        /// <summary>
        /// True if the Roku can be suspended.
        /// </summary>
        [XmlElement("supports-suspend")]
        public bool SupportsSuspend { get; set; }

        /// <summary>
        /// True if the Roku supports the "Find Remote" feature. The paired remote might not support it.
        /// </summary>
        [XmlElement("supports-find-remote")]
        public bool SupportsFindRemote { get; set; }

        /// <summary>
        /// True if the Roku supports the audio guide (screen reader).
        /// </summary>
        [XmlElement("supports-audio-guide")]
        public bool SupportsAudioGuide { get; set; }

        /// <summary>
        /// True if developer mode is enabled.
        /// </summary>
        [XmlElement("developer-enabled")]
        public bool IsDeveloperEnabled { get; set; }

        /// <summary>
        /// The Id of the developer key installed on the Roku.
        /// </summary>
        [XmlElement("keyed-developer-id")]
        public string KeyedDeveloperId { get; set; }

        /// <summary>
        /// True if the Roku reports that search is enabled.
        /// </summary>
        [XmlElement("search-enabled")]
        public bool IsSearchEnabled { get; set; }

        /// <summary>
        /// True if voice search is enabled.
        /// </summary>
        [XmlElement("voice-search-enabled")]
        public bool IsVoiceSearchEnabled { get; set; }

        /// <summary>
        /// True if notifications are enabled.
        /// </summary>
        [XmlElement("notifications-enabled")]
        public bool IsNotificationsEnabled { get; set; }

        /// <summary>
        /// The value of the Roku's "notifications-first-use" flag.
        /// </summary>
        [XmlElement("notifications-first-use")]
        public bool NotificationsFirstUse { get; set; }

        /// <summary>
        /// True if the Roku supports private listening (headphones).
        /// </summary>
        [XmlElement("supports-private-listening")]
        public bool SupportsPrivateListening { get; set; }

        /// <summary>
        /// True if headphones are connected.
        /// </summary>
        [XmlElement("headphones-connected")]
        public bool IsHeadphonesConnected { get; set; }

    }
}
