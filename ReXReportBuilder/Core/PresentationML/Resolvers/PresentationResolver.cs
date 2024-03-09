using System.Text.RegularExpressions;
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
        foreach (var paragraph in shape.TextBody.Elements())
        {
            foreach (var run in paragraph.Elements<Run>())
            {
                if (run.Text == null) continue;
                var valToReplace = run.Text.Text;
                var matches = PlaceholderParser.GetPatternMatches(valToReplace);
                if (matches.Count>0)
                {
                    foreach (Match patternMatch in matches)
                    {
                        var jsonPath = patternMatch.Value;
                        var replaceValue = jsonPath;
                        var reference = externalDataContext.GetReferenceData(jsonPath);
                        if (reference.PlaceHolderType.Equals(Constants.ReXDeleteCell, StringComparison.CurrentCultureIgnoreCase))
                        {
                            continue;
                        }
                        if (reference.PlaceHolderType.Equals(Constants.ReXSingleValue, StringComparison.CurrentCultureIgnoreCase))
                        {
                            replaceValue = (string)reference.Value;
                        }
                        else if (reference.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
                        {
                            var values = (List<string>)reference.Value;
                            replaceValue = string.Join(", ", values);
                        }
                        valToReplace = valToReplace.Replace(jsonPath, replaceValue);
                    }
                }
                run.Text = new Text(valToReplace);
            }
        }
    }
}