namespace ReXReportBuilder.Core.SheetML;

public class RectCellRange : ICloneable
{
    public RectCellRange(string range)
    {
        var s = range.Split(":");
        Tl = new RectCell(s[0]);
        Br = new RectCell(s[1]);
    }
    public RectCellRange(string tl, string br)
    {
        Tl = new RectCell(tl);
        Br = new RectCell(br);
    }

    public RectCell Tl { get; set; }

    public RectCell Br { get; set; }

    public IEnumerable<RectCell> GetTableHeaderCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item1, Br.Val.Item1 - Tl.Val.Item1 + extend + 1)
            .Select(itr => new RectCell(itr, Tl.Val.Item2))
            .ToList();
    }

    public IEnumerable<RectCell> GetTableBottomCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item1, Br.Val.Item1 - Tl.Val.Item1 + extend + 1)
            .Select(itr => new RectCell(itr, Br.Val.Item2))
            .ToList();
    }
    
    public IEnumerable<RectCell> GetTableRightCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item2, Br.Val.Item2 - Tl.Val.Item2 + extend + 1)
            .Select(itr => new RectCell(Br.Val.Item1, itr))
            .ToList();
    }
    
    public IEnumerable<RectCell> GetTableLeftCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item2, Br.Val.Item2 - Tl.Val.Item2 + extend + 1)
            .Select(itr => new RectCell(Tl.Val.Item1, itr))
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
        return Tl.ToStr() + ":" + Br.ToStr();
    }
    
    public string ToFStr() => Tl.ToFStr() + ":" + Br.ToFStr();

    public bool Contains(RectCell rc)
    {
        return (rc.Val.Item1 >= Tl.Val.Item1 && rc.Val.Item1 <= Br.Val.Item1) &&
               (rc.Val.Item2 >= Tl.Val.Item2 && rc.Val.Item2 <= Br.Val.Item2);
    }

    public object Clone()
    {
        return new RectCellRange(Tl.ToStr() , Br.ToStr());
    }
}