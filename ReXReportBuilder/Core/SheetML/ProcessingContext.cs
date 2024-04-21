using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ReXReportBuilder.Core.parser;
using ReXReportBuilder.Core.SheetML.Resolvers;
using ReXReportBuilder.Core.Utils;
using static ReXReportBuilder.Core.SheetML.RexOrderComparators;

namespace ReXReportBuilder.Core.SheetML;

public class ProcessingContext : IOfficeProcessingContext
{
    private readonly Dictionary<string, SortedDictionary<RexCell, ShiftInfo>> _shiftTables;

    public ProcessingContext()
    {
        _shiftTables = new Dictionary<string, SortedDictionary<RexCell, ShiftInfo>>();
    }

    public Dictionary<string, SortedDictionary<RexCell, ShiftInfo>> GetShiftTables(){ 
        return _shiftTables;
    }

    public void Initialise(SpreadsheetDocument spreadsheet, ExternalDataContext externalDataContext)
    {
        var ssItems = SheetUtils.GetSharedStringItems(spreadsheet).ToArray();
        foreach (var worksheetPart in SheetUtils.GetWorksheetParts(spreadsheet))
        {
            BuildShiftTable(worksheetPart, ssItems, externalDataContext)
                .WithTables(worksheetPart, externalDataContext);
        }
    }

    private ProcessingContext BuildShiftTable((string, WorksheetPart) worksheetPart, SharedStringItem[] ssItems,
        ExternalDataContext externalDataContext)
    {
        var shiftTable = new SortedDictionary<RexCell, ShiftInfo>(new RexCellComparer());

        foreach (var sheetData in worksheetPart.Item2.Worksheet.Elements<SheetData>())
        {
            var cells = sheetData.Elements<Row>()
                .SelectMany(row => row.Elements<Cell>())
                .Where(c=> PivotTableResolver.IsCellPartOfPivotTable(worksheetPart.Item2, c))
                .OrderBy<Cell, Cell>(c=>c, new CellComparer());
            foreach (var cell in cells)
            {
                if (cell.DataType == null || cell.DataType != CellValues.SharedString) continue;
                
                var i = ssItems.Skip(Convert.ToInt32(cell.CellValue!.Text)).First();
                var valToReplace = i.Text!.Text;

                if (!PlaceholderParser.CheckValidParser(valToReplace)) continue;
                
                var referenceData = externalDataContext.GetReferenceData(valToReplace);
                if(referenceData.PlaceHolderType.Equals(Constants.ReXDeleteCell,
                       StringComparison.CurrentCultureIgnoreCase))
                {
                    shiftTable.Add(new RexCell(cell.CellReference?.Value ?? string.Empty)
                        .ShiftAndGet(1, 0), new ShiftInfo(-1, 0));
                } 
                else if (referenceData.PlaceHolderType.Equals(Constants.ReXColumn,
                              StringComparison.CurrentCultureIgnoreCase))
                {
                    var values = referenceData.Value.ToStringList();
                    shiftTable.Add(new RexCell(cell.CellReference?.Value ?? string.Empty)
                        .ShiftAndGet(1, 0), new ShiftInfo(values.Count - 1, 0));
                }
            }
        }
        _shiftTables.Add(worksheetPart.Item1, shiftTable);
        return this;
    }

    private ProcessingContext WithTables((string, WorksheetPart) worksheetPart, ExternalDataContext externalDataContext)
    {
        var sheetName = worksheetPart.Item1;
        var tableRefList = SheetUtils.GetTableRefList(sheetName, worksheetPart.Item2);
        foreach (var table in tableRefList.OrderBy(item => item.Item2, new RangeComparerByRow()))
        {
            switch (table.Item1)
            {
                case Constants.Table:
                    ShiftForTables(table, sheetName, externalDataContext, true);
                    break;
                case Constants.PivotTable:
                    ShiftForPivotTables(table, sheetName, externalDataContext, true);
                    break;
            }
        }
        foreach (var table in tableRefList.OrderBy(item => item.Item2, new RangeComparerByCol()))
        {
            switch (table.Item1)
            {
                case Constants.Table:
                    ShiftForTables(table, sheetName, externalDataContext, false);
                    break;
                case Constants.PivotTable:
                    ShiftForPivotTables(table, sheetName, externalDataContext, false);
                    break;
            }
        }
        return this;
    }

