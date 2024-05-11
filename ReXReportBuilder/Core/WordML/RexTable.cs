using DocumentFormat.OpenXml.Drawing;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;
using TableCell = DocumentFormat.OpenXml.Wordprocessing.TableCell;
using TableGrid = DocumentFormat.OpenXml.Wordprocessing.TableGrid;
using TableRow = DocumentFormat.OpenXml.Wordprocessing.TableRow;

namespace ReXReportBuilder.Core.WordML;

public class RexTable
{
    private Table TableRef { get; }
    private List<List<TableCell>> TableColumns { get; }
    
    public RexTable(Table tableRef, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        TableRef = tableRef;
        TableColumns = GenerateTableColumns(externalDataContext, processingContext);
    }

    private List<List<TableCell>> GenerateTableColumns(ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var tableColumns = new List<List<TableCell>>();
        var tableGrid = TableRef.GetFirstChild<TableGrid>(); 
        if (tableGrid == null) return tableColumns;
        var noOfColumns = tableGrid.ChildElements.Count;
        for (var col = 0; col < noOfColumns; col++)
        {
            var tableColumn = new List<TableCell>();
            foreach (var tableRow in TableRef.Elements<TableRow>())
            {
                var tableCell = (TableCell)tableRow.Elements<TableCell>().ElementAt(col).CloneNode(true);
                if (tableCell.Elements<Paragraph>().Count() == 1 && tableCell.GetFirstChild<Table>()==null) 
                {
                    var paras = RexParagraph.GetRexParaGraph(
                        tableCell.Elements<Paragraph>().ElementAt(0), 
                        externalDataContext, processingContext, false);
                    if (paras.Count == 0)
                    {
                        tableColumn.Add(tableCell);
                    }
                    else
                    {
                        tableColumn.AddRange(paras.Select(para =>
                        {
                            var newTableCell = (TableCell)tableCell.CloneNode(true);
                            var oldPara = newTableCell.Elements<Paragraph>().ElementAt(0);
                            newTableCell.ReplaceChild(para, oldPara);
                            return newTableCell;
                        }));    
                    }
                }
                else
                {
                    ResolveTableCell(tableCell, externalDataContext, processingContext);
                    tableColumn.Add(tableCell);
                }
            }
            tableColumns.Add(tableColumn);
        }

        return tableColumns;
    }

    public void ResolveTableCell(TableCell tableCell, ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        var elements = tableCell.Elements().ToArray();
        foreach (var ele in elements)
        {
            if (ele is Table table)
            {
                tableCell.ReplaceChild(new RexTable(table, externalDataContext, processingContext).GenerateOoxmlTable(),
                    table);
            }
            else if( ele is Paragraph paragraph)
            {
                if (paragraph.ParagraphProperties?.GetFirstChild<BulletFont>() != null)
                {
                    RexParagraph.GetRexParaGraph(paragraph, externalDataContext, processingContext, false)
                        .ForEach(par => tableCell.InsertBefore(par, paragraph));
                    tableCell.RemoveChild(paragraph);
                }
                else
                {
                    tableCell.ReplaceChild(
                        RexParagraph.GetRexParaGraph(paragraph, externalDataContext, processingContext, true)[0],
                        paragraph);
                }
            }
        }
    }
    
    public Table GenerateOoxmlTable()
    {
        var newTable = (Table)TableRef.CloneNode(true);
        newTable.RemoveAllChildren<TableRow>();
        var totalRows = TableColumns.Max(col => col.Count);
        var totalCols = TableColumns.Count;
        var oldNoOfRows = TableRef.Elements<TableRow>().Count();
        for (var i = 0; i < totalRows; i++)
        {
            var iThRow = (TableRow)TableRef.Elements<TableRow>().ElementAt(i%oldNoOfRows).CloneNode(true);
            iThRow.RemoveAllChildren<TableCell>();
            for (var j = 0; j < totalCols; j++)
            {
                var tableCol = TableColumns[j];
                if (i < tableCol.Count)
                    iThRow.AppendChild((TableCell)TableColumns[j][i].CloneNode(true));
                else
                {
                    iThRow.AppendChild(new TableCell());
                }
            }

            newTable.AppendChild(iThRow);
        }

        return newTable;
    }
}