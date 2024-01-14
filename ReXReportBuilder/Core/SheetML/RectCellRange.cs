using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML;

public class RectCell
{
    private readonly string sheet;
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

public class RectCellRange : ICloneable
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

    public IEnumerable<RectCell> GetTableHeaderCells(int extend=0)
    {
        return Enumerable.Range(tl.Val.Item1, br.Val.Item1 - tl.Val.Item1 + extend + 1)
            .Select(itr => new RectCell(itr, tl.Val.Item2))
            .ToList();
    }

    public IEnumerable<RectCell> GetTableBottomCells(int extend=0)
    {
        return Enumerable.Range(tl.Val.Item1, br.Val.Item1 - tl.Val.Item1 + extend + 1)
            .Select(itr => new RectCell(itr, br.Val.Item2))
            .ToList();
    }
    
    public IEnumerable<RectCell> GetTableRightCells(int extend=0)
    {
        return Enumerable.Range(tl.Val.Item2, br.Val.Item2 - tl.Val.Item2 + extend + 1)
            .Select(itr => new RectCell(br.Val.Item1, itr))
            .ToList();
    }
    
    public IEnumerable<RectCell> GetTableLeftCells(int extend=0)
    {
        return Enumerable.Range(tl.Val.Item2, br.Val.Item2 - tl.Val.Item2 + extend + 1)
            .Select(itr => new RectCell(tl.Val.Item1, itr))
            .ToList();
    }
    
    public int GetRowCount()
    {
        return Br.Val.Item2 - Tl.Val.Item2 + 1;
    }

    public int GetColumnCount()
    {
        return Br.Val.Item1 - Tl.Val.Item1 + 1;
    }

    public string? ToStr()
    {
        return tl.ToStr() + ":" + br.ToStr();
    }
    
    public string ToFStr() => tl.ToFStr() + ":" + br.ToFStr();

    public bool Contains(RectCell rc)
    {
        return (rc.Val.Item1 >= tl.Val.Item1 && rc.Val.Item1 <= br.Val.Item1) &&
               (rc.Val.Item2 >= tl.Val.Item2 && rc.Val.Item2 <= br.Val.Item2);
    }

    public object Clone()
    {
        return new RectCellRange(Tl.ToStr() , Br.ToStr());
    }
}