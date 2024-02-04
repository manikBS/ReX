using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML.Resolvers;

public class WorksheetPartResolver: IMsObjectResolver<SpreadsheetDocument>
{
    public void Resolve(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var ssItems = SheetUtils.GetSharedStringItems(spreadsheetDocument);
        foreach (var (sheetName, worksheetPart) in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            foreach (var sheetEle in worksheetPart.Worksheet.Elements())
            {
                switch (sheetEle)
                {
                    case SheetData sheetData:
                        SheetDataResolver(sheetName, sheetData, worksheetPart.GetPartsOfType<PivotTablePart>(), ssItems, externalDataContext, processingContext);
                        break;
                }
            }
        }
    }

    private void SheetDataResolver(string sheetName, SheetData sheetData, IEnumerable<PivotTablePart> pivotTableParts,
        IEnumerable<SharedStringItem> ssItems,
        ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var rowDict = sheetData.Elements<Row>().Select(r=>(Row)r.Clone()).Select(r=>
            {
                r.RemoveAllChildren();
                return r;
            })
            .ToDictionary(r => (int)r.RowIndex!.Value, r => r);
        
        var cells = sheetData.Elements<Row>().SelectMany(row => row.Elements<Cell>())
            .Where(c=> ShouldIncludeForResolution(pivotTableParts, c))
            .OrderBy<Cell, Cell>(c=>c, new RexOrderComparators.CellComparer());
        
        var modifiedCells = new List<Cell>();
        foreach (var c in cells)
        {
            var currCellRef = new RectCell(c.CellReference.Value);
            var (down, left) = processingContext.GetShift(sheetName, currCellRef);
            if (c.DataType != null && c.DataType == CellValues.SharedString)
            {
                var i = ssItems.Skip(Convert.ToInt32(c.CellValue.Text)).First();
                var valToReplace = i.Text.Text;
                if (PlaceholderParser.CheckValidParser(valToReplace))
                {
                    var reference = externalDataContext.GetReferenceData(valToReplace);
                    if (reference.PlaceHolderType.Equals(Constants.ReXDeleteCell, StringComparison.CurrentCultureIgnoreCase))
                    {
                        continue;
                        //donot bother to add empty string in that cell as it can cause conflicts with other values
                        //modifiedCells.Add(CreateCell(c, (string)reference.Value, reference.ToDataType, 
                        //    reference.DataType, currCellRef.ShiftAndGet(down,left)));
                    }
                    if (reference.PlaceHolderType.Equals(Constants.ReXSingleValue, StringComparison.CurrentCultureIgnoreCase))
                    {
                        modifiedCells.Add(CreateCell(c, (string)reference.Value, reference.ToDataType, 
                            reference.DataType, currCellRef.ShiftAndGet(down,left)));
                    }
                    else if (reference.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
                    {
                        List<string> vals = (List<string>)reference.Value;
                        modifiedCells.AddRange(vals.Select((val, k) =>
                            CreateCell(c, val, reference.ToDataType, reference.DataType, currCellRef.ShiftAndGet(down + k, left))));
                    }
                }
                else
                {
                    var d = ChangeCellReference(c, currCellRef.ShiftAndGet(down, left));
                    if (d.CellFormula != null)
                    {
                        d = ChangeCellFormula(sheetName, d, processingContext);
                    }
                    modifiedCells.Add(d);
                }
            }
            else
            {
                var d = ChangeCellReference(c, currCellRef.ShiftAndGet(down, left));
                if (d.CellFormula != null)
                {
                    d = ChangeCellFormula(sheetName, d, processingContext);
                }
                modifiedCells.Add(d);
            }
        }
        
        modifiedCells.ForEach(cell =>
        {
            var currCellRef = new RectCell(cell.CellReference.Value);
            if(rowDict.ContainsKey(currCellRef.Val.Item2)){
                Row t = (Row)rowDict[currCellRef.Val.Item2];
                t.AppendChild<Cell>(cell);
                rowDict[currCellRef.Val.Item2]=t;
            }
            else
            {
                var t = new Row
                {
                    RowIndex = new UInt32Value((uint)currCellRef.Val.Item2)
                };
                t.AppendChild(cell);
                rowDict[currCellRef.Val.Item2] = t;
            }
        });
        var oRowsDict = rowDict.OrderBy(x => x.Key);
        sheetData.RemoveAllChildren<Row>();

        foreach (var entry in oRowsDict)
        {
            System.Diagnostics.Debug.WriteLine("{0} = {1}", entry.Key, entry.Value);
            sheetData.AppendChild(entry.Value);
        }

    }

    private bool ShouldIncludeForResolution(IEnumerable<PivotTablePart> pivotTableParts, Cell cell)
    {
        return PivotTableResolver.IsCellPartOfPivotTable(pivotTableParts, cell);
    }

    private Cell ChangeCellFormula(string sheetName, Cell cell, ProcessingContext processingContext)
    {
        cell.CellFormula!.Text = Regex.Replace(cell.CellFormula.InnerText, 
            @"([a-zA-Z]+\d+)",
            match =>
            {
                var (down, left) = processingContext.GetShift(sheetName, new RectCell(match.ToString()));
                return new RectCell(match.Value)
                    .ShiftAndGet( down, left).ToStr();
            });
        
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
}