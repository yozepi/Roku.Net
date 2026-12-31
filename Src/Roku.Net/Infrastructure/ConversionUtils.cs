using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace yozepi.Roku.Infrastructure
{
    internal static class ConversionUtils
    {
        public static T XmlToInstance<T>(Stream xmlStream) where T : class
        {
            var serializer = new XmlSerializer(typeof(T));
            var result = serializer.Deserialize(xmlStream) as T;
            return result;
        }

        public static string ToRouteValue(this CommandKeys key)
        {
            return Enum.GetName(typeof(CommandKeys), key);
        }

        public static string ToRouteValue(this char key)
        {
            return Uri.EscapeDataString($"Lit_{key}");
        }
    }
}
