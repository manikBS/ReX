using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML;

public class RexWorkSheets
{
    private readonly Dictionary<string, SheetData> _sheetsData;
    private readonly IEnumerable<SharedStringItem> _sharedStringItems;

    public RexWorkSheets(SpreadsheetDocument spreadsheetDocument)
    {
        _sharedStringItems = SheetUtils.GetSharedStringItems(spreadsheetDocument);
        _sheetsData = new Dictionary<string, SheetData>();
        foreach (var (sheetName, worksheetPart) in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            _sheetsData.Add(sheetName, worksheetPart.Worksheet.Elements<SheetData>().First());
        }
    }
    
    public SheetData GetSheetData<T>(string sheetName, bool withoutChildren) where T : OpenXmlElement
    {
        if (sheetName == null) throw new ArgumentNullException(nameof(sheetName));
        var sheetData = (SheetData)_sheetsData[sheetName].Clone();
        if (!withoutChildren)
            return sheetData;
        sheetData.RemoveAllChildren<T>();
        return sheetData;
    }

    public Dictionary<int, Row> GetRowDictionary(string sheetName, bool withoutChildren)
    {
        if (sheetName == null) throw new ArgumentNullException(nameof(sheetName));
        return _sheetsData[sheetName].Elements<Row>().Select(r=>(Row)r.Clone()).Select(r=>
            {
                if (withoutChildren) r.RemoveAllChildren();
                return r;
            })
            .ToDictionary(r => (int)r.RowIndex!.Value, r => r);
    }
    
    public IEnumerable<Cell> GetRowCells(string sheetName, int rowNumber)
    {
        if (sheetName == null) throw new ArgumentNullException(nameof(sheetName));
        var row = GetRowDictionary(sheetName, false)[rowNumber];
        return row.Elements<Cell>();
    }

    public IEnumerable<Cell> GetAllCellsWithFilter(string sheetName, Func<Cell, bool> filter)
    {
        return _sheetsData[sheetName].Elements<Row>().SelectMany(row => row.Elements<Cell>())
            .Where(filter)
            .OrderBy<Cell, Cell>(c=>c, new RexOrderComparators.CellComparer());
    }
    
    public string GetCellValue(Cell cell)
    {
        if (cell.DataType != null && cell.DataType == CellValues.SharedString)
        {
            return _sharedStringItems.Skip(Convert.ToInt32(cell.CellValue!.Text)).First().Text!.Text;
        }
        
        if (cell.DataType != null && cell.DataType == CellValues.String)
        {
            return cell.CellFormula!=null ? string.Empty : cell.CellValue!.Text;
        }
        
        if (cell.DataType != null && cell.DataType == CellValues.InlineString)
        {
            return cell.CellFormula!=null ? string.Empty : cell.InlineString!.Text!.Text;
        }

        return cell.CellValue!.Text;
    }

    public string GetCellValue(RexCell rexCell)
    {
        var (col, row) = rexCell.Val;
        var cell =  GetRowCells(rexCell.Sheet, row).Where(cell =>
        {
            var rc = new RexCell(cell.CellReference!.Value!);
            return rc.Val.Item1 == col;
        }).First();
        return GetCellValue(cell);
    }
    
    public IEnumerable<string> GetCellValues(RexCellRange rexCellRange)
    {
        foreach (var rexCell in rexCellRange)
        {
            Console.WriteLine(rexCell.ToFStr());
            yield return GetCellValue(rexCell);
        }
    }
}