using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML;

public abstract class RexOrderComparators
{
    public class RangeComparerByRow : IComparer<RexCellRange>
    {
        public int Compare(RexCellRange? x, RexCellRange? y)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            if (y == null) throw new ArgumentNullException(nameof(y));
            return x.Tl.Val.Item2 - y.Tl.Val.Item2 == 0
                ? x.Tl.Val.Item1 - y.Tl.Val.Item1
                : x.Tl.Val.Item2 - y.Tl.Val.Item2;
        }
    }
    
    public class RangeComparerByCol : IComparer<RexCellRange>
    {
        public int Compare(RexCellRange? x, RexCellRange? y)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            if (y == null) throw new ArgumentNullException(nameof(y));
            return x.Tl.Val.Item1 - y.Tl.Val.Item1 == 0
                ? x.Tl.Val.Item2 - y.Tl.Val.Item2
                : x.Tl.Val.Item1 - y.Tl.Val.Item1;
        }
    }

    public class RexCellComparer : IComparer<RexCell>
    {
        public int Compare(RexCell? x, RexCell? y)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            if (y == null) throw new ArgumentNullException(nameof(y));
            return x.Val.Item1 - y.Val.Item1 == 0
                ? x.Val.Item2 - y.Val.Item2
                : x.Val.Item1 - y.Val.Item1;
        }
    }

    public class CellComparer : IComparer<Cell>
    {
        public int Compare(Cell? x, Cell? y)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            if (y == null) throw new ArgumentNullException(nameof(y));
            return new RexCellComparer()
                .Compare(new RexCell(x.CellReference!.Value!), new RexCell(y.CellReference!.Value!));
        }
    }
}