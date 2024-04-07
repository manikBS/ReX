using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ReXReportBuilder.Core.parser;
using static ReXReportBuilder.Core.Constants;

namespace ReXReportBuilder.Core;

public class ExternalDataContext
{
    [Serializable]
    public class ReferenceData
    {
        [XmlElement("placeholderName")]
        [JsonProperty("placeholderName")]
        public string Name { get; set; }
        
        [XmlElement("jsonPath")]
        [JsonProperty("jsonPath")]
        public string Path { get; set; }
        
        [XmlElement("placeholderType")]
        [JsonProperty("placeholderType")]
        public string PlaceHolderType { get; set; }
        
        [XmlElement("dataType")]
        [JsonProperty("dataType")]
        public string DataType { get; set; }    
            
        [XmlElement("toType")]
        [JsonProperty("toType")]
        public string ToDataType { get; set; }
        
        [XmlElement("value")]
        [JsonProperty("value")]
        public object Value { get; set; }
    }

    private readonly JObject _externalData;
    private readonly List<ReferenceData> _contextMetaData;
    private readonly List<string> _definedRexPlaceholders = new() {Constants.ReXDeleteCell, Constants.ReXDeleteRow};

    public ExternalDataContext(string dataString, string referenceDataString)
    {
        var dataObject = JObject.Parse(dataString);
        var refDataObject = JObject.Parse(referenceDataString);
        var placeholders = (JArray)(refDataObject[ReXSchemaBinding]?[ReXPlaceholders] ?? new JArray());
        _externalData = dataObject;
        _contextMetaData = JsonConvert.DeserializeObject<List<ReferenceData>>(placeholders.ToString()) ??
                           new List<ReferenceData>();
        //Validate();
    }

    public List<string> Validate()
    {
        throw new NotImplementedException();
    }
    
    public ReferenceData GetReferenceData(string placeHolder)
    {
        placeHolder = PlaceholderParser.TrimPlaceHolder(placeHolder);
        if (_definedRexPlaceholders.Contains(placeHolder))
            return new ReferenceData()
            {
                PlaceHolderType = placeHolder,
                Name = placeHolder,
                Value = "",
                DataType = "string",
                ToDataType = "string"
            };
        var referenceData = _contextMetaData.Find(r => r.Name.Equals(placeHolder));
        var result = _externalData.SelectTokens(referenceData.Path.Split("$.")[1]);

        if(referenceData.PlaceHolderType.Equals(Constants.ReXSingleValue, StringComparison.CurrentCultureIgnoreCase))
        {
            referenceData.Value = result.First().ToString();
        }else if (referenceData.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
        {
            referenceData.Value = result.Select(r=>(string)r!).ToList();
        }
        return referenceData;
    }
}