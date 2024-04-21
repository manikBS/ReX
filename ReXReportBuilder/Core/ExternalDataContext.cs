using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ReXReportBuilder.Core.parser;
using ReXReportBuilder.Core.parser.antlr;
using ReXReportBuilder.Model;
using static ReXReportBuilder.Core.Constants;

namespace ReXReportBuilder.Core;

public class ExternalDataContext
{
    private readonly JObject _externalData;
    private readonly List<ReferenceData> _contextMetaData;
    private readonly List<string> _definedRexPlaceholders = new() {ReXDeleteCell, ReXDeleteRow};
    private readonly RexStatement _rexStatement;

    public ExternalDataContext(string dataString, string referenceDataString)
    {
        var dataObject = JObject.Parse(dataString);
        var refDataObject = JObject.Parse(referenceDataString);
        var placeholders = (JArray)(refDataObject[ReXSchemaBinding]?[ReXPlaceholders] ?? new JArray());
        _externalData = dataObject;
        _contextMetaData = JsonConvert.DeserializeObject<List<ReferenceData>>(placeholders.ToString()) ??
                           new List<ReferenceData>();
        _rexStatement = new RexStatement(dataString);
    }

    public ReferenceData GetReferenceData(string placeHolder)
    {
        placeHolder = PlaceholderParser.TrimPlaceHolder(placeHolder);
        if (_definedRexPlaceholders.Contains(placeHolder))
            return new ReferenceData()
            {
                PlaceHolderType = placeHolder,
                Name = placeHolder,
                DataType = "string",
                ToDataType = "string"
            };
        var referenceData = _contextMetaData.Find(r => r.Name.Equals(placeHolder))!;
        referenceData.Value = _rexStatement.Execute(referenceData.Path);
        referenceData.PlaceHolderType = referenceData.Value.IsSingleValued ? ReXSingleValue : ReXColumn;
        return referenceData;
    }
}