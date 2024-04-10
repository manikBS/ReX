using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ReXReportBuilder.Core.Utils;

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

    private void ResolveBlock(Body body, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var blockElements = body.Elements();
        foreach (var blockElement in blockElements)
        {
            switch (blockElement)
            {
                case Table table:
                    ResolveTable(table, externalDataContext, processingContext);
                    break;
                case Paragraph paragraph:
                    var newParagraph = ResolveParagraph(paragraph, externalDataContext, processingContext);
                    body.ReplaceChild(newParagraph, paragraph);
                    break;
                case SdtBlock sdtBlock:
                    ResolveStdContentBlock(sdtBlock.SdtContentBlock, externalDataContext, processingContext);
                    break;
            }
        }
    }

    private void ResolveStdContentBlock(SdtContentBlock sdtContentBlock, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        //ResolveBlock(sdtContentBlock.Elements(), externalDataContext, processingContext);
    }

    private Paragraph ResolveParagraph(Paragraph paragraph, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        return RexParagraph.GetRexParaGraph(paragraph, externalDataContext, processingContext, true)[0];
    }

    private void ResolveStdRun(SdtRun sdtRun)
    {
        foreach (var stdRunElement in sdtRun.SdtContentRun.Elements())
        {
            //TODO: Resolve runs here. more thinking required
            //TODO: Get the contigious runs and combine them to a single run id a placeholder is found
            switch (stdRunElement)
            {
                case SdtRun sdtRunChild:
                    ResolveStdRun(sdtRunChild);
                    break;
            }
        }
    }

    private void ResolveTable(Table table, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        //TODO: Test if table needs to be expanded else just resolve
        foreach (var tblElement in table.Elements())
        {
            switch (tblElement)
            {
                case TableGrid tableGrid:
                    ResolveTableGrid(tableGrid);
                    break;
                case SdtRow sdtRow:
                    ResolveSdtRow(sdtRow, externalDataContext, processingContext);
                    break;
                case TableRow tableRow:
                    ResolveTableRow(tableRow, externalDataContext, processingContext);
                    break;
            }
        }
    }

    private void ResolveSdtRow(SdtRow sdtRow, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        foreach (var tblElement in sdtRow.SdtContentRow.Elements())
        {
            switch (tblElement)
            {
                case SdtRow sdtRowChild:
                    ResolveSdtRow(sdtRowChild, externalDataContext, processingContext);
                    break;
                case TableRow tableRow:
                    ResolveTableRow(tableRow, externalDataContext, processingContext);
                    break;
            }
        }
    }

    private void ResolveTableRow(TableRow tableRow, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        foreach (var tblRowElement in tableRow.Elements())
        {
            switch (tblRowElement)
            {
                case SdtCell sdtCell:
                    ResolveSdtCell(sdtCell, externalDataContext, processingContext);
                    break;
                case TableCell tableCell:
                    ResolveTableCell(tableCell, externalDataContext, processingContext);
                    break;
            }
        }
    }
    
    private void ResolveSdtCell(SdtCell sdtCell, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        foreach (var sdtContentCellElement in sdtCell.SdtContentCell.Elements())
        {
            switch (sdtContentCellElement)
            {
                case SdtCell sdtCellChild:
                    ResolveSdtCell(sdtCellChild, externalDataContext, processingContext);
                    break;
                case TableCell tableCell:
                    ResolveTableCell(tableCell, externalDataContext, processingContext);
                    break;
            }
        }
    }

    private void ResolveTableCell(TableCell tableCell, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        //ResolveBlock(tableCell.Elements(), externalDataContext, processingContext);
    }

    private void ResolveTableGrid(TableGrid tableGrid)
    {
        
    }
}