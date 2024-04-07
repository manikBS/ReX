using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.IdentityModel.Tokens;
using ReXReportBuilder.Core.parser;
using Run = DocumentFormat.OpenXml.Drawing.Run;
using RunProperties = DocumentFormat.OpenXml.Drawing.RunProperties;
using Text = DocumentFormat.OpenXml.Drawing.Text;

namespace ReXReportBuilder.Core.PresentationML;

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
    
    public static bool PropertiesAreEqual(RunProperties? prop1, RunProperties? prop2)
    {
        if (prop1 == null && prop2 == null) return true;
        if (prop1 == null || prop2 == null) return false;
        return prop1.InnerXml.Equals(prop2.InnerXml) 
               && (prop1.Bold ?? new BooleanValue(false)) == (prop2.Bold ?? new BooleanValue(false)) 
               && (prop1.Dirty ?? new BooleanValue(false)) == (prop2.Dirty ?? new BooleanValue(false)) 
               && (prop1.Italic ?? new BooleanValue(false)) == (prop2.Italic ?? new BooleanValue(false)) 
               && (prop1.Kumimoji ?? new BooleanValue(false)) == (prop2.Kumimoji ?? new BooleanValue(false)) 
               && (prop1.Kerning ?? new Int32Value(0)) == (prop2.Kerning ?? new Int32Value(0))
               && (prop1.Baseline ?? new Int32Value(0)) == (prop2.Baseline ?? new Int32Value(0))
               && (prop1.FontSize ?? new Int32Value(0)) == (prop2.FontSize ?? new Int32Value(0))
               && (prop1.Bookmark ?? new StringValue("")) == (prop2.Bookmark ?? new StringValue(""))
               && (prop1.Language ?? new StringValue("")) == (prop2.Language ?? new StringValue(""))
               /*&& (prop1.Outline ?? new Outline()) == (prop2.Outline ?? new Outline())*/
               && (prop1.Underline ?? new EnumValue<TextUnderlineValues>(TextUnderlineValues.None))
                    .Equals(prop2.Underline ?? new EnumValue<TextUnderlineValues>(TextUnderlineValues.None))
               && (prop1.Strike ?? new EnumValue<TextStrikeValues>(TextStrikeValues.NoStrike))
                    .Equals(prop2.Strike ?? new EnumValue<TextStrikeValues>(TextStrikeValues.NoStrike))
               && (prop1.Capital ?? new EnumValue<TextCapsValues>(TextCapsValues.None))
                    .Equals(prop2.Capital ?? new EnumValue<TextCapsValues>(TextCapsValues.None));
    }

    public static List<OpenXmlElement> CombineAdjacentRuns(List<List<OpenXmlElement>> groupedElements)
    {
        var elementsAfterCombining = new List<OpenXmlElement>();
        groupedElements.ForEach(group =>
        {
            var firstEle = group.First();
            if (firstEle is Run)
            {
                var firstRun = (Run)firstEle;
                var text = firstRun.GetFirstChild<Text>();
                var combinedText = string.Join("", group.Select(r => ((Run)r).GetFirstChild<Text>()?.Text??""));
                if (text != null) text.Text = combinedText;
                elementsAfterCombining.Add(firstRun);
            }
            else
            {
                if(group.Count>0)
                    elementsAfterCombining.Add(group.First());
            }
        });
        return elementsAfterCombining;
    }
}