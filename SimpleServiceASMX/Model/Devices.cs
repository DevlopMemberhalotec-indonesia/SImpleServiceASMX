using System;
using System.Xml.Serialization;

namespace SimpleServiceASMX.Models
{
    public class Devices
    {
        [XmlAttribute("id")]
        public string Id{ get; set; }
        [XmlAttribute("type")]
        public string Type { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("protocol")]
        public string Protocol { get; set; }

        [XmlElement("status")]
        public string Status { get; set; }

    }
}