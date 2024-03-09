using DocumentFormat.OpenXml.Packaging;
using ReXReportBuilder.Core.WordML.Resolvers;

namespace ReXReportBuilder.Core.WordML;

public class DocumentBuilder : OfficeReportBuilder
{
    private readonly List<IMsObjectResolver<WordprocessingDocument>> _wordObjectResolvers = new() 
        {new DocumentResolver(), new TableResolver(), new ChartResolver()};
    
    public DocumentBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage, ProcessingContext processingContext)
        : base(externalDataContext, openXmlPackage, processingContext)
    {
    }

    public DocumentBuilder(string dataString, OpenXmlPackage openXmlPackage, ProcessingContext processingContext)
        : base(dataString, openXmlPackage, processingContext)
    {
    }

    public override (OpenXmlPackage, IOfficeProcessingContext) GenerateReport()
    {
        var wordProcessingDocument = (WordprocessingDocument)OpenXmlPackage;
        var wordProcessingContext = (ProcessingContext)ProcessingContext;
        
        _wordObjectResolvers.ForEach(
            resolver => resolver.Resolve(wordProcessingDocument, ExternalDataContext, wordProcessingContext));
        
        wordProcessingDocument.DeletePart(wordProcessingDocument.WebExTaskpanesPart);
        Validate(OpenXmlPackage);
        return (wordProcessingDocument, wordProcessingContext);
    }
}