using DocumentFormat.OpenXml.Packaging;
using ReXReportBuilder.Core.SheetML;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class ChartResolver : IMsObjectResolver<WordprocessingDocument>
{
    public void Resolve(WordprocessingDocument wordProcessingDocument, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext)
    {
        foreach (var embeddedChartPart in wordProcessingDocument.MainDocumentPart!.ChartParts)
        {
            var embeddedPart = embeddedChartPart.EmbeddedPackagePart!;

            using var stream = embeddedPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite);
            var spreadSheetBuilder = new SpreadSheetBuilder(externalDataContext,
                SpreadsheetDocument.Open(stream, true), new SheetML.ProcessingContext());
            
            var updatedSheet = spreadSheetBuilder.GenerateReport();
            var spreadsheetProcessingContext = spreadSheetBuilder.ProcessingContext;

            var rexWorkSheets = new RexWorkSheets((SpreadsheetDocument)updatedSheet);

            var resultStream = new MemoryStream();
            updatedSheet.Clone(resultStream);
            resultStream.Seek(0, SeekOrigin.Begin);
            stream.SetLength(0); 
            resultStream.CopyTo(stream);

            var chartResolver = new SheetML.Resolvers.ChartResolver();
            chartResolver.ResolveChartPart(embeddedChartPart, rexWorkSheets, externalDataContext,
                (SheetML.ProcessingContext)spreadsheetProcessingContext);
        }
    }
}