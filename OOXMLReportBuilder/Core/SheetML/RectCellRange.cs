using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Spreadsheet;

namespace OOXMLReportBuilder.Core.SheetML;

public class RectCell
{
    private readonly Tuple<int, int> val;

    public RectCell(int col, int row)
    {
        val = new Tuple<int, int>(col, row);
    }
    
    public RectCell(string cellStr)
    {
        Regex regex = new Regex(@"^([a-zA-Z]+)(\d+)");
        var cref = regex.Match(cellStr);
        val = new Tuple<int, int>(ColToInt(cref.Groups[1].Value), int.Parse(cref.Groups[2].Value));
    }

    public Tuple<int, int> Val => val;

    public RectCell ShiftAndGet(int down, int left) => 
        new((Val.Item1 + left) > 0 ? Val.Item1 + left : throw new Exception("Invalid Cell"), 
            (Val.Item2 + down) > 0 ? Val.Item2 + down : throw new Exception("Invalid Cell"));

    public string ToStr() => IntToCol(val.Item1) + val.Item2;
    
    public string ToFStr() => "$" + IntToCol(val.Item1) + "$" + val.Item2;

    public static int ColToInt(string columnName) =>
        columnName.Aggregate(0, (result, c) => result * 26 + c - 'A' + 1);

    public static string IntToCol(int columnNumber)
    {
        string columnName = "";
        while (columnNumber > 0)
        {
            int remainder = (columnNumber - 1) % 26;
            columnName = (char)('A' + remainder) + columnName;
            columnNumber = (columnNumber - 1) / 26;
        }

        return columnName;
    }
}

public class RectCellRange
{
    private RectCell tl;
    private RectCell br;
    
    public RectCellRange(string range)
    {
        var s = range.Split(":");
        this.tl = new RectCell(s[0]);
        this.br = new RectCell(s[1]);
    }
    public RectCellRange(string tl, string br)
    {
        this.tl = new RectCell(tl);
        this.br = new RectCell(br);
    }

    public RectCell Tl
    {
        get => tl;
        set => tl = value;
    }

    public RectCell Br
    {
        get => br;
        set => br = value;
    }

    public IEnumerable<RectCell> GetTableHeaderCells()
    {
        return Enumerable.Range(tl.Val.Item1, br.Val.Item1 - tl.Val.Item1 + 1)
            .Select(itr => new RectCell(itr, tl.Val.Item2))
            .ToList();
    }
    
    public IEnumerable<RectCell> GetTableLeftCells()
    {
        return Enumerable.Range(tl.Val.Item2, br.Val.Item2 - tl.Val.Item2 + 1)
            .Select(itr => new RectCell(tl.Val.Item1, itr))
            .ToList();
    }
    
    public IEnumerable<RectCell> GetTableBottomCells()
    {
        return Enumerable.Range(tl.Val.Item1, br.Val.Item1 - tl.Val.Item1 + 1)
            .Select(itr => new RectCell(itr, br.Val.Item2))
            .ToList();
    }

    public string? ToStr()
    {
        return tl.ToStr() + ":" + br.ToStr();
    }
    
    public string ToFStr() => tl.ToFStr() + ":" + br.ToFStr();
}

public class RowOrderComparer : IComparer<RectCellRange>
{
    public int Compare(RectCellRange x, RectCellRange y) => 
        x.Tl.Val.Item2 - y.Tl.Val.Item2 == 0
        ? x.Tl.Val.Item1 - y.Tl.Val.Item1
        : x.Tl.Val.Item2 - y.Tl.Val.Item2;
}

class RowOrderStrComparer : IComparer<string>
{
    public int Compare(string x, string y)
    {
        var cellx = new RectCell(x);
        var celly = new RectCell(y);
        return cellx.Val.Item1 - celly.Val.Item1 == 0
            ? cellx.Val.Item2 - celly.Val.Item2
            : cellx.Val.Item1 - celly.Val.Item1;
    }
}

class RowOrderCellComparer : IComparer<Cell>
{
    public int Compare(Cell x, Cell y)
    {
        return new RowOrderStrComparer()
            .Compare(x.CellReference.Value, y.CellReference.Value);
    }
}