using System.Collections;
using System.Collections.Immutable;
using DocumentFormat.OpenXml;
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
                .WithTables(worksheetPart, externalDataContext);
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

    private ProcessingContext WithTables((string, WorksheetPart) worksheetPart, ExternalDataContext externalDataContext)
    {
        var sheetName = worksheetPart.Item1;
        var tableRefList = GetTableRefList(worksheetPart.Item2);
        foreach (var table in tableRefList.OrderBy(item => item.Item2, new RangeComparer()))
        {
            switch (table.Item1)
            {
                case "TABLE":
                    ShiftForTables(table, sheetName, externalDataContext);
                    break;
                case "PIVOT_TABLE":
                    ShiftForPivotTables(table, sheetName, externalDataContext);
                    break;
            }
        }
        return this;
    }

    private void ShiftForTables((string, RectCellRange, OpenXmlPart) table, string sheetName,
        ExternalDataContext externalDataContext)
    {
        var tableRange = table.Item2; 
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
    
    private void ShiftForPivotTables((string, RectCellRange, OpenXmlPart) table, string sheetName,
        ExternalDataContext externalDataContext)
    {
        var pivotTablePart = (PivotTablePart)table.Item3;
        var rowFields = pivotTablePart.PivotTableDefinition.RowFields!;
            var rowIndices = rowFields.Descendants<Field>().Select(field =>
            {
                var indexStr = field.GetAttributes().First(att => att.LocalName.Equals("x")).Value!;
                return Int32.Parse(indexStr);
            });
            
            var colFields = pivotTablePart.PivotTableDefinition.ColumnFields!;
            var colIndices = colFields.Descendants<Field>().Select(field =>
            {
                var indexStr = field.GetAttributes().First(att => att.LocalName.Equals("x")).Value!;
                return Int32.Parse(indexStr);
            });
            
            var cacheDefinition = pivotTablePart.PivotTableCacheDefinitionPart?.PivotCacheDefinition!;
            var cacheFields = cacheDefinition.CacheFields;
            
            var rowList = new List<List<string>>();
            foreach (var row in rowIndices)
            {
                var cacheField = cacheFields!.Descendants<CacheField>().ElementAt(row);
                var rowValues = cacheField.SharedItems.Descendants()
                    .SelectMany<OpenXmlElement, string>(item =>
                    {
                        return item switch
                        {
                            NumberItem numberItem => new[] { $"<{numberItem.Val}>" },
                            StringItem stringItem => GetRexDataToReplace(stringItem.Val!.ToString()!, externalDataContext),
                            _ => Enumerable.Empty<string>()
                        };
                    }).ToList();
                rowList.Add(rowValues);
            }

            var colList = new List<List<string>>();
            foreach (var col in colIndices)
            {
                var cacheField = cacheFields!.Descendants<CacheField>().ElementAt(col);
                var colValues = cacheField.SharedItems.Descendants()
                    .SelectMany<OpenXmlElement, string>(item =>
                    {
                        return item switch
                        {
                            NumberItem numberItem => new[] { $"<{numberItem.Val}>" },
                            StringItem stringItem => GetRexDataToReplace(stringItem.Val!.ToString()!, externalDataContext),
                            _ => Enumerable.Empty<string>()
                        };
                    }).ToList();
                colList.Add(colValues);
            }

            var pivotTableRange = new RectCellRange(pivotTablePart.PivotTableDefinition.Location.Reference.ToString());

            var leftExt = CountPivotFields(colList)+2 - (pivotTableRange.Br.Val.Item1 - pivotTableRange.Tl.Val.Item1+1);
            var max = pivotTableRange.GetTableHeaderCells(leftExt).Max(hc => GetDownShift(sheetName, hc));
            foreach (var tableHeaderCell in pivotTableRange.GetTableHeaderCells(leftExt))
            {
                var key = tableHeaderCell;
                var r = GetDownShift(sheetName, tableHeaderCell);
                _shiftTables[sheetName][key] = _shiftTables[sheetName].TryGetValue(key, out var k)
                    ? new ShiftInfo(k.Down + max-r, k.Left)
                    : new ShiftInfo(max-r, 0);
            }

            max = CountPivotFields(rowList) + 3 + colList.Count - 1;
            foreach (var tableBottomCell in pivotTableRange.GetTableBottomCells(leftExt))
            {
                var key = tableBottomCell.ShiftAndGet(1,0);
                var r = pivotTableRange.Br.Val.Item2 - pivotTableRange.Tl.Val.Item2;
                _shiftTables[sheetName][key] = _shiftTables[sheetName].TryGetValue(key, out var k)
                    ? new ShiftInfo(k.Down + max-r, k.Left)
                    : new ShiftInfo(max-r, 0);
            }    
    }

    private List<string> GetRexDataToReplace(string valToReplace, ExternalDataContext externalDataContext)
    {
        if (PlaceholderParser.CheckValidParser(valToReplace))
        {
            var reference = externalDataContext.GetReferenceData(valToReplace);
            if (reference.PlaceHolderType.Equals(Constants.ReXSingleValue, StringComparison.CurrentCultureIgnoreCase))
            {
                return new List<string>() { $"<{reference.Value}>" };
            }
            else if (reference.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
            {
                return ((List<string>)reference.Value).Select(s=>$"<{s}>").ToList();
            }
        }
        else
        {
            return new List<string>() { $"<{valToReplace}>" };
        }

        return new List<string>();
    }

    private int CountPivotFields(List<List<string>> fieldValues)
    {
        int count = 0;
        List<string> a = new List<string>();
        foreach (var rvals in fieldValues)
        {
            if (!a.Any())
            {
                count += rvals.Distinct().Count();
                a = rvals;
            }
            else
            {
                a = rvals.Zip(a, (x, y) => x + y).ToList();
                count += a.Distinct().Count();
            }
        }

        return count;
    }
    
    private List<(string, RectCellRange, OpenXmlPart)> GetTableRefList(WorksheetPart worksheetPart)
    {
        List<(string, RectCellRange, OpenXmlPart)> tableRefList = new List<(string, RectCellRange, OpenXmlPart)>();
        foreach (var tableDefinition in worksheetPart.GetPartsOfType<TableDefinitionPart>())
        {
            var refString = tableDefinition.Table.GetAttributes()
                .Where(attr => attr.LocalName.Equals("ref"))
                .Select(attr=>attr.Value!.Split(":"))
                .First();
            tableRefList.Add(("TABLE", new RectCellRange(refString[0], refString[1]), tableDefinition));
        }
        
        foreach (var pivotTablePart in worksheetPart.GetPartsOfType<PivotTablePart>())
        {
            var tableDefinition = pivotTablePart.PivotTableDefinition;
            var refString = tableDefinition.Location.Reference.ToString().Split(":");
            tableRefList.Add(("PIVOT_TABLE", new RectCellRange(refString[0], refString[1]), pivotTablePart));
        }

        return tableRefList;
    }
    
    public int GetDownShift(string sheet, RectCell hc)
    {
        return Enumerable.Range(1, hc.Val.Item2)
            .Select(itr => new RectCell(hc.Val.Item1, itr))
            .Where(c => _shiftTables[sheet].ContainsKey(c))
            .Sum(c => _shiftTables[sheet][c].Down);
    }
    
    public int GetLeftShift(string sheet, RectCell hc)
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