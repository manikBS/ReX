using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class ParagraphResolver: Resolver<Paragraph>
{
    public ParagraphResolver(Paragraph paragraph, ExternalDataContext externalDataContext, ProcessingContext processingContext) 
        : base(paragraph, externalDataContext, processingContext)
    {
    }

    protected override void PreProcess()
    {
        var paragraph = ResolutionObject;
        paragraph.RemoveAllChildren<ProofError>();
        var processedParagraphElements = CombineRunsWithSameProp(paragraph.Elements());
    }

    protected override void Resolve()
    {
        throw new NotImplementedException();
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
                    if (RexRun.PropertiesAreEqual(currentProperties, previousProperties) && run.GetFirstChild<AlternateContent>()==null)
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