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
        WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart!;

        WorksheetPartResolver worksheetPartResolver = new WorksheetPartResolver();
        worksheetPartResolver.FindAndReplace(ExternalDataContext, spreadsheetDocument);

        spreadsheetDocument.WorkbookPart!.DeletePart(spreadsheetDocument.WorkbookPart.CalculationChainPart!);
        
        OpenXmlValidator validator = new OpenXmlValidator();
        validator.Validate(spreadsheetDocument);
        
        return spreadsheetDocument;
    }
}