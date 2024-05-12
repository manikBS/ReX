using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using ReXReportBuilder.Core.WordML.Resolvers;

namespace ReXReportBuilder.Core.WordML;

public class AltRexRun: RexRun
{
    public AltRexRun(Run run, ExternalDataContext externalDataContext, ProcessingContext processingContext) 
        : base(run, externalDataContext, processingContext)
    {
        if(RefRun.GetFirstChild<AlternateContent>()!=null)
            ResolveAlternateContent(RefRun.GetFirstChild<AlternateContent>()!);
    }
    
    private void ResolveAlternateContent(AlternateContent alternateContent)
    {
        foreach (var textBoxContent in alternateContent.Descendants<TextBoxContent>())
        {
            var paragraph = textBoxContent.GetFirstChild<Paragraph>();
            if (paragraph != null) ParagraphResolver.SmartResolve(paragraph, ExternalDataContext, ProcessingContext);
        }
    }

    public override List<Run> GenerateOoxmlFlat()
    {
        return new List<Run> { RefRun };
    }

    public override List<Run> GenerateOoxml()
    {
        return new List<Run> { RefRun };
    }
}