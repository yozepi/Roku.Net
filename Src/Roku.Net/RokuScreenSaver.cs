using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace yozepi.Roku
{
    /// <summary>
    /// Describes a Roku screensaver.
    /// </summary>
    public class RokuScreenSaver
    {

        /// <summary>
        /// The application Id of the screensaver.
        /// </summary>
        [XmlAttribute("id")]
        public int Id { get; set; }

        /// <summary>
        /// The screensaver subtype. Null if the Roku doesn't report it.
        /// </summary>
        [XmlAttribute("subtype")]
        public string SubType { get; set; }

        /// <summary>
        /// The application type, such as "ssvr".
        /// </summary>
        [XmlAttribute("type")]
        public string Type { get; set; }

        /// <summary>
        /// The screensaver version.
        /// </summary>
        [XmlAttribute("version")]
        public string Version { get; set; }

        /// <summary>
        /// The display name of the screensaver.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
