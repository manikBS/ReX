using System.Collections;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML;

public class RexCellRange : IEnumerable<RexCell>, ICloneable
{
    public string Sheet { get; }
    public RexCellRange(string range) : this(null, range)
    {}
    
    public RexCellRange(string sheet, string range)
    {
        Sheet = sheet;
        var s = range.Split(":");
        Tl = new RexCell(s[0]);
        Br = new RexCell(s[1]);
    }
    public RexCellRange(string sheet, (string, string) range)
    {
        var (tl, br) = range;
        Sheet = sheet;
        Tl = new RexCell(tl);
        Br = new RexCell(br);
    }

    public RexCell Tl { get; set; }

    public RexCell Br { get; set; }

    public IEnumerable<RexCell> GetTableHeaderCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item1, Br.Val.Item1 - Tl.Val.Item1 + extend + 1)
            .Select(itr => new RexCell(itr, Tl.Val.Item2))
            .ToList();
    }

    public IEnumerable<RexCell> GetTableBottomCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item1, Br.Val.Item1 - Tl.Val.Item1 + extend + 1)
            .Select(itr => new RexCell(itr, Br.Val.Item2))
            .ToList();
    }
    
    public IEnumerable<RexCell> GetTableRightCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item2, Br.Val.Item2 - Tl.Val.Item2 + extend + 1)
            .Select(itr => new RexCell(Br.Val.Item1, itr))
            .ToList();
    }
    
    public IEnumerable<RexCell> GetTableLeftCells(int extend=0)
    {
        return Enumerable.Range(Tl.Val.Item2, Br.Val.Item2 - Tl.Val.Item2 + extend + 1)
            .Select(itr => new RexCell(Tl.Val.Item1, itr))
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

    public bool Contains(RexCell rc)
    {
        return (rc.Val.Item1 >= Tl.Val.Item1 && rc.Val.Item1 <= Br.Val.Item1) &&
               (rc.Val.Item2 >= Tl.Val.Item2 && rc.Val.Item2 <= Br.Val.Item2);
    }

    public object Clone()
    {
        return new RexCellRange(Sheet, (Tl.ToStr() , Br.ToStr()));
    }

    public IEnumerator<RexCell> GetEnumerator()
    {
        foreach (var colItr in Enumerable.Range(Tl.Val.Item1, Br.Val.Item1 - Tl.Val.Item1 + 1))
        {
            foreach (var rowItr in Enumerable.Range(Tl.Val.Item2, Br.Val.Item2 - Tl.Val.Item2 + 1))
            {
                yield return new RexCell(Sheet, colItr, rowItr);
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}