using DocumentFormat.OpenXml.Packaging;
using ReXReportBuilder.Core.SheetML;

namespace ReXReportBuilder.Core;

public interface IMsObjectResolver<in T>
    where T: OpenXmlPackage
{
    public void Resolve(T openXmlPackage, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext);
}