using System.Xml.Serialization;
using Newtonsoft.Json;
using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Model;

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
    public TypedNode Value { get; set; }
}