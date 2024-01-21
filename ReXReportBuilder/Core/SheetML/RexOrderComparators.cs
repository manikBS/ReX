using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML;

public abstract class RexOrderComparators
{
    public class RangeComparerByRow : IComparer<RectCellRange>
    {
        public int Compare(RectCellRange x, RectCellRange y) => 
            x.Tl.Val.Item2 - y.Tl.Val.Item2 == 0
                ? x.Tl.Val.Item1 - y.Tl.Val.Item1
                : x.Tl.Val.Item2 - y.Tl.Val.Item2;
    }
    
    public class RangeComparerByCol : IComparer<RectCellRange>
    {
        public int Compare(RectCellRange x, RectCellRange y) => 
            x.Tl.Val.Item1 - y.Tl.Val.Item1 == 0
                ? x.Tl.Val.Item2 - y.Tl.Val.Item2
                : x.Tl.Val.Item1 - y.Tl.Val.Item1;
    }

    public class RexCellComparer : IComparer<RectCell>
    {
        public int Compare(RectCell x, RectCell y)
        {
            return x.Val.Item1 - y.Val.Item1 == 0
                ? x.Val.Item2 - y.Val.Item2
                : x.Val.Item1 - y.Val.Item1;
        }
    }

    public class CellComparer : IComparer<Cell>
    {
        public int Compare(Cell x, Cell y)
        {
            return new RexCellComparer()
                .Compare(new RectCell(x.CellReference.Value), new RectCell(y.CellReference.Value));
        }
    }
}