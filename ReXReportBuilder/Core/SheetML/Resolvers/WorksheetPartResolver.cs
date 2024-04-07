using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ReXReportBuilder.Core.parser;
using ReXReportBuilder.Core.Utils;

namespace ReXReportBuilder.Core.SheetML.Resolvers;

public class WorksheetPartResolver: IMsObjectResolver<SpreadsheetDocument>
{
    public void Resolve(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext)
    {
        var rexWorkSheet = new RexWorkSheets(spreadsheetDocument);
        foreach (var (sheetName, worksheetPart) in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            foreach (var sheetEle in worksheetPart.Worksheet.Elements())
            {
                switch (sheetEle)
                {
                    case SheetData sheetData:
                        worksheetPart.Worksheet.RemoveChild(sheetData);
                        worksheetPart.Worksheet.AddChild(
                            SheetDataResolver(
                                sheetName, 
                                rexWorkSheet, 
                                worksheetPart.GetPartsOfType<PivotTablePart>(), 
                                externalDataContext, 
                                (ProcessingContext)processingContext
                            )
                        );
                        break;
                }
            }
        }
    }

    private SheetData SheetDataResolver(string sheetName, RexWorkSheets rexWorkSheets,
        IEnumerable<PivotTablePart> pivotTableParts,
        ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var rowDict = rexWorkSheets.GetRowDictionary(sheetName, true);
        var cells = rexWorkSheets
            .GetAllCellsWithFilter(sheetName, (c)=>ShouldIncludeForResolution(pivotTableParts, c));
        
        var modifiedCells = new List<Cell>();
        foreach (var c in cells)
        {
            if (c.CellValue == null && c.InlineString == null) continue;
            var currCellRef = new RexCell(c.CellReference!.Value!);
            var (down, left) = processingContext.GetShift(sheetName, currCellRef);
            
            var valToReplace = rexWorkSheets.GetCellValue(c);
            if (PlaceholderParser.CheckValidParser(valToReplace))
            {
                var reference = externalDataContext.GetReferenceData(valToReplace);
                if (reference.PlaceHolderType.Equals(Constants.ReXDeleteCell, StringComparison.CurrentCultureIgnoreCase))
                {
                    continue;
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
            var currCellRef = new RexCell(cell.CellReference.Value);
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
        var sheetData = rexWorkSheets.GetSheetData<Row>(sheetName, true);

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
                var (down, left) = processingContext.GetShift(sheetName, new RexCell(match.ToString()));
                return new RexCell(match.Value)
                    .ShiftAndGet( down, left).ToStr();
            });
        
        cell.CellFormula.CalculateCell = true;
        cell.CellValue = null;
        return cell;
    }

    private Cell ChangeCellReference(Cell d, RexCell rexCellRef)
    {
        var c = (Cell) d.CloneNode(true);
        c.CellReference.Value = rexCellRef.ToStr();
        return c;
    }
    
    private Cell CreateCell(Cell d, string value, string? toDataType, string dataType, RexCell rexCellRef)
    {
        var c = ChangeCellReference(d, rexCellRef);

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