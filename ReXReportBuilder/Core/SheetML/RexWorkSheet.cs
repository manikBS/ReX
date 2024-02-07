using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML;

public class RexWorkSheet
{
    private readonly SheetData _sheetData;
    private readonly IEnumerable<SharedStringItem> _sharedStringItems;

    public RexWorkSheet(IEnumerable<SharedStringItem> sharedStringItems, SheetData sheetData)
    {
        _sharedStringItems = sharedStringItems;
        _sheetData = sheetData;
    }

    public Dictionary<int, Row> GetRowDictionary(bool withoutChildren)
    {
        return _sheetData.Elements<Row>().Select(r=>(Row)r.Clone()).Select(r=>
            {
                if (withoutChildren) r.RemoveAllChildren();
                return r;
            })
            .ToDictionary(r => (int)r.RowIndex!.Value, r => r);
    }

    public SheetData GetSheetData<T>(bool withoutChildren) where T : OpenXmlElement
    {
        var sheetData = (SheetData)_sheetData.Clone();
        if (!withoutChildren)
            return sheetData;
        sheetData.RemoveAllChildren<T>();
        return sheetData;
    }

    public IEnumerable<Cell> GetCellsWithFilter(Func<Cell, bool> filter)
    {
        return _sheetData.Elements<Row>().SelectMany(row => row.Elements<Cell>())
            .Where(filter)
            .OrderBy<Cell, Cell>(c=>c, new RexOrderComparators.CellComparer());
    }
    
    public string GetCellValue(Cell cell)
    {
        if (cell.DataType != null && cell.DataType == CellValues.SharedString)
        {
            return _sharedStringItems.Skip(Convert.ToInt32(cell.CellValue!.Text)).First().Text!.Text;
        }

        return cell.CellValue!.Text;
    }

    public object GetCellValue(RectCell rectCell)
    {
        return null;
    }
    
    public object GetCellValues(RectCellRange rectCellRange)
    {
        return null;
    }
}