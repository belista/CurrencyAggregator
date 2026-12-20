using System.Xml.Serialization;

namespace CurrencyAggregator.CurrencyWorker.Models
{
    [XmlRoot("ValCurs")]
    public class CbrDailyResponse
    {
        [XmlAttribute("Date")]
        public string Date { get; set; } = string.Empty;

        [XmlElement("Valute")]
        public List<CbrItem> Valutes { get; set; } = [];
    }
}
