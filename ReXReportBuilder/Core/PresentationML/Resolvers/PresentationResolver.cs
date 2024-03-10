using System.Runtime.InteropServices.ComTypes;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using ReXReportBuilder.Core.SheetML;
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
        var paragraphs = shape.TextBody.Elements<Paragraph>().ToArray();
        foreach (var paragraph in paragraphs)
        {
            var rexRuns = new List<OpenXmlElement>();
            foreach (var runEle in paragraph.Elements())
            {
                switch (runEle)
                {
                    case Run run:
                        rexRuns.AddRange(ResolveRun(run, externalDataContext, processingContext));
                        break;
                    default:
                        rexRuns.Add(runEle);
                        break;
                }
            }

            if (paragraph.ParagraphProperties?.GetFirstChild<BulletFont>() != null)
            {
                new RexParagraph(paragraph, rexRuns).GenerateOoxmlParagraphs()
                    .ForEach(par => shape.TextBody.InsertBefore(par, paragraph));
                shape.TextBody.RemoveChild(paragraph);
            }
            else
            {
                shape.TextBody.ReplaceChild(
                    new RexParagraph(paragraph, rexRuns).GenerateOoxmlFlatParagraph(), paragraph);
            }
        }
        
        
    }

    private IEnumerable<RexRun> ResolveRun(Run run, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var valToReplace = run.Text?.Text??"";
        return PlaceholderParser.SplitStringByPattern(valToReplace).Select(split =>
        {
            var matches = PlaceholderParser.GetPatternMatches(split);
            var runValues = new List<string>();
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
                        runValues.Add((string)reference.Value);
                    }
                    else if (reference.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
                    {
                        runValues.AddRange((List<string>)reference.Value);
                    }
                }
            }
            else
            {
                runValues.Add(split);
            }
            return new RexRun(run, runValues);
        });
    }
}