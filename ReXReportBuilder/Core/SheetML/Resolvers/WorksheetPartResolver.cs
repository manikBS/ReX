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
                        var rexWorkSheet = new RexWorkSheet(ssItems, sheetData);
                        sheetData = SheetDataResolver(sheetName, rexWorkSheet, worksheetPart.GetPartsOfType<PivotTablePart>()
                            , externalDataContext, processingContext);
                        break;
                }
            }
        }
    }

    private SheetData SheetDataResolver(string sheetName, RexWorkSheet rexWorkSheet,
        IEnumerable<PivotTablePart> pivotTableParts,
        ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var rowDict = rexWorkSheet.GetRowDictionary(false);
        var cells = rexWorkSheet.GetCellsWithFilter((c)=>ShouldIncludeForResolution(pivotTableParts, c));
        
        var modifiedCells = new List<Cell>();
        foreach (var c in cells)
        {
            var currCellRef = new RectCell(c.CellReference.Value);
            var (down, left) = processingContext.GetShift(sheetName, currCellRef);
            
            var valToReplace = rexWorkSheet.GetCellValue(c);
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
                    var values = (List<string>)reference.Value;
                    modifiedCells.AddRange(values.Select((val, k) =>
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
        
        modifiedCells.ForEach(cell =>
        {
            var currCellRef = new RectCell(cell.CellReference.Value);
            var (col, row) = currCellRef.Val;
            if(rowDict.ContainsKey(row)){
                var t = rowDict[row];
                t.AppendChild(cell);
                rowDict[row]=t;
            }
            else
            {
                var t = new Row { RowIndex = new UInt32Value((uint)row) };
                t.AppendChild(cell);
                rowDict[row] = t;
            }
        });
        var oRowsDict = rowDict.OrderBy(x => x.Key);
        var sheetData = rexWorkSheet.GetSheetData<Row>(true);

        foreach (var entry in oRowsDict)
        {
            sheetData.AppendChild(entry.Value);
        }

        return sheetData;
    }

    private bool ShouldIncludeForResolution(IEnumerable<PivotTablePart> pivotTableParts, Cell cell)
    {
        return PivotTableResolver.IsCellPartOfPivotTable(pivotTableParts, cell);
    }

    private Cell ChangeCellFormula(string sheetName, Cell cell, ProcessingContext processingContext)
    {
        cell.CellFormula!.Text = Regex.Replace(cell.CellFormula.InnerText, @"([a-zA-Z]+\d+)", match =>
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

        if (c.CellFormula != null) return c;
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
        return c;
    }
}