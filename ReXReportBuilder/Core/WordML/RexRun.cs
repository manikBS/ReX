using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ReXReportBuilder.Core.WordML;

public abstract class RexRun : Run
{
    protected ExternalDataContext ExternalDataContext;
    protected ProcessingContext ProcessingContext;
    protected Run RefRun { get; }

    public RexRun(Run run, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        ExternalDataContext = externalDataContext;
        ProcessingContext = processingContext;
        RefRun = run;
    }

    public abstract List<Run> GenerateOoxmlFlat();
    public abstract List<Run> GenerateOoxml();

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
            if (firstEle is Run firstRun && firstRun.GetFirstChild<AlternateContent>()==null && firstRun
                    .GetFirstChild<Text>()!=null)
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
    
    private AlternateContent ResolveAlternateConent(AlternateContent alternateContent, ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        foreach (var textBoxContent in alternateContent.Descendants<TextBoxContent>())
        {
            var paragraph = textBoxContent.GetFirstChild<Paragraph>();
            var newParagraph = RexParagraph.GetRexParaGraph(paragraph, externalDataContext, processingContext, true)[0];
            textBoxContent.ReplaceChild(newParagraph, paragraph);
        }

        return alternateContent;
    }
}