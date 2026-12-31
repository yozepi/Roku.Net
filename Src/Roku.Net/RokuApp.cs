using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace yozepi.Roku
{
    /// <summary>
    /// Describes an application on a Roku.
    /// </summary>
    [XmlRoot("app")]
    public class RokuApp
    {
        /// <summary>
        /// The Roku application Id. Use it with <see cref="IRokuRemote.LaunchAppAsync(int)"/> and <see cref="IRokuRemote.GetAppIconAsync(int)"/>.
        /// </summary>
        [XmlAttribute("id")]
        public int Id { get; set; }

        /// <summary>
        /// The application type, such as "appl" for a regular application or "home" for the Home screen.
        /// </summary>
        [XmlAttribute("type")]
        public string AppType { get; set; }

        /// <summary>
        /// The application version.
        /// </summary>
        [XmlAttribute("version")]
        public string Version { get; set; }

        /// <summary>
        /// The display name of the application.
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    /// <summary>
    /// Used by the infrastructure to deserialize the application list.
    /// </summary>
    [XmlRoot("apps")]
    public class RokuAppContainer
    {
        /// <summary>
        /// The applications in the list.
        /// </summary>
        [XmlElement("app")]
        public List<RokuApp> Apps { get; set; }
    }
}
