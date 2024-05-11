using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ReXReportBuilder.Core.WordML;

public class RexParagraph
{
    private Paragraph RefParagraph { get; }
    private List<OpenXmlElement> PElements { get; }

    public RexParagraph(Paragraph refParagraph, List<OpenXmlElement> pElements)
    {
        PElements = pElements;
        RefParagraph = refParagraph;
    }

    public List<Paragraph> GenerateOoxmlFlatParagraph(ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        var paragraph = (Paragraph)RefParagraph.CloneNode(true);
        paragraph.RemoveAllChildren();
        PElements.ForEach(ele =>
        {
            switch (ele)
            {
                case RexRun rexRun:
                    paragraph.Append(rexRun.GenerateOoxmlFlatRun(externalDataContext, processingContext));
                    break;
                default:
                    paragraph.Append(ele.CloneNode(true));
                    break;
            }
        });
        return new List<Paragraph> { paragraph };
    }

    private Paragraph GenerateOoxmlParagraph(int i, ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        var paragraph = (Paragraph)RefParagraph.CloneNode(true);
        paragraph.RemoveAllChildren();
        PElements.ForEach(ele =>
        {
            switch (ele)
            {
                case RexRun rexRun:
                    paragraph.Append(rexRun.GenerateOoxmlRun(i, externalDataContext, processingContext));
                    break;
                default:
                    paragraph.Append(ele.CloneNode(true));
                    break;
            }
        });
        return paragraph;
    }

    public List<Paragraph> GenerateOoxmlParagraphs(ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        var noOfParagraphs = RexRun.GetMaxRows(PElements.OfType<RexRun>());
        return Enumerable.Range(0, noOfParagraphs).Select(i=>GenerateOoxmlParagraph(i,externalDataContext, processingContext)).ToList();
    }
    
    public static List<Paragraph> GetRexParaGraph(Paragraph paragraph, ExternalDataContext externalDataContext,
        ProcessingContext processingContext, bool flat)
    {
        paragraph.RemoveAllChildren<ProofError>();
        var processedParagraphElements = CombineRunsWithSameProp(paragraph.Elements());
        var rexRuns = new List<OpenXmlElement>();
        foreach (var runEle in processedParagraphElements)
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
        return !flat ? new RexParagraph(paragraph, rexRuns).GenerateOoxmlParagraphs(externalDataContext, processingContext) 
            : new RexParagraph(paragraph, rexRuns).GenerateOoxmlFlatParagraph(externalDataContext, processingContext);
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
                    if (RexRun.PropertiesAreEqual(currentProperties, previousProperties) 
                        && run.GetFirstChild<AlternateContent>()==null
                        && run.GetFirstChild<Text>()!=null)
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