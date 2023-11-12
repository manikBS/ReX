using System.Collections.Immutable;
using DocumentFormat.OpenXml.Spreadsheet;

namespace OOXMLReportBuilder.Core.SheetML;

public class ShiftTable
{
    public static SortedDictionary<string, Tuple<int, int>> GenerateShiftTable(IEnumerable<Cell> cells,
        IEnumerable<SharedStringItem> ssItems, Dictionary<string, RectCellRange> tableRefDict, ExternalDataContext externalDataContext)
    {
        SortedDictionary<string, Tuple<int, int>> shiftTable = new SortedDictionary<string, Tuple<int, int>>(new RowOrderStrComparer());

        foreach (var cell in cells)
        {
            if (cell.DataType != null && cell.DataType == CellValues.SharedString)
            {
                SharedStringItem i = ssItems.Skip(Convert.ToInt32(cell.CellValue.Text)).First();
                string valToReplace = i.Text.Text;
                if (PlaceholderParser.CheckValidParser(valToReplace))
                {
                    ExternalDataContext.ReferenceData reff = externalDataContext.GetReferenceData(valToReplace);
                    if (reff.PlaceHolderType.Equals("Column", StringComparison.CurrentCultureIgnoreCase))
                    {
                        List<string> vals = (List<string>)reff.Value;
                        shiftTable.Add(new RectCell(cell.CellReference.Value).ShiftAndGet(1, 0).ToStr(), new Tuple<int, int>(vals.Count-1, 0));
                    }
                }
            }
        }
        
        foreach (var tableRange in tableRefDict.Values.ToImmutableSortedSet(new RowOrderComparer()))
        {
            GetMaxDownShift(shiftTable, tableRange);
        }

        return shiftTable;
    }

    private static void GetMaxDownShift(SortedDictionary<string, Tuple<int, int>> shiftTable, RectCellRange tableRange)
    {
        var max = tableRange.GetTableHeaderCells().Max(hc => GetDownShift(hc, shiftTable));
        foreach (var tableHeaderCell in tableRange.GetTableHeaderCells())
        {
            try
            {
                var sc = tableHeaderCell.ShiftAndGet(-1, 0);
                var key = sc.ToStr();
                var r = GetDownShift(tableHeaderCell, shiftTable);
                shiftTable[key] = shiftTable.TryGetValue(key, out var k)
                    ? new Tuple<int, int>(k.Item1 + max-r, k.Item2)
                    : new Tuple<int, int>(max-r, 0);
            }
            catch (Exception e)
            {
                // ignored
            }
        }
    }

    public static int GetDownShift(RectCell hc, SortedDictionary<string, Tuple<int, int>> shiftTable)
    {
        return Enumerable.Range(1, hc.Val.Item2)
            .Select(itr => new RectCell(hc.Val.Item1, itr))
            .Where(c => shiftTable.ContainsKey(c.ToStr()))
            .Sum(c => shiftTable[c.ToStr()].Item1);
    }
}