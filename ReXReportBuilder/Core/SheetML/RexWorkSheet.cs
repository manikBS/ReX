using DocumentFormat.OpenXml;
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
    
    public SheetData GetSheetData<T>(bool withoutChildren) where T : OpenXmlElement
    {
        var sheetData = (SheetData)_sheetData.Clone();
        if (!withoutChildren)
            return sheetData;
        sheetData.RemoveAllChildren<T>();
        return sheetData;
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
    
    public IEnumerable<Cell> GetRowCells(int rowNumber)
    {
        var row = GetRowDictionary(false)[rowNumber];
        return row.Elements<Cell>();
    }

    public IEnumerable<Cell> GetAllCellsWithFilter(Func<Cell, bool> filter)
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
        
        if (cell.DataType != null && cell.DataType == CellValues.InlineString)
        {
            return cell.InlineString!.Text!.Text;
        }

        return cell.CellValue!.Text;
    }

    public string GetCellValue(RexCell rexCell)
    {
        var (col, row) = rexCell.Val;
        var cell =  GetRowCells(row).Where(cell =>
        {
            var rc = new RexCell(cell.CellReference!.Value!);
            return rc.Val.Item1 == col;
        }).First();
        return GetCellValue(cell);
    }
    
    public IEnumerable<string> GetCellValues(RexCellRange rexCellRange)
    {
        return rexCellRange.Select(GetCellValue);
    }
}