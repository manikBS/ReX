using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ReXReportBuilder.Core.parser;
using ReXReportBuilder.Core.Utils;
using Formula = DocumentFormat.OpenXml.Drawing.Charts.Formula;
using Run = DocumentFormat.OpenXml.Drawing.Run;
using Text = DocumentFormat.OpenXml.Drawing.Text;
using Title = DocumentFormat.OpenXml.Drawing.Charts.Title;

namespace ReXReportBuilder.Core.SheetML.Resolvers;

public class ChartResolver: IMsObjectResolver<SpreadsheetDocument>
{
    public void Resolve(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext, 
        IOfficeProcessingContext processingContext)
    {
        var rexWorkSheet = new RexWorkSheets(spreadsheetDocument);
        foreach (var (sheetName, worksheetPart) in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            var charts = worksheetPart.DrawingsPart?.ChartParts ?? new List<ChartPart>();
            foreach (var chartPart in charts!)
            {
                ResolveChartPart(chartPart, rexWorkSheet, externalDataContext, (ProcessingContext)processingContext);
            }
        }
    }

    public void ResolveChartPart(ChartPart chartPart, RexWorkSheets rexWorkSheets,
        ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        ReplaceChartTitles(chartPart, externalDataContext);

        foreach (var element in chartPart.ChartSpace.Descendants<PlotArea>().FirstOrDefault()!.ChildElements)
        {
            switch (element)
            {
                case AreaChart _:
                case Area3DChart _:
                    foreach (var ser in element.Elements<AreaChartSeries>())
                    {
                        ReplaceChartDetails(ser.Descendants<StringReference>(),
                            ser.Descendants<NumberReference>(), rexWorkSheets, processingContext);
                    }
                    break;
                case BarChart _:
                case Bar3DChart _:
                    foreach (var ser in element.Elements<BarChartSeries>())
                    {
                        ReplaceChartDetails(ser.Descendants<StringReference>(),
                            ser.Descendants<NumberReference>(), rexWorkSheets, processingContext);
                    }
                    break;
                case LineChart _:
                case Line3DChart _:
                case StockChart _:
                    foreach (var ser in element.Elements<LineChartSeries>())
                    {
                        ReplaceChartDetails(ser.Descendants<StringReference>(),
                            ser.Descendants<NumberReference>(), rexWorkSheets, processingContext);
                    }
                    break;
                case DoughnutChart _:
                case PieChart _:
                case Pie3DChart _:
                case OfPieChart _:
                    foreach (var ser in element.Elements<PieChartSeries>())
                    {
                        ReplaceChartDetails(ser.Descendants<StringReference>(),
                            ser.Descendants<NumberReference>(), rexWorkSheets, processingContext);
                    }
                    break;
            }
        }
    }

    private void ReplaceChartDetails(IEnumerable<StringReference> stringRefs, IEnumerable<NumberReference> numberRefs,
        RexWorkSheets rexWorkSheets, ProcessingContext processingContext)
    {
        foreach (var stringReference in stringRefs)
        {
            var f = stringReference.Formula?.Text.Split("!");
            var cellRef = f[1].Replace("$", "");
            var flag = f[1].Contains(':');
            if (flag)
            {
                var kk = new RexCellRange(cellRef);
                kk = new RexCellRange(f[0].Replace("'", ""), 
                    processingContext.ModifyRange(f[0].Replace("'", ""), kk)!);
                stringReference.Formula = new Formula(f[0] + "!" + kk.ToFStr());
                
                var cellValues = rexWorkSheets.GetCellValues(kk).ToList();
                if (stringReference.StringCache == null) continue;
                if (stringReference.StringCache.PointCount != null)
                    stringReference.StringCache.PointCount.Val = new UInt32Value((uint)cellValues.Count);
                    
                stringReference.RemoveAllChildren<StringPoint>();
                foreach (var (idx, cellValue) in cellValues.Select((val, i)=> (i, val)))
                {
                    var sp = new StringPoint
                    {
                        Index = new UInt32Value((uint)idx),
                        NumericValue = new NumericValue(cellValue)
                    };
                    stringReference.StringCache.AppendChild(sp);
                }
            }
            else
            {
                var repVal = new RexCell(cellRef).ShiftAndGet(
                    processingContext.GetDownShift(f[0], new RexCell(cellRef)), 0);
                stringReference.Formula = new Formula(f[0] + "!" + repVal.ToFStr());
            }
        }
        
        foreach (var numberReference in numberRefs)
        {
            var f = numberReference.Formula!.Text.Split("!");
            var cellRef = f[1].Replace("$", "");
            var flag = f[1].Contains(':');
            if (flag)
            {
                var kk = new RexCellRange(cellRef);
                kk = new RexCellRange(f[0].Replace("'", ""), 
                    processingContext.ModifyRange(f[0].Replace("'", ""), kk)!);
                numberReference.Formula = new Formula(f[0] + "!" + kk.ToFStr());

                var cellValues = rexWorkSheets.GetCellValues(kk).ToList();
                if (numberReference.NumberingCache == null) continue;
                if (numberReference.NumberingCache.PointCount != null)
                    numberReference.NumberingCache.PointCount.Val = new UInt32Value((uint)cellValues.Count);
                    
                numberReference.RemoveAllChildren<NumericPoint>();
                foreach (var (idx, cellValue) in cellValues.Select((val, i)=> (i, val)))
                {
                    var sp = new NumericPoint
                    {
                        Index = new UInt32Value((uint)idx),
                        NumericValue = new NumericValue(cellValue)
                    };
                    numberReference.NumberingCache.AppendChild(sp);
                }
            }
            else
            {
                var repVal = new RexCell(cellRef).ShiftAndGet(
                    processingContext.GetDownShift(f[0], new RexCell(cellRef)), 0).ToFStr();
                numberReference.Formula = new Formula(f[0] + "!" + repVal);
            }
        }
    }
    
    private void ReplaceChartTitles(ChartPart chartPart, ExternalDataContext externalDataContext)
    {
        foreach (var run in chartPart.ChartSpace.Descendants<Title>().SelectMany(a=>a.Descendants<Run>()))
        {
            if (!PlaceholderParser.CheckValidParser(run.Text.Text)) continue;
            
            var reference = externalDataContext.GetReferenceData(run.Text.Text);
            if (reference.PlaceHolderType.Equals(Constants.ReXSingleValue, StringComparison.CurrentCultureIgnoreCase))
            {
                run.Text = new Text(reference.Value.ToStringList().First() ?? string.Empty);
            }
        }
    }
    
    private List<NumericPoint> GenerateNumericPoints(IEnumerable<Cell> cells)
    {
        return cells.Select((c, i) =>
        {
            var pt = new NumericPoint
            {
                Index = (uint)i,
                NumericValue = new NumericValue(c.CellValue.Text)
            };
            return pt;
        }).ToList();
    }

    private List<StringPoint> GenerateStringPoints(IEnumerable<Cell> cells)
    {
        return cells.Select((c, i) =>
        {
            var pt = new StringPoint
            {
                Index = (uint)i,
                NumericValue = new NumericValue(c.CellValue.Text)
            };
            return pt;
        }).ToList();
    }
}