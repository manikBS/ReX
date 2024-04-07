using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.IdentityModel.Tokens;
using ReXReportBuilder.Core.parser;

namespace ReXReportBuilder.Core.WordML;

public class RexRun : Run
{
    private Run RefRun { get; }
    private List<string> Values { get; }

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
        var text = run.Elements<Text>().First();
        run.ReplaceChild(new Text(string.Join(", ", Values)), text);
        return run;
    }
    
    public Run GenerateOoxmlRun(int i)
    {
        var run = (Run)RefRun.CloneNode(true);
        var text = run.Elements<Text>().First();
        if(i<Values.Count)
            run.ReplaceChild(new Text(Values[i]), text);
        else
            run.ReplaceChild(Values.Count == 1 ? new Text(Values[0]) : new Text("NA"), text);
        return run;
    }
    
    public IEnumerable<RexRun> ResolveRun(ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var text = RefRun.Elements<Text>().First();
        var valToReplace = text.Text;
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
    
    public static bool PropertiesAreEqual(RunProperties? prop1, RunProperties? prop2)
    {
        if (prop1 == null && prop2 == null) return true;
        if (prop1 == null || prop2 == null) return false;
        return prop1.InnerXml.Equals(prop2.InnerXml)
               && prop1.Bold == prop2.Bold
               && prop1.Italic == prop2.Italic
               && prop1.FontSize == prop2.FontSize;
    }

    public static List<OpenXmlElement> CombineAdjacentRuns(List<List<OpenXmlElement>> groupedElements)
    {
        var elementsAfterCombining = new List<OpenXmlElement>();
        groupedElements.ForEach(group =>
        {
            var firstEle = group.First();
            if (firstEle is Run firstRun)
            {
                var text = firstRun.GetFirstChild<Text>();
                var combinedText = string.Join("", group.Select(r => CombineText((Run)r)));
                if (text != null) text.Text = combinedText;
                else firstRun.AddChild(new Text(combinedText));
                elementsAfterCombining.Add(firstRun);
            }
            else
            {
                if(group.Count>0)
                    elementsAfterCombining.AddRange(group);
            }
        });
        return elementsAfterCombining;
    }

    private static string CombineText(Run run)
    {
        return string.Join("", run.Elements<Text>().Select(t=>t.Text));
    }
}