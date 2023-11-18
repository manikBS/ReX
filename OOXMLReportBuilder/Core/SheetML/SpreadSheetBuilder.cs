using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;

namespace OOXMLReportBuilder.Core.SheetML;

public class SpreadSheetBuilder : OfficeReportBuilder
{
    public SpreadSheetBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage) : base(
        externalDataContext, openXmlPackage)
    {
    }

    public SpreadSheetBuilder(string dataString, OpenXmlPackage openXmlPackage) : base(dataString, openXmlPackage)
    {
    }

    public override OpenXmlPackage GenerateReport()
    {
        SpreadsheetDocument spreadsheetDocument = (SpreadsheetDocument)OpenXmlPackage;

        ProcessingContext processingContext = new ProcessingContext();
        processingContext.Initialise(spreadsheetDocument, ExternalDataContext);

        WorksheetPartResolver worksheetPartResolver = new WorksheetPartResolver();
        worksheetPartResolver.FindAndReplace(spreadsheetDocument, ExternalDataContext, processingContext);
        
        TableResolver tableResolver = new TableResolver();
        tableResolver.FindAndReplace(spreadsheetDocument, ExternalDataContext, processingContext);
        
        ChartResolver chartResolver = new ChartResolver();
        chartResolver.FindAndReplace(spreadsheetDocument, ExternalDataContext, processingContext);

        spreadsheetDocument.WorkbookPart!.DeletePart(spreadsheetDocument.WorkbookPart.CalculationChainPart!);
        
        OpenXmlValidator validator = new OpenXmlValidator();
        validator.Validate(spreadsheetDocument);
        
        return spreadsheetDocument;
    }
}