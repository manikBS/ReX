using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections;
using System.Text.RegularExpressions;

namespace OOXMLReportBuilder.Core.SheetML;

public class WorksheetPartResolver
{
    public void FindAndReplace(ExternalDataContext externalDataContext, SpreadsheetDocument spreadsheetDocument)
    {
        SharedStringTablePart s = spreadsheetDocument.WorkbookPart!.SharedStringTablePart!;
        foreach (var worksheetPart in spreadsheetDocument.WorkbookPart.WorksheetParts)
        {
            var tableRefDict = GetTableRefDictonary(worksheetPart);
            var ssItems = s.SharedStringTable.Elements<SharedStringItem>();
            foreach (var sheetEle in worksheetPart.Worksheet.Elements())
            {
                switch (sheetEle)
                {
                    case SheetData sheetData:
                        SheetDataResolver(sheetData, ssItems, tableRefDict, externalDataContext, spreadsheetDocument);
                        break;
                }
            }
        }
    }

    private void SheetDataResolver(SheetData sheetData, IEnumerable<SharedStringItem> ssItems,
        Dictionary<string, RectCellRange> tableRefDict, ExternalDataContext externalDataContext,
        SpreadsheetDocument spreadsheetDocument)
    {
        Dictionary<int, Row> RowDict = sheetData.Elements<Row>().Select(r=>(Row)r.Clone()).Select(r=>
            {
                r.RemoveAllChildren();
                return r;
            })
            .ToDictionary(r => (int)r.RowIndex!.Value, r => r);
        
        
        var cells = sheetData.Elements<Row>().SelectMany(row => row.Elements<Cell>()).OrderBy<Cell, Cell>(c=>c, new RowOrderCellComparer());

        var shiftTable = ShiftTable.GenerateShiftTable(cells, ssItems, tableRefDict, externalDataContext);
        
        List<Cell> modifiedCells = new List<Cell>();
        foreach (var c in cells)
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
                        var currCellRef = new RectCell(c.CellReference.Value);
                        var down = ShiftTable.GetDownShift(currCellRef, shiftTable);
                        modifiedCells.Add(CreateCell(c, (string)reff.Value, reff.ToDataType, reff.DataType, currCellRef.ShiftAndGet(down,0)));
                    }
                    else if (reff != null && reff.PlaceHolderType.Equals("Column", StringComparison.CurrentCultureIgnoreCase))
                    {
                        List<string> vals = (List<string>)reff.Value;
                        var currCellRef = new RectCell(c.CellReference.Value);
                        var down = ShiftTable.GetDownShift(currCellRef, shiftTable);
                        modifiedCells.AddRange(vals.Select((val, k) =>
                            CreateCell(c, val, reff.ToDataType, reff.DataType, currCellRef.ShiftAndGet(down + k, 0))));
                    }
                }
                else
                {
                    var currCellRef = new RectCell(c.CellReference.Value);
                    var down = ShiftTable.GetDownShift(currCellRef, shiftTable);
                    var d = ChangeCellReference(c, currCellRef.ShiftAndGet(down, 0));
                    if (d.CellFormula != null)
                    {
                        d = ChangeCellFormula(d, shiftTable);
                    }
                    modifiedCells.Add(d);
                }
            }
            else
            {
                var currCellRef = new RectCell(c.CellReference.Value);
                var down = ShiftTable.GetDownShift(currCellRef, shiftTable);
                var d = ChangeCellReference(c, currCellRef.ShiftAndGet(down, 0));
                if (d.CellFormula != null)
                {
                    d = ChangeCellFormula(d, shiftTable);
                }
                modifiedCells.Add(d);
            }
        }
        
        modifiedCells.ForEach(cell =>
        {
            var currCellRef = new RectCell(cell.CellReference.Value);
            if(RowDict.ContainsKey(currCellRef.Val.Item2)){
                Row t = (Row)RowDict[currCellRef.Val.Item2];
                t.AppendChild<Cell>(cell);
                RowDict[currCellRef.Val.Item2]=t;
            }
            else
            {
                Row t = new Row();
                t.RowIndex = new UInt32Value((uint)currCellRef.Val.Item2);
                t.AppendChild<Cell>(cell);
                RowDict[currCellRef.Val.Item2] = t;
            }
        });
        var oRowsDict = RowDict.OrderBy(x => x.Key);
        sheetData.RemoveAllChildren<Row>();

        foreach (var entry in oRowsDict)
        {
            System.Diagnostics.Debug.WriteLine("{0} = {1}", entry.Key, entry.Value);
            sheetData.AppendChild<Row>(entry.Value);
        }
        
        
        TableResolver tableResolver = new TableResolver();
        tableResolver.FindAndReplace(shiftTable, spreadsheetDocument);
        
        ChartResolver chartResolver = new ChartResolver();
        chartResolver.FindAndReplace(shiftTable, externalDataContext, spreadsheetDocument);
        
        
    }

    private Cell ChangeCellFormula(Cell cell, SortedDictionary<string, Tuple<int, int>> shiftTable)
    {
        cell.CellFormula = new CellFormula(Regex.Replace(cell.CellFormula.InnerText, 
            @"([a-zA-Z]+\d+)",
            match => new RectCell(match.Value)
                .ShiftAndGet(ShiftTable.GetDownShift(new RectCell(match.ToString()), shiftTable), 0).ToStr()));
        
        cell.CellFormula.CalculateCell = true;
        cell.CellValue = null;
        return cell;
    }

    private Cell ChangeCellReference(Cell d, RectCell rectCellRef)
    {
        var c = (Cell) d.CloneNode(true);
        c.CellReference.Value = rectCellRef.ToStr();
        return c;
    }
    
    private Cell CreateCell(Cell d, string value, string? toDataType, string dataType, RectCell rectCellRef)
    {
        var c = ChangeCellReference(d, rectCellRef);

        if (c.CellFormula != null)
        {
            var a = 123456;
        }
        else
        {
            toDataType = toDataType == "" ? dataType : toDataType;
            switch (toDataType)
            {
                case "number":
                    c.DataType = CellValues.Number;
                    c.CellValue = new CellValue(value);
                    break;
                case "string":
                    c.DataType = CellValues.InlineString;
                    c.CellValue = null;
                    c.InlineString = new InlineString(new Text(value));
                    break;
                default:
                    c.DataType = CellValues.InlineString;
                    c.CellValue = null;
                    c.InlineString = new InlineString(new Text(value));
                    break;
            }
        }
        return c;
    }
    
    private Dictionary<string, RectCellRange> GetTableRefDictonary(WorksheetPart worksheetPart)
    {
        Dictionary<string, RectCellRange> tableRefDict = new Dictionary<string, RectCellRange>();
        foreach (var tableDefinition in worksheetPart.GetPartsOfType<TableDefinitionPart>())
        {
            string[] refString = tableDefinition.Table.GetAttributes()
                .Where(attr => attr.LocalName.Equals("ref"))
                .Select(attr=>attr.Value!.Split(":"))
                .First();
            tableRefDict.Add(tableDefinition.Uri.ToString(), new RectCellRange(refString[0], refString[1]));
        }

        return tableRefDict;
    }
}