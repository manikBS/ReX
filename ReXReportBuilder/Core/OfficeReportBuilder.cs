using System.Diagnostics;
using DocumentFormat.OpenXml.Office2013.WebExtension;
using DocumentFormat.OpenXml.Packaging;
using OOXMLReportBuilder.Core.SheetML;

namespace OOXMLReportBuilder.Core;

public abstract class OfficeReportBuilder
{
    protected readonly ExternalDataContext ExternalDataContext;
    protected readonly OpenXmlPackage OpenXmlPackage;

    protected OfficeReportBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage)
    {
        ExternalDataContext = externalDataContext;
        OpenXmlPackage = openXmlPackage;
    }
    
    protected OfficeReportBuilder(string dataString, OpenXmlPackage openXmlPackage)
    {
        ExternalDataContext = GetExternalDataContext(openXmlPackage, dataString);
        OpenXmlPackage = openXmlPackage;
    }

    public abstract OpenXmlPackage GenerateReport();
    
    public static OfficeReportBuilder GetOfficeReportBuilder(Stream officeStream, Stream dataStream, string fileType)
    {
        string dataString = new StreamReader(dataStream).ReadToEnd();

        try {
            OpenXmlPackage openXmlPackage;
            switch(fileType) {
                case Constants.ExcelContentType: 
                    openXmlPackage = SpreadsheetDocument.Open(officeStream, true);
                    return new SpreadSheetBuilder(dataString, openXmlPackage);
                case Constants.PresentationContentType:
                    openXmlPackage = PresentationDocument.Open(officeStream, true);
                    throw new ArgumentException("Not Implemented");
                case Constants.WordContentType:
                    openXmlPackage = WordprocessingDocument.Open(officeStream, true);
                    throw new ArgumentException("Not Implemented");
                default:
                    throw new ArgumentOutOfRangeException(nameof(fileType), fileType,
                        "File Type needs to be one of \"Excel\", \"Presentation\", \"Word\"");
             };
        } catch (Exception e) {
            throw new ApplicationException(e.Message);
        }
    }

    private static ExternalDataContext GetExternalDataContext(OpenXmlPackage openXmlPackage, string dataString)
    {
        var referenceString = GetPropertyValueByName(openXmlPackage, "RexTemplate") ?? String.Empty;
        return new ExternalDataContext(dataString, referenceString);
    }

    public static WebExtensionPart GetWebExtensionPart(OpenXmlPackage openXmlPackage)
    {
        return openXmlPackage.GetPartsOfType<WebExTaskpanesPart>().First()
            .GetPartsOfType<WebExtensionPart>().First();
    }
    
    public static string? GetPropertyValueByName(OpenXmlPackage openXmlPackage, string propertyName)
    {
        return GetWebExtensionPart(openXmlPackage).WebExtension.WebExtensionPropertyBag!
            .Where(wp => ((WebExtensionProperty)wp).Name!.Value!.Equals(propertyName))
            .Select(wp=> ((WebExtensionProperty)wp).Value!.Value).First();

    }
}