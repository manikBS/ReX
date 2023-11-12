using DocumentFormat.OpenXml.Packaging;

namespace OOXMLReportBuilder.Core.SheetML;

public class TableResolver
{
    public void FindAndReplace(SortedDictionary<string, Tuple<int, int>> shiftTable, SpreadsheetDocument spreadsheetDocument)
    {
        SharedStringTablePart s = spreadsheetDocument.WorkbookPart!.SharedStringTablePart!;
        foreach (var worksheetPart in spreadsheetDocument.WorkbookPart.WorksheetParts)
        {
            foreach (var tableDefinition in worksheetPart.GetPartsOfType<TableDefinitionPart>())
            {
                var attributes = tableDefinition.Table.GetAttributes()
                    .Where(attr => attr.LocalName.Equals("ref"))
                    .Select(attr =>
                    {
                        attr.Value = ChangeRange(attr.Value, shiftTable);
                        return attr;
                    });
                tableDefinition.Table.SetAttributes(attributes);

                tableDefinition.Table.AutoFilter.Reference =
                    ChangeRange(tableDefinition.Table.AutoFilter.Reference.Value, shiftTable);
            }
        }
    }

    private string? ChangeRange(string? referenceValue, SortedDictionary<string, Tuple<int, int>> shiftTable)
    {
        var a = referenceValue.Split(":");
        var TableRange = new RectCellRange(a[0], a[1]);
        TableRange.Tl = TableRange.Tl.ShiftAndGet(ShiftTable.GetDownShift(TableRange.Tl, shiftTable),0);
        
        int ar = TableRange.GetTableBottomCells().Select(c=>c.ShiftAndGet(1,0))
            .Max(c => ShiftTable.GetDownShift(c, shiftTable));
        TableRange.Br = TableRange.Br.ShiftAndGet(ar,0);

        return TableRange.ToStr();
    }
}