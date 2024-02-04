using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using ReXReportBuilder.Core.SheetML.Resolvers;

namespace ReXReportBuilder.Core.SheetML;

public class SpreadSheetBuilder : OfficeReportBuilder
{
    private readonly List<IMsObjectResolver<SpreadsheetDocument>> _spreadSheetObjectResolvers = new List<IMsObjectResolver<SpreadsheetDocument>>
        {new WorksheetPartResolver(), new TableResolver(), new PivotTableResolver(), new ChartResolver()};

    public SpreadSheetBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage, ProcessingContext processingContext) : base(
        externalDataContext, openXmlPackage, processingContext)
    {
    }

    public SpreadSheetBuilder(string dataString, OpenXmlPackage openXmlPackage, ProcessingContext processingContext) : base(dataString, openXmlPackage, processingContext)
    {
    }

    public override OpenXmlPackage GenerateReport()
    {
        var spreadsheetDocument = (SpreadsheetDocument)OpenXmlPackage;
        var sheetProcessingContext = (SheetML.ProcessingContext)ProcessingContext;
        
        sheetProcessingContext.Initialise(spreadsheetDocument, ExternalDataContext);
        _spreadSheetObjectResolvers.ForEach(
            resolver => resolver.Resolve(spreadsheetDocument, ExternalDataContext, sheetProcessingContext));

        spreadsheetDocument.WorkbookPart!.DeletePart(spreadsheetDocument.WorkbookPart.CalculationChainPart!);
        
        var validator = new OpenXmlValidator();
        validator.Validate(spreadsheetDocument);
        
        return spreadsheetDocument;
    }
}