using DocumentFormat.OpenXml.Drawing;
using ReXReportBuilder.Core.PresentationML.Resolvers;

namespace ReXReportBuilder.Core.PresentationML;

public class RexTable
{
    private Table TableRef { get; set; }
    
    private List<List<TableCell>> TableColumns { get; set; }
    
    public RexTable(Table tableRef, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        TableRef = tableRef;
        TableColumns = GenerateTableColumns(externalDataContext, processingContext);
    }

    private List<List<TableCell>> GenerateTableColumns(ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var tableColumns = new List<List<TableCell>>();
        if (TableRef.TableGrid == null) return tableColumns;
        var noOfColumns = TableRef.TableGrid.ChildElements.Count;
        for (var col = 0; col < noOfColumns; col++)
        {
            var tableColumn = new List<TableCell>();
            foreach (var tableRow in TableRef.Elements<TableRow>())
            {
                var tableCell = (TableCell)tableRow.Elements<TableCell>().ElementAt(col).CloneNode(true);
                if(tableCell.TextBody == null) continue;
                if (tableCell.TextBody.Elements<Paragraph>().Count() == 1)
                {
                    var paras = RexParagraph.GetRexParaGraph(
                        tableCell.TextBody.Elements<Paragraph>().ElementAt(0), 
                        externalDataContext, processingContext, false);
                    tableColumn.AddRange(paras.Select(para =>
                    {
                        var newTableCell = (TableCell)tableCell.CloneNode(true);
                        var oldPara = newTableCell.TextBody!.Elements<Paragraph>().ElementAt(0);
                        newTableCell.TextBody.ReplaceChild(para, oldPara);
                        return newTableCell;
                    }));
                }
                else
                {
                    PresentationResolver.ResolveTextBody(tableCell.TextBody, externalDataContext, processingContext);
                    tableColumn.Add(tableCell);
                }
            }
            tableColumns.Add(tableColumn);
        }

        return tableColumns;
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
            var extensionList = iThRow.Elements<ExtensionList>().ElementAt(0);
            iThRow.RemoveAllChildren<TableCell>();
            for (var j = 0; j < totalCols; j++)
            {
                var tableCol = TableColumns[j];
                if (i < tableCol.Count)
                    iThRow.InsertBefore((TableCell)TableColumns[j][i].CloneNode(true), extensionList);
                else
                {
                    iThRow.InsertBefore(new TableCell(), extensionList);
                }
            }

            newTable.AppendChild(iThRow);
        }

        return newTable;
    }
}