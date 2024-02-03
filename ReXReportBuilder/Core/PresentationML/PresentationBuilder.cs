using DocumentFormat.OpenXml.Packaging;

namespace ReXReportBuilder.Core.PresentationML;

public class PresentationBuilder : OfficeReportBuilder
{
    public PresentationBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage, ProcessingContext processingContext)
        : base(externalDataContext, openXmlPackage, processingContext)
    {
    }

    public PresentationBuilder(string dataString, OpenXmlPackage openXmlPackage, ProcessingContext processingContext) 
        : base(dataString, openXmlPackage, processingContext)
    {
    }

    public override OpenXmlPackage GenerateReport()
    {
        throw new NotImplementedException();
    }
}