using System.Xml.Serialization;

namespace CurrencyAggregator.CurrencyWorker.Models
{
    public class CbrItem
    {
        [XmlElement("CharCode")]
        public string CharCode { get; set; } = string.Empty;

        [XmlElement("Nominal")]
        public int Nominal { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; } = string.Empty;

        [XmlElement("Value")]
        public string Value { get; set; } = string.Empty;
    }
}
