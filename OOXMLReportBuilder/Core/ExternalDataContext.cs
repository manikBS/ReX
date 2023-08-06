using System.Xml;
using System.Xml.Serialization;
using Newtonsoft.Json.Linq;

namespace OOXMLReportBuilder.Core;

public class ExternalDataContext
{
    [Serializable]
    public class ReferenceData
    {
        [XmlElement("name")]
        public string Name { get; set; }
        
        [XmlElement("path")]
        public string Path { get; set; }
        
        [XmlElement("placeHolderType")]
        public string PlaceHolderType { get; set; }

        [XmlElement("toDataType")]
        public string ToDataType { get; set; }
        
        [XmlElement("value")]
        public object Value { get; set; }
    }

    private readonly JObject _externalData;
    private readonly List<ReferenceData> _contextMetaData;
    
    public ExternalDataContext(string json, XmlElement contextMetaData)
    {
        JObject jObject = JObject.Parse(json);
        _externalData = jObject;
        XmlSerializer serializer = new XmlSerializer(typeof(List<ReferenceData>));
        _contextMetaData = (List<ReferenceData>)serializer.Deserialize(new XmlNodeReader(contextMetaData))!;

    }

    public ReferenceData GetReferenceData(string placeHolder)
    {
        placeHolder = PlaceholderParser.TrimPlaceHolder(placeHolder);
        ReferenceData? referenceData = _contextMetaData.Find(r => r.Name.Equals(placeHolder));
        IEnumerable<JToken> result = _externalData.SelectTokens(referenceData.Path.Split("$.")[1]);

        if (result == null)
            return referenceData;
        
        if(referenceData.PlaceHolderType.Equals("single", StringComparison.CurrentCultureIgnoreCase))
        {
            referenceData.Value = result.First().ToString();
        }else if (referenceData.PlaceHolderType.Equals("column", StringComparison.CurrentCultureIgnoreCase))
        {
            referenceData.Value = result.Select(r=>(string)r).ToList();
        }
        return referenceData;
    }
}