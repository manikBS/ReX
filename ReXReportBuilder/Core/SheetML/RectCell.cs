using System.Text.RegularExpressions;

namespace ReXReportBuilder.Core.SheetML;

public class RectCell
{
    private readonly string sheet;
    
    public RectCell(string sheet, int col, int row)
    {
        this.sheet = sheet!;
        Val = new Tuple<int, int>(col, row);
    }

    public RectCell(int col, int row)
    {
        sheet = null!;
        Val = new Tuple<int, int>(col, row);
    }
    
    public RectCell(string cellStr)
    {
        sheet = null!;
        var regex = new Regex(@"^([a-zA-Z]+)(\d+)");
        var cref = regex.Match(cellStr);
        Val = new Tuple<int, int>(ColToInt(cref.Groups[1].Value), int.Parse(cref.Groups[2].Value));
    }

    public Tuple<int, int> Val { get; }

    public RectCell ShiftAndGet(int down, int left) => 
        new((Val.Item1 + left) > 0 ? Val.Item1 + left : throw new Exception("Invalid Cell"), 
            (Val.Item2 + down) > 0 ? Val.Item2 + down : throw new Exception("Invalid Cell"));

    public string ToStr() => IntToCol(Val.Item1) + Val.Item2;
    
    public string ToFStr() => "$" + IntToCol(Val.Item1) + "$" + Val.Item2;

    public static int ColToInt(string columnName) =>
        columnName.Aggregate(0, (result, c) => result * 26 + c - 'A' + 1);

    public static string IntToCol(int columnNumber)
    {
        var columnName = "";
        while (columnNumber > 0)
        {
            var remainder = (columnNumber - 1) % 26;
            columnName = (char)('A' + remainder) + columnName;
            columnNumber = (columnNumber - 1) / 26;
        }

        return columnName;
    }
}