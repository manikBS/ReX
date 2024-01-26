using System.Text.RegularExpressions;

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