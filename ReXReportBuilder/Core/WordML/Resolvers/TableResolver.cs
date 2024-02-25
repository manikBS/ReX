using DocumentFormat.OpenXml.Packaging;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class TableResolver: IMsObjectResolver<WordprocessingDocument>
{
    public void Resolve(WordprocessingDocument openXmlPackage, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext)
    {
        
    }
}