using System.Collections.Immutable;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using static ReXReportBuilder.Core.SheetML.RowOrderComparators;

namespace ReXReportBuilder.Core.SheetML;

public class ProcessingContext
{
    private readonly Dictionary<string, SortedDictionary<RectCell, ShiftInfo>> _shiftTables;

    public ProcessingContext()
    {
        _shiftTables = new();
    }

    public Dictionary<string, SortedDictionary<RectCell, ShiftInfo>> GetShiftTables(){ 
        return _shiftTables;
    }

    public void Initialise(SpreadsheetDocument spreadsheet, ExternalDataContext externalDataContext)
    {
        var ssItems = SheetUtils.GetSharedStringItems(spreadsheet);
        foreach (var worksheetPart in SheetUtils.GetWorksheetParts(spreadsheet))
        {
            BuildShiftTable(worksheetPart, ssItems, externalDataContext)
                .WithTables(worksheetPart)
                .WithPivotTables(worksheetPart, externalDataContext);
        }
    }

    private ProcessingContext BuildShiftTable((string, WorksheetPart) worksheetPart, IEnumerable<SharedStringItem> ssItems,
        ExternalDataContext externalDataContext)
    {
        var shiftTable = new SortedDictionary<RectCell, ShiftInfo>(new RexCellComparer());

        foreach (var sheetData in worksheetPart.Item2.Worksheet.Elements<SheetData>())
        {
            var cells = sheetData.Elements<Row>()
                .SelectMany(row => row.Elements<Cell>())
                .Where(c=> IncludeInShiftTable(worksheetPart.Item2, c))
                .OrderBy<Cell, Cell>(c=>c, new CellComparer());
            foreach (var cell in cells)
            {
                if (cell.DataType != null && cell.DataType == CellValues.SharedString)
                {
                    var i = ssItems.Skip(Convert.ToInt32(cell.CellValue.Text)).First();
                    var valToReplace = i.Text.Text;
                    
                    if (PlaceholderParser.CheckValidParser(valToReplace))
                    {
                        var referenceData = externalDataContext.GetReferenceData(valToReplace);
                        if (referenceData.PlaceHolderType.Equals("Column", StringComparison.CurrentCultureIgnoreCase))
                        {
                            var values = (List<string>)referenceData.Value;
                            shiftTable.Add(new RectCell(cell.CellReference.Value)
                                .ShiftAndGet(1, 0), new ShiftInfo(values.Count-1, 0));
                        }
                    }
                }
            }
        }
        _shiftTables.Add(worksheetPart.Item1, shiftTable);
        return this;
    }

    private bool IncludeInShiftTable(WorksheetPart worksheetPart, Cell cell)
    {
        foreach (var tableDefinition in worksheetPart.GetPartsOfType<PivotTablePart>())
        {
            var rectCellRange = new RectCellRange(tableDefinition.PivotTableDefinition.Location.Reference);
            if (rectCellRange.Contains(new RectCell(cell.CellReference.Value)))
            {
                return false;
            }
        }
        return true;
    }

    private ProcessingContext WithTables((string, WorksheetPart) worksheetPart)
    {
        var sheetName = worksheetPart.Item1;
        var tableRefDict = GetTableRefDictonary(worksheetPart.Item2);
        foreach (var tableRange in tableRefDict.Values.ToImmutableSortedSet(new RangeComparer()))
        {
            var max = tableRange.GetTableHeaderCells().Max(hc => GetDownShift(sheetName, hc));
            foreach (var tableHeaderCell in tableRange.GetTableHeaderCells())
            {
                var key = tableHeaderCell;
                var r = GetDownShift(sheetName, tableHeaderCell);
                _shiftTables[sheetName][key] = _shiftTables[sheetName].TryGetValue(key, out var k)
                    ? new ShiftInfo(k.Down + max-r, k.Left)
                    : new ShiftInfo(max-r, 0);
            }
        
            max = tableRange.GetTableBottomCells().Max(hc => GetDownShift(sheetName, hc.ShiftAndGet(1,0)));
            foreach (var tableBottomCell in tableRange.GetTableBottomCells())
            {
                var key = tableBottomCell.ShiftAndGet(1,0);
                var r = GetDownShift(sheetName, key);
                _shiftTables[sheetName][key] = _shiftTables[sheetName].TryGetValue(key, out var k)
                    ? new ShiftInfo(k.Down + max-r, k.Left)
                    : new ShiftInfo(max-r, 0);
            }
        }
        return this;
    }
    
    private ProcessingContext WithPivotTables((string, WorksheetPart) worksheetPart,
        ExternalDataContext externalDataContext)
    {
        //TODO: to calculate the width and height of the pivot table using the unique values from externalDatContext
        return this;
    }
    
    private Dictionary<string, RectCellRange> GetTableRefDictonary(WorksheetPart worksheetPart)
    {
        var tableRefDict = new Dictionary<string, RectCellRange>();
        foreach (var tableDefinition in worksheetPart.GetPartsOfType<TableDefinitionPart>())
        {
            var refString = tableDefinition.Table.GetAttributes()
                .Where(attr => attr.LocalName.Equals("ref"))
                .Select(attr=>attr.Value!.Split(":"))
                .First();
            tableRefDict.Add(tableDefinition.Uri.ToString(), new RectCellRange(refString[0], refString[1]));
        }

        return tableRefDict;
    }
    
    public int GetDownShift(string sheet, RectCell hc)
    {
        return Enumerable.Range(1, hc.Val.Item2)
            .Select(itr => new RectCell(hc.Val.Item1, itr))
            .Where(c => _shiftTables[sheet].ContainsKey(c))
            .Sum(c => _shiftTables[sheet][c].Down);
    }
    
    public string? ModifyRange(string sheet, string? referenceValue)
    {
        var a = referenceValue!.Split(":");
        var tableRange = new RectCellRange(a[0], a[1]);
        tableRange.Tl = tableRange.Tl.ShiftAndGet(GetDownShift(sheet, tableRange.Tl),0);
        
        int ar = tableRange.GetTableBottomCells().Select(c=>c.ShiftAndGet(1,0))
            .Max(c => GetDownShift(sheet, c));
        tableRange.Br = tableRange.Br.ShiftAndGet(ar,0);

        return tableRange.ToStr();
    }
}

public class ShiftInfo
{
    public int Down { get; }
    public int Left { get; }

    public ShiftInfo(int down, int left)
    {
        Down = down;
        Left = left;
    }
}