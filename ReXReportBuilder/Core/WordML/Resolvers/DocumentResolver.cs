using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ReXReportBuilder.Core.Utils;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableGrid = DocumentFormat.OpenXml.Wordprocessing.TableGrid;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class DocumentResolver: IMsObjectResolver<WordprocessingDocument>
{
    public void Resolve(WordprocessingDocument wordProcessingDocument, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext)
    {
        var wordProcessingContext = (ProcessingContext)processingContext;
        var document = DocumentUtils.GetMainDocument(wordProcessingDocument);
        if (document != null)
        {
            ResolveBody(document.Body!, externalDataContext, wordProcessingContext);
        }
    }

    private void ResolveBody(Body body, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        ResolveBlock(body, externalDataContext, processingContext);
    }

    private void ResolveBlock(OpenXmlElement body, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var blockElements = body.Elements().ToArray();
        for (var i = 0; i < blockElements.Length; i++)
        {
            var blockElement = blockElements.ElementAt(i);
            switch (blockElement)
            {
                case Table table:
                    var newTable = ResolveTable(table, externalDataContext, processingContext);
                    body.ReplaceChild(newTable, table);
                    break;
                case Paragraph paragraph:
                    ParagraphResolver.SmartResolve(paragraph, externalDataContext, processingContext);
                    break;
                case SdtBlock sdtBlock:
                    ResolveBlock(sdtBlock.SdtContentBlock, externalDataContext, processingContext);
                    break;
            }
        }
    }

    private Table ResolveTable(Table table, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        return new TableResolver(table, externalDataContext, processingContext).Resolve();
    }
}