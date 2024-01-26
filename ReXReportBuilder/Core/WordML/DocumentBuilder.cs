using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using ReXReportBuilder.Core.SheetML;

namespace ReXReportBuilder.Core.WordML;

public class DocumentBuilder : OfficeReportBuilder
{
    public DocumentBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage) : base(externalDataContext, openXmlPackage)
    {
    }

    public DocumentBuilder(string dataString, OpenXmlPackage openXmlPackage) : base(dataString, openXmlPackage)
    {
    }

    public override OpenXmlPackage GenerateReport()
    {
        var wordProcessingDocument = (WordprocessingDocument)OpenXmlPackage;

        var processingContext = new ProcessingContext();
        
        foreach (var embeddedPackagePart in wordProcessingDocument.MainDocumentPart!.EmbeddedPackageParts)
        {
            var spreadsheetDocument = (SpreadsheetDocument)embeddedPackagePart.OpenXmlPackage;
            var sheetBuilder = new SpreadSheetBuilder(ExternalDataContext, wordProcessingDocument);
            sheetBuilder.GenerateReport();
        }
        
        var validator = new OpenXmlValidator();
        validator.Validate(wordProcessingDocument);
        
        return wordProcessingDocument;
    }
}