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
    
    public Paragraph GenerateOoxmlFlatParagraph()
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
        return paragraph;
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
}