using DocumentFormat.OpenXml.Wordprocessing;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class ParagraphResolver: Resolver<Paragraph, List<Paragraph>>
{
    private readonly RexParagraph _rexParagraph;
    private readonly bool _isFlatResolution;
    public ParagraphResolver(Paragraph paragraph, bool isFlatResolution, ExternalDataContext externalDataContext, ProcessingContext processingContext) 
        : base(paragraph, externalDataContext, processingContext)
    {
        _isFlatResolution = isFlatResolution;
        _rexParagraph = new RexParagraph(paragraph, isFlatResolution, ExternalDataContext, ProcessingContext);
    }

    public override List<Paragraph> Resolve()
    {
        return _isFlatResolution ? _rexParagraph.GenerateOoxmlFlat() : _rexParagraph.GenerateOoxml();
    }

    public static void SmartResolve(Paragraph paragraph, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        if ((paragraph.ParagraphProperties?.ParagraphStyleId?.Val?.Value??"").Equals("ListParagraph"))
        {
            new ParagraphResolver(paragraph, false, externalDataContext, processingContext).Resolve()
                .ForEach(par => paragraph.Parent!.InsertBefore(par, paragraph));
            paragraph.Parent!.RemoveChild(paragraph);
        }
        else
        {
            var newParagraphs = new ParagraphResolver(paragraph, true, externalDataContext, processingContext).Resolve();
            paragraph.Parent!.ReplaceChild(
                newParagraphs[0],
                paragraph);
        }
    }
}