using DocumentFormat.OpenXml.Packaging;

namespace ReXReportBuilder.Core.PresentationML;

public class PresentationBuilder : OfficeReportBuilder
{
    public PresentationBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage) : base(externalDataContext, openXmlPackage)
    {
    }

    public PresentationBuilder(string dataString, OpenXmlPackage openXmlPackage) : base(dataString, openXmlPackage)
    {
    }

    public override OpenXmlPackage GenerateReport()
    {
        throw new NotImplementedException();
    }
}