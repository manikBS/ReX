using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.IdentityModel.Tokens;

namespace ReXReportBuilder.Core.PresentationML;

public class RexRun : Run
{
    private Run RefRun { get; set; }
    private List<string> Values { get; set; }

    public RexRun(Run run, List<string> values)
    {
        RefRun = run;
        Values = values;
    }
    
    public RexRun(Run run)
    {
        RefRun = run;
        Values = new List<string>();
    }

    public Run GenerateOoxmlFlatRun()
    {
        var run = (Run)RefRun.CloneNode(true);
        run.Text = new Text(string.Join(", ", Values));
        return run;
    }
    
    public Run GenerateOoxmlRun(int i)
    {
        var run = (Run)RefRun.CloneNode(true);
        if(i<Values.Count)
            run.Text = new Text(Values[i]);
        else
        {
            run.Text = Values.Count == 1 ? new Text(Values[0]) : new Text("NA");
        }
        return run;
    }
    
    public IEnumerable<RexRun> ResolveRun(ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var valToReplace = RefRun.Text?.Text??"";
        return PlaceholderParser.SplitStringByPattern(valToReplace).Select(split =>
        {
            var matches = PlaceholderParser.GetPatternMatches(split);
            var runValues = new List<string>();
            if (matches.Count>0)
            {
                foreach (Match patternMatch in matches)
                {  
                    var jsonPath = patternMatch.Value;
                    var reference = externalDataContext.GetReferenceData(jsonPath);
                    if (reference.PlaceHolderType.Equals(Constants.ReXDeleteCell, StringComparison.CurrentCultureIgnoreCase))
                    {
                        continue;
                    }
                    if (reference.PlaceHolderType.Equals(Constants.ReXSingleValue, StringComparison.CurrentCultureIgnoreCase))
                    {
                        runValues.Add((string)reference.Value);
                    }
                    else if (reference.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
                    {
                        runValues.AddRange((List<string>)reference.Value);
                    }
                }
            }
            else
            {
                runValues.Add(split);
            }
            return new RexRun(RefRun, runValues);
        });
    }

    public static int GetMaxRows(IEnumerable<RexRun> rexRuns)
    {
        return rexRuns.IsNullOrEmpty() ? 0 : rexRuns.Max(run => run.Values.Count);
    }
}