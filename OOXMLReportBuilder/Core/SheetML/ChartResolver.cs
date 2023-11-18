using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using Chart = DocumentFormat.OpenXml.Drawing.Charts.Chart;
using Formula = DocumentFormat.OpenXml.Drawing.Charts.Formula;
using Run = DocumentFormat.OpenXml.Drawing.Run;
using Text = DocumentFormat.OpenXml.Drawing.Text;
using Title = DocumentFormat.OpenXml.Drawing.Charts.Title;

namespace OOXMLReportBuilder.Core.SheetML;

public class ChartResolver
{
    public void FindAndReplace(SortedDictionary<string, Tuple<int, int>> shiftTable, ExternalDataContext externalDataContext, SpreadsheetDocument spreadsheetDocument)
    {
        WorksheetPart worksheetPart = spreadsheetDocument.WorkbookPart!.WorksheetParts.First();
        var charts = worksheetPart.DrawingsPart?.ChartParts;
        foreach (var chartPart in charts!)
        {
            ReplaceChartTitles(chartPart, externalDataContext);

            foreach (var element in chartPart.ChartSpace.Descendants<PlotArea>().FirstOrDefault()!.ChildElements)
            {
                switch (element)
                {
                    case AreaChart areaChart:
                    case Area3DChart area3DChart:
                        foreach (var ser in element.Elements<AreaChartSeries>())
                        {
                            ReplaceChartDetails(ser.Descendants<StringReference>(),
                                ser.Descendants<NumberReference>(), externalDataContext, shiftTable, spreadsheetDocument);
                        }
                        break;
                    case BarChart barChart:
                    case Bar3DChart bar3DChart:
                        foreach (var ser in element.Elements<BarChartSeries>())
                        {
                            ReplaceChartDetails(ser.Descendants<StringReference>(),
                                ser.Descendants<NumberReference>(), externalDataContext, shiftTable, spreadsheetDocument);
                        }
                        break;
                    case LineChart lineChart:
                    case Line3DChart line3DChart:
                    case StockChart stockChart:
                        foreach (var ser in element.Elements<LineChartSeries>())
                        {
                            ReplaceChartDetails(ser.Descendants<StringReference>(),
                                ser.Descendants<NumberReference>(), externalDataContext, shiftTable, spreadsheetDocument);
                        }
                        break;
                    case DoughnutChart doughnutChart:
                    case PieChart pieChart:
                    case Pie3DChart pie3DChart:
                    case OfPieChart ofPieChart:
                        foreach (var ser in element.Elements<PieChartSeries>())
                        {
                            ReplaceChartDetails(ser.Descendants<StringReference>(),
                                ser.Descendants<NumberReference>(), externalDataContext, shiftTable, spreadsheetDocument);
                        }
                        break;
                }
            }
        }
    }

    private void ReplaceChartDetails(IEnumerable<StringReference> stringRefs, IEnumerable<NumberReference> numberRefs, 
        ExternalDataContext externalDataContext, SortedDictionary<string, Tuple<int, int>> shiftTable, SpreadsheetDocument spreadsheetDocument)
    {
        foreach (var stringReference in stringRefs)
        {
            var f = stringReference.Formula.Text;
            var cellRef = f.Split("!")[1].Replace("$", "");
            bool flag = f.Contains(":");
            if (flag)
            {
                var kk = new RectCellRange(cellRef);
                kk.Tl = kk.Tl.ShiftAndGet(ShiftTable.GetDownShift(kk.Tl, shiftTable), 0);
                kk.Br = kk.Br.ShiftAndGet(ShiftTable.GetDownShift(kk.Br.ShiftAndGet(1,0), shiftTable), 0).ShiftAndGet(-1,0);
                stringReference.Formula = new Formula(f.Split("!")[0] + "!" + kk.ToFStr());
                stringReference.RemoveAllChildren<StringCache>();
            }
            else
            {
                var repVal = new RectCell(cellRef).ShiftAndGet(
                    ShiftTable.GetDownShift(new RectCell(cellRef), shiftTable), 0);
                stringReference.Formula = new Formula(f.Split("!")[0] + "!" + repVal.ToFStr());
            }
        }
        
        foreach (var numberReference in numberRefs)
        {
            var f = numberReference.Formula.Text;
            var cellRef = f.Split("!")[1].Replace("$", "");
            bool flag = f.Contains(":");
            if (flag)
            {
                var kk = new RectCellRange(cellRef);
                kk.Tl = kk.Tl.ShiftAndGet(ShiftTable.GetDownShift(kk.Tl, shiftTable), 0);
                kk.Br = kk.Br.ShiftAndGet(ShiftTable.GetDownShift(kk.Br.ShiftAndGet(1,0), shiftTable), 0).ShiftAndGet(-1,0);
                numberReference.Formula = new Formula(f.Split("!")[0] + "!" + kk.ToFStr());
                numberReference.RemoveAllChildren<NumberingCache>();
            }
            else
            {
                var repVal = new RectCell(cellRef).ShiftAndGet(
                    ShiftTable.GetDownShift(new RectCell(cellRef), shiftTable), 0).ToFStr();
                numberReference.Formula = new Formula(f.Split("!")[0] + "!" + repVal);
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