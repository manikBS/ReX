using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ReXReportBuilder.Core.SheetML;

namespace ReXReportBuilder.Core.Utils;

public static class SheetUtils
{
    public static IEnumerable<SharedStringItem> GetSharedStringItems(SpreadsheetDocument spreadsheet)
    {
        var s = spreadsheet.WorkbookPart!.SharedStringTablePart!;
        return s.SharedStringTable.Elements<SharedStringItem>();
    }

    public static IEnumerable<(string ,WorksheetPart)> GetWorksheetParts(SpreadsheetDocument spreadsheet)
    {
        var workbookPart = spreadsheet.WorkbookPart!;

        foreach (var sheet in workbookPart.Workbook.Sheets!.Elements<Sheet>())
        {
            string relationshipId = sheet.Id!;
            var worksheetPart = (WorksheetPart)workbookPart.GetPartById(relationshipId);
            if (sheet.Name == null) continue;
            string sheetName = sheet.Name!;

            yield return (sheetName, worksheetPart)!;
        }
    }
    
    public static List<(string, RexCellRange, OpenXmlPart)> GetTableRefList(string sheetName,
        WorksheetPart worksheetPart)
    {
        var tableRefList = new List<(string, RexCellRange, OpenXmlPart)>();
        foreach (var tableDefinition in worksheetPart.GetPartsOfType<TableDefinitionPart>())
        {
            var refString = tableDefinition.Table.GetAttributes()
                .Where(attr => attr.LocalName.Equals("ref"))
                .Select(attr=>attr.Value!.Split(":"))
                .First();
            tableRefList.Add((Constants.Table, new RexCellRange(sheetName, (refString[0], refString[1])), tableDefinition));
        }
        
        foreach (var pivotTablePart in worksheetPart.GetPartsOfType<PivotTablePart>())
        {
            var tableDefinition = pivotTablePart.PivotTableDefinition;
            var refString = tableDefinition.Location.Reference.ToString().Split(":");
            tableRefList.Add((Constants.PivotTable, new RexCellRange(sheetName, (refString[0], refString[1])), pivotTablePart));
        }

        return tableRefList;
    }
}