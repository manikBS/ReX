using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Wordprocessing;
using ReXReportBuilder.Core.parser;

namespace ReXReportBuilder.Core.WordML;

public class TextRexRun : RexRun
{
    private List<List<string>> Values { get; }

    public TextRexRun(Run run, ExternalDataContext externalDataContext, ProcessingContext processingContext)
        : base(run, externalDataContext, processingContext)
    {
        Values = GetValues();
    }

    private List<List<string>> GetValues()
    {
        if (!RefRun.Elements<Text>().Any())
        {
            return new List<List<string>>();
        }
        
        var text = RefRun.Elements<Text>().First();
        var valToReplace = text.Text;
        return PlaceholderParser.SplitStringByPattern(valToReplace).Select(split =>
        {
            var matches = PlaceholderParser.GetPatternMatches(split);
            var runValues = new List<string>();
            if (matches.Count > 0)
            {
                foreach (Match patternMatch in matches)
                {
                    var jsonPath = patternMatch.Value;
                    var reference = ExternalDataContext.GetReferenceData(jsonPath);
                    if (reference.PlaceHolderType.Equals(Constants.ReXDeleteCell,
                            StringComparison.CurrentCultureIgnoreCase))
                    {
                        continue;
                    }

                    runValues.AddRange(reference.Value.ToStringList());
                }
            }
            else
            {
                runValues.Add(split);
            }

            return runValues;
        }).ToList();
    }
    
    public override List<Run> GenerateOoxmlFlat()
    {
        if (Values.Count==0)
        {
            return new List<Run>{(Run)RefRun.CloneNode(true)};
        }

        var run = (Run)RefRun.CloneNode(true);
        var text = run.Elements<Text>().First();
        var txtValues =  Values.Select(iValues => 
            string.Join(", ", iValues));
        run.ReplaceChild(new Text(string.Join(", ", txtValues)), text);
        return new List<Run>{run};
    }
    
    public override List<Run> GenerateOoxml()
    {
        if (Values.Count==0)
        {
            return new List<Run>{(Run)RefRun.CloneNode(true)};
        }

        var noOfRuns = Values.Max(v => v.Count);
        var noOfValues = Values.Count;
        return Enumerable.Range(0, noOfRuns)
            .Select(i =>
            {
                var run = (Run)RefRun.CloneNode(true);
                var text = run.Elements<Text>().First();
                var txtValues = Enumerable.Range(0, noOfValues).Select(j =>
                {
                    if(i<Values[j].Count)
                        return Values[j][i];
                    return Values[j].Count == 1 ? Values[j][0] : "NA";
                });
                run.ReplaceChild(new Text(string.Join("", txtValues)), text);
                return run;
            }).ToList();
    }
}