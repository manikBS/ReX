using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using ReXReportBuilder.Core.WordML.Resolvers;

namespace ReXReportBuilder.Core.WordML;

public class RexParagraph
{
    private readonly bool _isFlatResolution;
    private readonly ExternalDataContext _externalDataContext;
    private readonly ProcessingContext _processingContext;
    private Paragraph RefParagraph { get; }
    private List<OpenXmlElement> PElements { get; }

    public RexParagraph(Paragraph refParagraph, bool _isFlatResolution, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        this._isFlatResolution = _isFlatResolution;
        _externalDataContext = externalDataContext;
        _processingContext = processingContext;        
        RefParagraph = refParagraph;

        PElements = GetPElements();
    }

    private List<OpenXmlElement> GetPElements()
    {
        RefParagraph.RemoveAllChildren<ProofError>();
        var processedParagraphElements = CombineRunsWithSameProp(RefParagraph.Elements());
        var pElements = new List<OpenXmlElement>();
        foreach (var runEle in processedParagraphElements)
        {
            switch (runEle)
            {
                case Run run:
                    pElements.AddRange(new RunResolver(run, _isFlatResolution, _externalDataContext, _processingContext).Resolve());
                    break;
                default:
                    pElements.Add(runEle);
                    break;
            }
        }

        return pElements;
    }

    public List<Paragraph> GenerateOoxmlFlat()
    {
        if (PElements.Count==0)
        {
            return new List<Paragraph>{(Paragraph)RefParagraph.CloneNode(true)};
        }
        
        var paragraph = (Paragraph)RefParagraph.CloneNode(true);
        paragraph.RemoveAllChildren();
        PElements.ForEach(ele =>
        {
            switch (ele)
            {
                case Run processedRun:
                    paragraph.Append(processedRun.CloneNode(true));
                    break;
                default:
                    paragraph.Append(ele.CloneNode(true));
                    break;
            }
        });
        return new List<Paragraph> { paragraph };
    }

    public List<Paragraph> GenerateOoxml()
    {
        var processedRuns = PElements.Where(ele => ele is Run).ToList();
        var noOfParagraphs = processedRuns.Count();
        
        if (PElements.Count==0 || noOfParagraphs==0)
        {
            return new List<Paragraph>{(Paragraph)RefParagraph.CloneNode(true)};
        }
        
        return Enumerable.Range(0, noOfParagraphs).Select(i =>
        {
            var paragraph = (Paragraph)RefParagraph.CloneNode(true);
            paragraph.RemoveAllChildren();
            PElements.ForEach(ele =>
            {
                switch (ele)
                {
                    case Run processedRun:
                        if(processedRun.Equals(processedRuns[i]))
                            paragraph.Append(processedRun.CloneNode(true));
                        break;
                    default:
                        paragraph.Append(ele.CloneNode(true));
                        break;
                }
            });
            return paragraph;
        }).ToList();
    }

    private List<OpenXmlElement> CombineRunsWithSameProp(IEnumerable<OpenXmlElement> pElements)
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