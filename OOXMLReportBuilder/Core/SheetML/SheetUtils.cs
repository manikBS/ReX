using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace OOXMLReportBuilder.Core.SheetML;

public class SheetUtils
{
    public static IEnumerable<SharedStringItem> GetSharedStringItems(SpreadsheetDocument spreadsheet)
    {
        var s = spreadsheet.WorkbookPart!.SharedStringTablePart!;
        return s.SharedStringTable.Elements<SharedStringItem>();
    }

    public static IEnumerable<(string ,WorksheetPart)> GetWorksheetParts(SpreadsheetDocument spreadsheet)
    {
        WorkbookPart workbookPart = spreadsheet.WorkbookPart!;

        foreach (Sheet sheet in workbookPart.Workbook.Sheets!.Elements<Sheet>())
        {
            string relationshipId = sheet.Id;
            WorksheetPart worksheetPart = (WorksheetPart)workbookPart.GetPartById(relationshipId);
            string sheetName = sheet.Name;

            yield return (sheetName, worksheetPart);
        }
    }
}