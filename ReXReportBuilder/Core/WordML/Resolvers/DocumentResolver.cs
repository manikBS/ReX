using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ReXReportBuilder.Core.Utils;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class DocumentResolver: IMsObjectResolver<WordprocessingDocument>
{
    public void Resolve(WordprocessingDocument wordprocessingDocument, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext)
    {
        var document = DocumentUtils.GetMainDocument(wordprocessingDocument);
        if (document != null)
        {
            ResolveBody(document.Body);
        }
    }

    private void ResolveBody(Body body)
    {
        ResolveBlock(body.Elements());
    }

    private void ResolveBlock(IEnumerable<OpenXmlElement> blockElements)
    {
        foreach (var blockElement in blockElements)
        {
            switch (blockElement)
            {
                case Table table:
                    ResolveTable(table);
                    break;
                case Paragraph paragraph:
                    ResolveParagraph(paragraph);
                    break;
                case SdtBlock sdtBlock:
                    ResolveStdContentBlock(sdtBlock.SdtContentBlock);
                    break;
            }
        }
    }

    private void ResolveStdContentBlock(SdtContentBlock sdtContentBlock)
    {
        ResolveBlock(sdtContentBlock.Elements());
    }

    private void ResolveParagraph(Paragraph paragraph)
    {
        var groupedPElements = new List<List<OpenXmlElement>>();
        var currentGroup = new List<OpenXmlElement>();

        foreach (var paragraphElement in paragraph.Elements())
        {
            switch (paragraphElement)
            {
                case Run run:
                    //ResolveStdRun(run);
                    break;
                case SdtRun sdtRun:
                    ResolveStdRun(sdtRun);
                    break;
            }
        }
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

    private void ResolveTable(Table table)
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
                    ResolveSdtRow(sdtRow);
                    break;
                case TableRow tableRow:
                    ResolveTableRow(tableRow);
                    break;
            }
        }
    }

    private void ResolveSdtRow(SdtRow sdtRow)
    {
        foreach (var tblElement in sdtRow.SdtContentRow.Elements())
        {
            switch (tblElement)
            {
                case SdtRow sdtRowChild:
                    ResolveSdtRow(sdtRowChild);
                    break;
                case TableRow tableRow:
                    ResolveTableRow(tableRow);
                    break;
            }
        }
    }

    private void ResolveTableRow(TableRow tableRow)
    {
        foreach (var tblRowElement in tableRow.Elements())
        {
            switch (tblRowElement)
            {
                case SdtCell sdtCell:
                    ResolveSdtCell(sdtCell);
                    break;
                case TableCell tableCell:
                    ResolveTableCell(tableCell);
                    break;
            }
        }
    }
    
    private void ResolveSdtCell(SdtCell sdtCell)
    {
        foreach (var sdtContentCellElement in sdtCell.SdtContentCell.Elements())
        {
            switch (sdtContentCellElement)
            {
                case SdtCell sdtCellChild:
                    ResolveSdtCell(sdtCellChild);
                    break;
                case TableCell tableCell:
                    ResolveTableCell(tableCell);
                    break;
            }
        }
    }

    private void ResolveTableCell(TableCell tableCell)
    {
        ResolveBlock(tableCell.Elements());
    }

    private void ResolveTableGrid(TableGrid tableGrid)
    {
        
    }
    
    /*private string CombineRunWithPattern(string input)
    {
        //List<string> runs = ExtractTextFromTags(input, "<w:t>", "</w:t>");
        var combinedRuns = new List<string>();

        int start = 0;
        int end = 0;

        while (end < runs.Count)
        {
            if (Regex.IsMatch(runs[end], @"<\$\.[a-zA-Z0-9_.]*>"))
            {
                while (end + 1 < runs.Count && Regex.IsMatch(runs[end + 1], @"<\$\.[a-zA-Z0-9_.]*>"))
                {
                    end++;
                }

                string combinedRun = string.Join("", runs.GetRange(start, end - start + 1));
                combinedRuns.Add(combinedRun);
                start = end + 1;
                end = start;
            }
            else
            {
                combinedRuns.Add(runs[end]);
                start++;
                end++;
            }
        }

        return string.Join("", combinedRuns);
    }*/
}