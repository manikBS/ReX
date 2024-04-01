using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;

namespace ReXReportBuilder.Core.PresentationML;

public class RexParagraph
{
    private Paragraph RefParagraph { get; }
    private List<OpenXmlElement> PElements { get; }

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
        var processedParagraphElements = CombineRunsWithSameProp(paragraph.Elements());
        var paragraphElements = new List<OpenXmlElement>();
        foreach (var paragraphEle in processedParagraphElements)
        {
            switch (paragraphEle)
            {
                case Run run:
                    paragraphElements.AddRange(new RexRun(run).ResolveRun(externalDataContext, processingContext));
                    break;
                default:
                    paragraphElements.Add(paragraphEle);
                    break;
            }
        }
        return !flat ? new RexParagraph(paragraph, paragraphElements).GenerateOoxmlParagraphs() 
            : new RexParagraph(paragraph, paragraphElements).GenerateOoxmlFlatParagraph();
    }
    
    public static List<OpenXmlElement> CombineRunsWithSameProp(IEnumerable<OpenXmlElement> pElements)
    {
        var groupedElements = new List<List<OpenXmlElement>>();
        var runsToCombine = new List<OpenXmlElement>();
        RunProperties? previousProperties = null;

        foreach (var pElement in pElements)
        {
            switch (pElement)
            {
                case ParagraphProperties:
                    groupedElements.Add(new List<OpenXmlElement>(){pElement});
                    break;
                case Run run:
                {
                    var currentProperties = run.RunProperties;
                    if (RexRun.PropertiesAreEqual(currentProperties, previousProperties))
                    {
                        runsToCombine.Add(run);
                    }
                    else
                    {
                        if(runsToCombine.Count>0) groupedElements.Add(new List<OpenXmlElement>(runsToCombine));
                        runsToCombine.Clear();
                        runsToCombine.Add(run);
                    }
                    previousProperties = currentProperties;
                    break;
                }
                default:
                {
                    if(runsToCombine.Count>0) groupedElements.Add(new List<OpenXmlElement>(runsToCombine));
                    runsToCombine.Clear();
                    groupedElements.Add(new List<OpenXmlElement>(){pElement});
                    break;
                }
            }
        }

        if (runsToCombine.Count > 0)
        {
            groupedElements.Add(new List<OpenXmlElement>(runsToCombine));
        }

        return RexRun.CombineAdjacentRuns(groupedElements);
    }
}