using DocumentFormat.OpenXml.Packaging;
using ReXReportBuilder.Core.PresentationML.Resolvers;

namespace ReXReportBuilder.Core.PresentationML;

public class PresentationBuilder : OfficeReportBuilder
{
    private readonly List<IMsObjectResolver<PresentationDocument>> _pptObjectResolvers = new() 
        {new PresentationResolver(), new ChartResolver()};
    
    public PresentationBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage, ProcessingContext processingContext)
        : base(externalDataContext, openXmlPackage, processingContext)
    {
    }

    public PresentationBuilder(string dataString, OpenXmlPackage openXmlPackage, ProcessingContext processingContext) 
        : base(dataString, openXmlPackage, processingContext)
    {
    }

    public override (OpenXmlPackage, IOfficeProcessingContext) GenerateReport()
    {
        var presentationDocument = (PresentationDocument)OpenXmlPackage;
        var presentationContext = (ProcessingContext)ProcessingContext;
        
        _pptObjectResolvers.ForEach(
            resolver => resolver.Resolve(presentationDocument, ExternalDataContext, presentationContext));
        
        presentationDocument.DeletePart(presentationDocument.WebExTaskpanesPart);
        Validate(OpenXmlPackage);
        return (presentationDocument, presentationContext);
    }
}