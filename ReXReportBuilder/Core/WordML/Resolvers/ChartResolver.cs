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
            using var stream = embeddedChartPart.EmbeddedPackagePart!.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite);
            var updatedSheet = ResolveSheet(externalDataContext, stream);
            UpdateEmbeddedChartPart(embeddedChartPart, stream, updatedSheet.Item1, externalDataContext, updatedSheet.Item2);
        }
    }
    
    private (SpreadsheetDocument, SheetML.ProcessingContext) ResolveSheet(ExternalDataContext externalDataContext, Stream stream)
    {
        var spreadSheetBuilder = new SpreadSheetBuilder(
            externalDataContext,
            SpreadsheetDocument.Open(stream, true),
            new SheetML.ProcessingContext()
        );

        return ((SpreadsheetDocument, SheetML.ProcessingContext))spreadSheetBuilder.GenerateReport();
    }

    private void UpdateEmbeddedChartPart(ChartPart embeddedChartPart, Stream stream, SpreadsheetDocument updatedSheet,
        ExternalDataContext externalDataContext, IOfficeProcessingContext processingContext)
    {
        var resultStream = new MemoryStream();
        updatedSheet.Clone(resultStream);
        resultStream.Seek(0, SeekOrigin.Begin);
        stream.SetLength(0); 
        resultStream.CopyTo(stream);

        var chartResolver = new SheetML.Resolvers.ChartResolver();
        chartResolver.ResolveChartPart(
            embeddedChartPart,
            new RexWorkSheets(updatedSheet),
            externalDataContext,
            (SheetML.ProcessingContext)processingContext
        );
    }
}