using DocumentFormat.OpenXml.Office2013.WebExtension;
using DocumentFormat.OpenXml.Packaging;

namespace OOXMLReportBuilder.Core;

public abstract class OfficeReportBuilder
{
    public static OpenXmlPackage GetOfficeReportBuilder(Stream stream, string fileType)
    {
        try
        {
            switch (fileType)
            {
                case OfficeFileType.Excel:
                    return SpreadsheetDocument.Open(stream, true);
                case OfficeFileType.Presentation:
                    return PresentationDocument.Open(stream, true);
                case OfficeFileType.Word:
                    return WordprocessingDocument.Open(stream, true);
                default:
                    throw new ApplicationException(
                        "File Type needs to be one of \"Excel\", \"Presentation\", \"Word\"");
            }
        }
        catch (Exception e)
        {
            throw new ApplicationException(e.Message);
        }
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

public static class OfficeFileType
{
    public const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public const string Presentation = "application/vnd.openxmlformats-officedocument.powerpointml.document";
    public const string Word = "application/vnd.openxmlformats-officedocument.wordml.document";
}