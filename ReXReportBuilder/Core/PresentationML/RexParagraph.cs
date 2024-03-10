using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;

namespace ReXReportBuilder.Core.PresentationML;

public class RexParagraph
{
    private Paragraph RefParagraph { get; set; }
    private List<OpenXmlElement> PElements { get; set; }

    public RexParagraph(Paragraph refParagraph, List<OpenXmlElement> pElements)
    {
        PElements = pElements;
        RefParagraph = refParagraph;
    }
    
    public List<Paragraph> GenerateOoxmlFlatParagraph()
    {
        var paragraph = (Paragraph)RefParagraph.CloneNode(true);
        paragraph.RemoveAllChildren();
        PElements.ForEach(ele =>
        {
            switch (ele)
            {
                case RexRun rexRun:
                    paragraph.Append(rexRun.GenerateOoxmlFlatRun());
                    break;
                default:
                    paragraph.Append(ele.CloneNode(true));
                    break;
            }
        });
        return new List<Paragraph> { paragraph };
    }

    private Paragraph GenerateOoxmlParagraph(int i)
    {
        var paragraph = (Paragraph)RefParagraph.CloneNode(true);
        paragraph.RemoveAllChildren();
        PElements.ForEach(ele =>
        {
            switch (ele)
            {
                case RexRun rexRun:
                    paragraph.Append(rexRun.GenerateOoxmlRun(i));
                    break;
                default:
                    paragraph.Append(ele.CloneNode(true));
                    break;
            }
        });
        return paragraph;
    }

    public List<Paragraph> GenerateOoxmlParagraphs()
    {
        var noOfParagraphs = RexRun.GetMaxRows(PElements.OfType<RexRun>());
        return Enumerable.Range(0, noOfParagraphs).Select(GenerateOoxmlParagraph).ToList();
    }
    
    public static List<Paragraph> GetRexParaGraph(Paragraph paragraph, ExternalDataContext externalDataContext,
        ProcessingContext processingContext, bool flat)
    {
        var rexRuns = new List<OpenXmlElement>();
        foreach (var runEle in paragraph.Elements())
        {
            switch (runEle)
            {
                case Run run:
                    rexRuns.AddRange(new RexRun(run).ResolveRun(externalDataContext, processingContext));
                    break;
                default:
                    rexRuns.Add(runEle);
                    break;
            }
        }
        return !flat ? new RexParagraph(paragraph, rexRuns).GenerateOoxmlParagraphs() 
            : new RexParagraph(paragraph, rexRuns).GenerateOoxmlFlatParagraph();
    }
}