    private void ShiftForTables((string, RexCellRange, OpenXmlPart) table, string sheetName,
        ExternalDataContext externalDataContext, bool isDownShift)
    {
        
        var tableRange = table.Item2;
        if (isDownShift)
        {
            //For Down Shift
            var max = tableRange.GetTableHeaderCells().Max(hc => GetDownShift(sheetName, hc));
            foreach (var tableHeaderCell in tableRange.GetTableHeaderCells())
            {
                var r = GetDownShift(sheetName, tableHeaderCell);
                UpdateShiftInfo(sheetName, tableHeaderCell, max - r, 0);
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
            var rangeWithDownShift = new RexCellRange(ModifyRange(sheetName, tableRange)!);
        
            var max = rangeWithDownShift.GetTableLeftCells().Max(hc => GetLeftShift(sheetName, hc));
            foreach (var tableLeftCell in rangeWithDownShift.GetTableLeftCells())
            {
                var r = GetLeftShift(sheetName, tableLeftCell);
                UpdateShiftInfo(sheetName, tableLeftCell, 0, max - r);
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
    
    private void ShiftForPivotTables((string, RexCellRange, OpenXmlPart) table, string sheetName,
        ExternalDataContext externalDataContext, bool isDownShift)
    {
        var pivotTablePart = (PivotTablePart)table.Item3;
        var rowFields = pivotTablePart.PivotTableDefinition.RowFields!;
        var rowIndices = PivotTableResolver.GetPivotFieldIndices(rowFields.Descendants<Field>());
            
        var colFields = pivotTablePart.PivotTableDefinition.ColumnFields!;
        var colIndices = PivotTableResolver.GetPivotFieldIndices(colFields.Descendants<Field>());
            
        var cacheDefinition = pivotTablePart.PivotTableCacheDefinitionPart?.PivotCacheDefinition!;
        var cacheFields = cacheDefinition.CacheFields;

        var rowFieldsValues = PivotTableResolver.GetPivotFieldValues(rowIndices, cacheFields, externalDataContext);
        var colFieldsValues = PivotTableResolver.GetPivotFieldValues(colIndices, cacheFields, externalDataContext);

        var pivotTableRange = new RexCellRange(pivotTablePart.PivotTableDefinition.Location.Reference.ToString());

        //For Down Shift
        var leftExt = PivotTableResolver.CountPivotFields(colFieldsValues) + 2 - pivotTableRange.GetColumnCount();
        var downExt = PivotTableResolver.CountPivotFields(rowFieldsValues) + 3 + colFieldsValues.Count - 1 - pivotTableRange.GetRowCount();

        if (isDownShift)
        {
            var max = pivotTableRange.GetTableHeaderCells(leftExt).Max(hc => GetDownShift(sheetName, hc));
            foreach (var tableHeaderCell in pivotTableRange.GetTableHeaderCells(leftExt))
            {
                var r = GetDownShift(sheetName, tableHeaderCell);
                UpdateShiftInfo(sheetName, tableHeaderCell, max - r, 0);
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
            var rangeWithDownShift = new RexCellRange(ModifyRange(sheetName, pivotTableRange)!);

            var max = rangeWithDownShift.GetTableLeftCells(downExt).Max(hc => GetLeftShift(sheetName, hc));
            foreach (var tableLeftCell in rangeWithDownShift.GetTableLeftCells(downExt))
            {
                var r = GetLeftShift(sheetName, tableLeftCell);
                UpdateShiftInfo(sheetName, tableLeftCell, 0, max - r);
            }

            foreach (var tableRightCell in rangeWithDownShift.GetTableRightCells(downExt))
            {
                var key = tableRightCell.ShiftAndGet(0, 1);
                UpdateShiftInfo(sheetName, key, 0, leftExt);
            }
        }
    }

    private void UpdateShiftInfo(string sheetName, RexCell key, int shiftDown, int shiftLeft)
    {
        _shiftTables[sheetName][key] = _shiftTables[sheetName].TryGetValue(key, out var k)
            ? new ShiftInfo(k.Down + shiftDown, k.Left + shiftLeft)
            : new ShiftInfo(shiftDown, shiftLeft);
    }

    public (int, int) GetShift(string sheet, RexCell hc)
    {
        var downShift = GetDownShift(sheet, hc);
        var leftShift = GetLeftShift(sheet, hc.ShiftAndGet(downShift, 0));
        return (downShift, leftShift);
    }

    public int GetDownShift(string sheet, RexCell hc)
    {
        return Enumerable.Range(1, hc.Val.Item2)
            .Select(itr => new RexCell(hc.Val.Item1, itr))
            .Where(c => _shiftTables[sheet].ContainsKey(c))
            .Sum(c => _shiftTables[sheet][c].Down);
    }
    
    public int GetLeftShift(string sheet, RexCell hc)
    {
        return Enumerable.Range(1, hc.Val.Item1)
            .Select(itr => new RexCell(itr, hc.Val.Item2))
            .Where(c => _shiftTables[sheet].ContainsKey(c))
            .Sum(c => _shiftTables[sheet][c].Left);
    }
    
    public string? ModifyRange(string sheet, string? referenceValue)
    {
        var a = referenceValue!.Split(":");
        var range = new RexCellRange(sheet, (a[0], a[1]));
        return ModifyRange(sheet, range);
    }
    
    public string? ModifyRange(string sheet, RexCellRange range)
    {
        var clonedRange = (RexCellRange)range.Clone();
        var (tlDown, tlLeft) = GetShift(sheet, range.Tl);
        clonedRange.Tl = range.Tl.ShiftAndGet(tlDown, tlLeft);
        
        var brDown = range.GetTableBottomCells().Select(c=>c.ShiftAndGet(1,0))
            .Max(c => GetDownShift(sheet, c));
        var brLeft = range.GetTableRightCells().Select(c=>c.ShiftAndGet(0,1))
            .Max(c => GetShift(sheet, c).Item2);
        clonedRange.Br = range.Br.ShiftAndGet(brDown, brLeft);

        return clonedRange.ToStr();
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