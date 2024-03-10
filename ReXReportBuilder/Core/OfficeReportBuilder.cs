using System.Diagnostics;
using DocumentFormat.OpenXml.Office2013.WebExtension;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using ReXReportBuilder.Core.PresentationML;
using ReXReportBuilder.Core.SheetML;
using ReXReportBuilder.Core.WordML;
using ProcessingContext = ReXReportBuilder.Core.SheetML.ProcessingContext;

namespace ReXReportBuilder.Core;

public abstract class OfficeReportBuilder
{
    protected readonly ExternalDataContext ExternalDataContext;
    protected readonly OpenXmlPackage OpenXmlPackage;
    public readonly IOfficeProcessingContext ProcessingContext;

    protected OfficeReportBuilder(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage, IOfficeProcessingContext processingContext)
    {
        ExternalDataContext = externalDataContext;
        OpenXmlPackage = openXmlPackage;
        ProcessingContext = processingContext;
    }
    
    protected OfficeReportBuilder(string dataString, OpenXmlPackage openXmlPackage, IOfficeProcessingContext processingContext)
    {
        ExternalDataContext = GetExternalDataContext(openXmlPackage, dataString);
        OpenXmlPackage = openXmlPackage;
        ProcessingContext = processingContext;
    }

    public abstract (OpenXmlPackage, IOfficeProcessingContext) GenerateReport();

    public static OfficeReportBuilder GetOfficeReportBuilder(Stream officeStream, Stream dataStream, string fileType)
    {
        var dataString = new StreamReader(dataStream).ReadToEnd();
        return GetOfficeReportBuilder(officeStream, dataString, fileType);
    }

    public static OfficeReportBuilder GetOfficeReportBuilder(Stream officeStream, string dataString, string fileType)
    {
        try {
            OpenXmlPackage openXmlPackage;
            switch(fileType) {
                case Constants.ExcelContentType: 
                    openXmlPackage = SpreadsheetDocument.Open(officeStream, true);
                    return new SpreadSheetBuilder(dataString, openXmlPackage, new SheetML.ProcessingContext());
                case Constants.PresentationContentType:
                    openXmlPackage = PresentationDocument.Open(officeStream, true);
                    return new PresentationBuilder(dataString, openXmlPackage, new PresentationML.ProcessingContext());
                case Constants.WordContentType:
                    openXmlPackage = WordprocessingDocument.Open(officeStream, true);
                    return new DocumentBuilder(dataString, openXmlPackage, new WordML.ProcessingContext());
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

    private static WebExtensionPart GetWebExtensionPart(OpenXmlPackage openXmlPackage)
    {
        return openXmlPackage.GetPartsOfType<WebExTaskpanesPart>().First()
            .GetPartsOfType<WebExtensionPart>().First();
    }

    private static string? GetPropertyValueByName(OpenXmlPackage openXmlPackage, string propertyName)
    {
        return GetWebExtensionPart(openXmlPackage).WebExtension.WebExtensionPropertyBag!
            .Where(wp => ((WebExtensionProperty)wp).Name!.Value!.Equals(propertyName))
            .Select(wp=> ((WebExtensionProperty)wp).Value!.Value).First();
    }

    public IEnumerable<ValidationErrorInfo> Validate(OpenXmlPackage openXmlPackage)
    {
        var validator = new OpenXmlValidator();
        return validator.Validate(openXmlPackage);
    }
}