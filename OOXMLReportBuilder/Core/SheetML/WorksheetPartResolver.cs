using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections;
using System.Text.RegularExpressions;

namespace OOXMLReportBuilder.Core.SheetML;

public class WorksheetPartResolver
{
    public void FindAndReplace(ref WorksheetPart worksheetPart, ExternalDataContext externalDataContext, SpreadsheetDocument spreadsheetDocument)
    {
        SharedStringTablePart s = spreadsheetDocument.WorkbookPart.SharedStringTablePart;
        IEnumerable<SharedStringItem> ssItems = s.SharedStringTable.Elements<SharedStringItem>();
        foreach (var sheetEle in worksheetPart.Worksheet.Elements())
        {
            switch (sheetEle)
            {
                case SheetData sheetData:
                    SheetDataResolver(sheetData, ssItems, externalDataContext);
                    break;
                default:
                    break;
            }
        }
        
    }

    private void SheetDataResolver(SheetData sheetData, IEnumerable<SharedStringItem> ssItems, ExternalDataContext externalDataContext)
    {
        Regex regex = new Regex(@"^([a-zA-Z]+)(\d+)");
        var colGroups = sheetData.Elements<Row>().SelectMany(row => row.Elements<Cell>()).GroupBy(cell => regex.Match(cell.CellReference.Value).Groups[1].Value);

        List<Cell> modifiedCells = new List<Cell>();
        foreach (var group in colGroups) {
            foreach (var c in group)
            {
                if (c.DataType != null && c.DataType == CellValues.SharedString)
                {
                    SharedStringItem i = ssItems.Skip(Convert.ToInt32(c.CellValue.Text)).First();
                    string valToreplace = i.Text.Text;
                    if (PlaceholderParser.CheckValidParser(valToreplace))
                    {
                        ExternalDataContext.ReferenceData reff = externalDataContext.GetReferenceData(valToreplace);
                        if (reff != null && reff.PlaceHolderType.Equals("Single Value", StringComparison.CurrentCultureIgnoreCase))
                        {
                            modifiedCells.Add(CreateCell(c, (string)reff.Value, reff.ToDataType));
                        }
                        else if (reff != null && reff.PlaceHolderType.Equals("Column Value", StringComparison.CurrentCultureIgnoreCase))
                        {
                            List<string> vals = (List<string>)reff.Value;
                            int rNum = int.Parse(regex.Match(c.CellReference.Value).Groups[2].Value);
                            int count = vals.Count;
                            foreach (var c1 in group)
                            {
                                var match = regex.Match(c1.CellReference.Value);
                                if (int.Parse(match.Groups[2].Value) > rNum)
                                {
                                    c1.CellReference.Value = match.Groups[1].Value + (int.Parse(match.Groups[2].Value) + count - 1).ToString();
                                }
                            }
                            int index = 0;
                            modifiedCells.AddRange(vals.AsEnumerable().Select(val => CreateCell((Cell)c.Clone(), val, reff.ToDataType, index++)).ToList());
                        }
                    }
                    else
                    {
                        modifiedCells.Add(c);
                    }
                }
                else
                {
                    modifiedCells.Add(c);
                }
            }
        }
        var rowsDict = sheetData.Elements<Row>().Select<Row, Row>(r => {
            r.RemoveAllChildren<Cell>();
            return r;
        }).ToDictionary(r => r.RowIndex.Value, r => r);

        
        modifiedCells.ForEach(cell =>
        {
            var match = regex.Match(cell.CellReference.Value);
            if(rowsDict.ContainsKey(uint.Parse(match.Groups[2].Value))){
                Row t = rowsDict[uint.Parse(match.Groups[2].Value)];
                t.AppendChild<Cell>(cell);
                rowsDict[uint.Parse(match.Groups[2].Value)]=t;
            }
            else
            {
                Row t = new Row();
                t.RowIndex = new UInt32Value(uint.Parse(match.Groups[2].Value));
                t.AppendChild<Cell>(cell);
                rowsDict[uint.Parse(match.Groups[2].Value)] = t;
            }
        });
        var oRowsDict = rowsDict.OrderBy(x => x.Key);
        sheetData.RemoveAllChildren<Row>();

        foreach (var entry in oRowsDict)
        {
            System.Diagnostics.Debug.WriteLine("{0} = {1}", entry.Key, entry.Value);
            sheetData.AppendChild<Row>(entry.Value);
        }
        
    }

    private Cell CreateCell(Cell c, string value, string toDataType, int index=0)
    {
        var match = Regex.Match(c.CellReference.Value, @"^([a-zA-Z]+)(\d+)");
        c.CellReference.Value = match.Groups[1].Value + (int.Parse(match.Groups[2].Value) + index).ToString();
        if (toDataType == null) toDataType = "string";
        if (toDataType == "int")
        {
            c.DataType = CellValues.Number;
            c.CellValue = new CellValue(value.ToString());
        }
        else if (toDataType == "string")
        {
            c.DataType = CellValues.InlineString;
            c.CellValue = null;
            c.InlineString = new InlineString(new Text(value.ToString()));
        }
        else {
            c.DataType = CellValues.String;
            c.CellValue = new CellValue(value.ToString());
        }
        return c;
    }
}