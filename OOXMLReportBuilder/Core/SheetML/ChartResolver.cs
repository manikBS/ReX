using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using Formula = DocumentFormat.OpenXml.Drawing.Charts.Formula;
using Run = DocumentFormat.OpenXml.Drawing.Run;
using Text = DocumentFormat.OpenXml.Drawing.Text;
using Title = DocumentFormat.OpenXml.Drawing.Charts.Title;

namespace OOXMLReportBuilder.Core.SheetML;

public class ChartResolver
{
    public void FindAndReplace(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        foreach (var worksheetPart in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            var charts = worksheetPart.Item2.DrawingsPart?.ChartParts;
            foreach (var chartPart in charts!)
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
                                    ser.Descendants<NumberReference>(), processingContext);
                            }
                            break;
                        case BarChart _:
                        case Bar3DChart _:
                            foreach (var ser in element.Elements<BarChartSeries>())
                            {
                                ReplaceChartDetails(ser.Descendants<StringReference>(),
                                    ser.Descendants<NumberReference>(), processingContext);
                            }
                            break;
                        case LineChart _:
                        case Line3DChart _:
                        case StockChart _:
                            foreach (var ser in element.Elements<LineChartSeries>())
                            {
                                ReplaceChartDetails(ser.Descendants<StringReference>(),
                                    ser.Descendants<NumberReference>(), processingContext);
                            }
                            break;
                        case DoughnutChart _:
                        case PieChart _:
                        case Pie3DChart _:
                        case OfPieChart _:
                            foreach (var ser in element.Elements<PieChartSeries>())
                            {
                                ReplaceChartDetails(ser.Descendants<StringReference>(),
                                    ser.Descendants<NumberReference>(), processingContext);
                            }
                            break;
                    }
                }
            }
        }
    }

    private void ReplaceChartDetails(IEnumerable<StringReference> stringRefs, IEnumerable<NumberReference> numberRefs,
        ProcessingContext processingContext)
    {
        foreach (var stringReference in stringRefs)
        {
            var f = stringReference.Formula.Text.Split("!");
            var cellRef = f[1].Replace("$", "");
            bool flag = f[1].Contains(':');
            if (flag)
            {
                var kk = new RectCellRange(cellRef);
                kk.Tl = kk.Tl.ShiftAndGet(processingContext.GetDownShift(f[0], kk.Tl), 0);
                kk.Br = kk.Br.ShiftAndGet(processingContext.GetDownShift(f[0], kk.Br.ShiftAndGet(1,0)), 0).ShiftAndGet(-1,0);
                stringReference.Formula = new Formula(f[0] + "!" + kk.ToFStr());
                stringReference.RemoveAllChildren<StringCache>();
            }
            else
            {
                var repVal = new RectCell(cellRef).ShiftAndGet(
                    processingContext.GetDownShift(f[0], new RectCell(cellRef)), 0);
                stringReference.Formula = new Formula(f[0] + "!" + repVal.ToFStr());
            }
        }
        
        foreach (var numberReference in numberRefs)
        {
            var f = numberReference.Formula.Text.Split("!");
            var cellRef = f[1].Replace("$", "");
            bool flag = f[1].Contains(':');
            if (flag)
            {
                var kk = new RectCellRange(cellRef);
                kk.Tl = kk.Tl.ShiftAndGet(processingContext.GetDownShift(f[0], kk.Tl), 0);
                kk.Br = kk.Br.ShiftAndGet(processingContext.GetDownShift(f[0], kk.Br.ShiftAndGet(1,0)), 0).ShiftAndGet(-1,0);
                numberReference.Formula = new Formula(f[0] + "!" + kk.ToFStr());
                numberReference.RemoveAllChildren<NumberingCache>();
            }
            else
            {
                var repVal = new RectCell(cellRef).ShiftAndGet(
                    processingContext.GetDownShift(f[0], new RectCell(cellRef)), 0).ToFStr();
                numberReference.Formula = new Formula(f[0] + "!" + repVal);
            }
        }
    }

    private List<NumericPoint> GenerateNumericPoints(IEnumerable<Cell> cells)
    {
        return cells.Select((c, i) =>
        {
            var pt = new NumericPoint();
            pt.Index = (uint)i;
            pt.NumericValue = new NumericValue(c.CellValue.Text);
            return pt;
        }).ToList();
    }

    private List<StringPoint> GenerateStringPoints(IEnumerable<Cell> cells)
    {
        return cells.Select((c, i) =>
        {
            var pt = new StringPoint();
            pt.Index = (uint)i;
            pt.NumericValue = new NumericValue(c.CellValue.Text);
            return pt;
        }).ToList();
    }

    private void ReplaceChartTitles(ChartPart chartPart, ExternalDataContext externalDataContext)
    {
        foreach (var run in chartPart.ChartSpace.Descendants<Title>().SelectMany(a=>a.Descendants<Run>()))
        {
            if (PlaceholderParser.CheckValidParser(run.Text.Text))
            {
                ExternalDataContext.ReferenceData reff = externalDataContext.GetReferenceData(run.Text.Text);
                if (reff != null &&
                    reff.PlaceHolderType.Equals("Single Value", StringComparison.CurrentCultureIgnoreCase))
                {
                    run.Text = new Text(reff.Value.ToString());
                }
            }
        }
    }
}