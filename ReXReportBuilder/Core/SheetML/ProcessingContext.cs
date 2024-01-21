using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using static ReXReportBuilder.Core.SheetML.RexOrderComparators;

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
                .Where(c=> PivotTableResolver.IsCellPartOfPivotTable(worksheetPart.Item2, c))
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

    private ProcessingContext WithTables((string, WorksheetPart) worksheetPart, ExternalDataContext externalDataContext)
    {
        var sheetName = worksheetPart.Item1;
        var tableRefList = SheetUtils.GetTableRefList(worksheetPart.Item2);
        foreach (var table in tableRefList.OrderBy(item => item.Item2, new RangeComparerByRow()))
        {
            switch (table.Item1)
            {
                case "TABLE":
                    ShiftForTables(table, sheetName, externalDataContext, true);
                    break;
                case "PIVOT_TABLE":
                    ShiftForPivotTables(table, sheetName, externalDataContext, true);
                    break;
            }
        }
        foreach (var table in tableRefList.OrderBy(item => item.Item2, new RangeComparerByCol()))
        {
            switch (table.Item1)
            {
                case "TABLE":
                    ShiftForTables(table, sheetName, externalDataContext, false);
                    break;
                case "PIVOT_TABLE":
                    ShiftForPivotTables(table, sheetName, externalDataContext, false);
                    break;
            }
        }
        return this;
    }

    private void ShiftForTables((string, RectCellRange, OpenXmlPart) table, string sheetName,
        ExternalDataContext externalDataContext, bool isDownShift)
    {
        
        var tableRange = table.Item2;
        if (isDownShift)
        {
            //For Down Shift
            var max = tableRange.GetTableHeaderCells().Max(hc => GetDownShift(sheetName, hc));
            foreach (var tableHeaderCell in tableRange.GetTableHeaderCells())
            {
                var key = tableHeaderCell;
                var r = GetDownShift(sheetName, tableHeaderCell);
                UpdateShiftInfo(sheetName, key, max - r, 0);
            }

            max = tableRange.GetTableBottomCells().Max(hc => GetDownShift(sheetName, hc.ShiftAndGet(1, 0)));
            foreach (var tableBottomCell in tableRange.GetTableBottomCells())
            {
                var key = tableBottomCell.ShiftAndGet(1, 0);
                var r = GetDownShift(sheetName, key);
                UpdateShiftInfo(sheetName, key, max - r, 0);
            }
        }
        else
        {
            //For Left Shift
            var rangeWithDownShift = new RectCellRange(ModifyRange(sheetName, tableRange)!);
        
            var max = rangeWithDownShift.GetTableLeftCells().Max(hc => GetLeftShift(sheetName, hc));
            foreach (var tableLeftCell in rangeWithDownShift.GetTableLeftCells())
            {
                var key = tableLeftCell;
                var r = GetLeftShift(sheetName, tableLeftCell);
                UpdateShiftInfo(sheetName, key, 0, max - r);
            }

            max = tableRange.GetTableRightCells().Max(hc => GetLeftShift(sheetName, hc.ShiftAndGet(0,1)));
            foreach (var tableRightCell in rangeWithDownShift.GetTableRightCells())
            {
                var key = tableRightCell.ShiftAndGet(0,1);
                var r = GetLeftShift(sheetName, key);
                UpdateShiftInfo(sheetName, key, 0, max-r);
            }    
        }
    }
    
    private void ShiftForPivotTables((string, RectCellRange, OpenXmlPart) table, string sheetName,
        ExternalDataContext externalDataContext, bool isDownShift)
    {
        var pivotTablePart = (PivotTablePart)table.Item3;
        var rowFields = pivotTablePart.PivotTableDefinition.RowFields!;
        var rowIndices = GetFieldIndices(rowFields.Descendants<Field>());
            
        var colFields = pivotTablePart.PivotTableDefinition.ColumnFields!;
        var colIndices = GetFieldIndices(colFields.Descendants<Field>());
            
        var cacheDefinition = pivotTablePart.PivotTableCacheDefinitionPart?.PivotCacheDefinition!;
        var cacheFields = cacheDefinition.CacheFields;

        var rowFieldsValues = GetFieldValues(rowIndices, cacheFields, externalDataContext);
        var colFieldsValues = GetFieldValues(colIndices, cacheFields, externalDataContext);

        var pivotTableRange = new RectCellRange(pivotTablePart.PivotTableDefinition.Location.Reference.ToString());

        //For Down Shift
        var leftExt = CountPivotFields(colFieldsValues) + 2 - pivotTableRange.GetColumnCount();
        var downExt = CountPivotFields(rowFieldsValues) + 3 + colFieldsValues.Count - 1 - pivotTableRange.GetRowCount();

        if (isDownShift)
        {
            var max = pivotTableRange.GetTableHeaderCells(leftExt).Max(hc => GetDownShift(sheetName, hc));
            foreach (var tableHeaderCell in pivotTableRange.GetTableHeaderCells(leftExt))
            {
                var key = tableHeaderCell;
                var r = GetDownShift(sheetName, tableHeaderCell);
                UpdateShiftInfo(sheetName, key, max - r, 0);
            }

            foreach (var tableBottomCell in pivotTableRange.GetTableBottomCells(leftExt))
            {
                var key = tableBottomCell.ShiftAndGet(1, 0);
                UpdateShiftInfo(sheetName, key, downExt, 0);
            }
        }
        else
        {
            //For Left Shift
            var rangeWithDownShift = new RectCellRange(ModifyRange(sheetName, pivotTableRange)!);

            var max = rangeWithDownShift.GetTableLeftCells(downExt).Max(hc => GetLeftShift(sheetName, hc));
            foreach (var tableLeftCell in rangeWithDownShift.GetTableLeftCells(downExt))
            {
                var key = tableLeftCell;
                var r = GetLeftShift(sheetName, tableLeftCell);
                UpdateShiftInfo(sheetName, key, 0, max - r);
            }

            foreach (var tableRightCell in rangeWithDownShift.GetTableRightCells(downExt))
            {
                var key = tableRightCell.ShiftAndGet(0, 1);
                UpdateShiftInfo(sheetName, key, 0, leftExt);
            }
        }
    }

    private void UpdateShiftInfo(string sheetName, RectCell key, int shiftDown, int shiftLeft)
    {
        _shiftTables[sheetName][key] = _shiftTables[sheetName].TryGetValue(key, out var k)
            ? new ShiftInfo(k.Down + shiftDown, k.Left + shiftLeft)
            : new ShiftInfo(shiftDown, shiftLeft);
    }

    private IEnumerable<int> GetFieldIndices(IEnumerable<Field> fields)
    {
        return fields.Select(field =>
        {
            var indexStr = field.GetAttributes().First(att => att.LocalName.Equals("x")).Value!;
            return Int32.Parse(indexStr);
        });
    }

    private List<List<string>> GetFieldValues(IEnumerable<int> indices, CacheFields? cacheFields, ExternalDataContext externalDataContext)
    {
        var fieldValueList = new List<List<string>>();
        foreach (var index in indices)
        {
            var cacheField = cacheFields!.Descendants<CacheField>().ElementAt(index);
            var fieldValues = cacheField.SharedItems.Descendants()
                .SelectMany<OpenXmlElement, string>(item =>
                {
                    return item switch
                    {
                        NumberItem numberItem => new[] { $"<{numberItem.Val}>" },
                        StringItem stringItem => GetRexDataToReplace(stringItem.Val!.ToString()!, externalDataContext),
                        _ => Enumerable.Empty<string>()
                    };
                }).ToList();
            fieldValueList.Add(fieldValues);
        }

        return fieldValueList;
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
            if (reference.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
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
            a = !a.Any() ? rvals : rvals.Zip(a, (x, y) => x + y).ToList();
            count += a.Distinct().Count();
        }
        return count;
    }
    
    public (int, int) GetShift(string sheet, RectCell hc)
    {
        var downShift = GetDownShift(sheet, hc);
        var leftShift = GetLeftShift(sheet, hc.ShiftAndGet(downShift, 0));
        return (downShift, leftShift);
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
        return Enumerable.Range(1, hc.Val.Item1)
            .Select(itr => new RectCell(itr, hc.Val.Item2))
            .Where(c => _shiftTables[sheet].ContainsKey(c))
            .Sum(c => _shiftTables[sheet][c].Left);
    }
    
    public string? ModifyRange(string sheet, string? referenceValue)
    {
        var a = referenceValue!.Split(":");
        var range = new RectCellRange(a[0], a[1]);
        return ModifyRange(sheet, range);
    }
    
    public string? ModifyRange(string sheet, RectCellRange range)
    {
        var crange = (RectCellRange)range.Clone();
        var (tlDown, tlLeft) = GetShift(sheet, range.Tl);
        crange.Tl = range.Tl.ShiftAndGet(tlDown, tlLeft);
        
        var brDown = range.GetTableBottomCells().Select(c=>c.ShiftAndGet(1,0))
            .Max(c => GetDownShift(sheet, c));
        var brLeft = range.GetTableRightCells().Select(c=>c.ShiftAndGet(0,1))
            .Max(c => GetShift(sheet, c).Item2);
        crange.Br = range.Br.ShiftAndGet(brDown, brLeft);

        return crange.ToStr();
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