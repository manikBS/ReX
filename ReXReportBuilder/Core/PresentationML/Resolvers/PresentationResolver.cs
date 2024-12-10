using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using GraphicFrame = DocumentFormat.OpenXml.Presentation.GraphicFrame;
using GroupShape = DocumentFormat.OpenXml.Presentation.GroupShape;
using Shape = DocumentFormat.OpenXml.Presentation.Shape;

namespace ReXReportBuilder.Core.PresentationML.Resolvers;

public class PresentationResolver : IMsObjectResolver<PresentationDocument>
{
    public void Resolve(PresentationDocument presentationDocument, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext)
    {
        var presentationProcessingContext = (ProcessingContext)processingContext;
        if (presentationDocument.PresentationPart == null) return;
        foreach (var slidePart in presentationDocument.PresentationPart.SlideParts)
        {
            if (slidePart.Slide.CommonSlideData?.ShapeTree == null) continue;
            foreach (var slideElement in slidePart.Slide.CommonSlideData.ShapeTree.Elements())
            {
                switch (slideElement)
                {
                    case Shape shape:
                        ResolveShape(shape, externalDataContext, presentationProcessingContext);
                        break;
                    case GroupShape groupShape:
                        ResolveGroupShape(groupShape, externalDataContext, presentationProcessingContext);
                        break;
                    case GraphicFrame graphicFrame:
                        ResolveGraphicFrame(graphicFrame, externalDataContext, presentationProcessingContext);
                        break;
                }
            }
        }
    }

    private void ResolveGraphicFrame(GraphicFrame graphicFrame, ExternalDataContext externalDataContext,
    ProcessingContext processingContext)
    {
        if (graphicFrame.Graphic?.GraphicData == null) return;
        foreach (var table in graphicFrame.Graphic.GraphicData.Elements<Table>())
        {
            var rexTable = new RexTable(table, externalDataContext, processingContext);
            graphicFrame.Graphic.GraphicData.ReplaceChild(rexTable.GenerateOoxmlTable(), table);
        }
    }

    private void ResolveGroupShape(GroupShape groupShape, ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        foreach (var groupElement in groupShape.Elements())
        {
            switch (groupElement)
            {
                case Shape shape:
                    ResolveShape(shape, externalDataContext, processingContext);
                    break;
                case GroupShape childGroupShape:
                    ResolveGroupShape(childGroupShape, externalDataContext, processingContext);
                    break;
            }
        }
    }

    private void ResolveShape(Shape shape, ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        if (shape.TextBody == null) return;
        ResolveTextBody(shape.TextBody, externalDataContext, processingContext);
        
    }

    public static void ResolveTextBody(TypedOpenXmlCompositeElement textBody, ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        var paragraphs = textBody.Elements<Paragraph>().ToArray();
        foreach (var paragraph in paragraphs)
        {
            if (paragraph.ParagraphProperties != null &&
    (paragraph.ParagraphProperties.GetFirstChild<BulletFont>() != null ||
     paragraph.ParagraphProperties.GetFirstChild<CharacterBullet>() != null ||
     paragraph.ParagraphProperties.GetFirstChild<BulletColor>() != null ||
     paragraph.ParagraphProperties.GetFirstChild<BulletSizePercentage>() != null ||
     paragraph.ParagraphProperties.GetFirstChild<BulletSizePoints>() != null))
            {
                RexParagraph.GetRexParaGraph(paragraph, externalDataContext, processingContext, false)
                    .ForEach(par => textBody.InsertBefore(par, paragraph));
                textBody.RemoveChild(paragraph);
            }
            else
            {
                textBody.ReplaceChild(
                    RexParagraph.GetRexParaGraph(paragraph, externalDataContext, processingContext, true)[0],
                    paragraph);
            }
        }
    }
}