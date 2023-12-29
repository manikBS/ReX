using DocumentFormat.OpenXml.Packaging;

namespace ReXReportBuilder.Core.SheetML;

public interface MSObjectResolver<T>
    where T: OpenXmlPackage
{
    public void Resolve(T openXmlPackage, ExternalDataContext externalDataContext,
        ProcessingContext processingContext);
}