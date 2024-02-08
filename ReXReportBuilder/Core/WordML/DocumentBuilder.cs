using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using ReXReportBuilder.Core.SheetML;
using ReXReportBuilder.Core.SheetML.Resolvers;

namespace ReXReportBuilder.Core.WordML;

public class DocumentBuilder : OfficeReportBuilder
{
    public DocumentBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage, ProcessingContext processingContext)
        : base(externalDataContext, openXmlPackage, processingContext)
    {
    }

    public DocumentBuilder(string dataString, OpenXmlPackage openXmlPackage, ProcessingContext processingContext)
        : base(dataString, openXmlPackage, processingContext)
    {
    }

    public override OpenXmlPackage GenerateReport()
    {
        var wordProcessingDocument = (WordprocessingDocument)OpenXmlPackage;
        
        foreach (var embeddedChartPart in wordProcessingDocument.MainDocumentPart!.ChartParts)
        {
            var embeddedPart = embeddedChartPart.EmbeddedPackagePart!;

            using var stream = embeddedPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite);
            var spreadSheetBuilder = new SpreadSheetBuilder(ExternalDataContext,
                SpreadsheetDocument.Open(stream, true), new SheetML.ProcessingContext());
            
            var updatedSheet = spreadSheetBuilder.GenerateReport();
            var spreadsheetProcessingContext = spreadSheetBuilder.ProcessingContext;

            var rexWorkSheets = new RexWorkSheets((SpreadsheetDocument)updatedSheet);

            var resultStream = new MemoryStream();
            updatedSheet.Clone(resultStream);
            resultStream.Seek(0, SeekOrigin.Begin);
            stream.SetLength(0); 
            resultStream.CopyTo(stream);

            var chartResolver = new ChartResolver();
            chartResolver.ResolveChartPart(embeddedChartPart, rexWorkSheets, ExternalDataContext,
                (SheetML.ProcessingContext)spreadsheetProcessingContext);
        }
        
        var validator = new OpenXmlValidator();
        validator.Validate(wordProcessingDocument);
        
        return wordProcessingDocument;
    }
}