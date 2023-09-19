using System.Xml;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Office2013.WebExtension;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Mvc;
using OOXMLReportBuilder.Core;
using OOXMLReportBuilder.Model;

namespace OOXMLReportBuilder.Controllers;

[ApiController]
[Route("[controller]")]
public class ReportBuilderController : ControllerBase
{
    private readonly ILogger<ReportBuilderController> _logger;

    public ReportBuilderController(ILogger<ReportBuilderController> logger)
    {
        _logger = logger;
    }
    
    [HttpGet("whoami")]
    public String whoami()
    {
        _logger.LogInformation("I am ReX!!!");
        return "I am ReX!!!";
    }

    [HttpPost("generate")]
    public IActionResult GenearteReport(IFormFile OfficeFile, IFormFile DataFile)
    {
        _logger.LogInformation("I am ReX!!!");
        using (MemoryStream officeDataStream = new MemoryStream())
        {
            OfficeFile.CopyTo(officeDataStream);
            OpenXmlPackage openXmlPackage = OfficeReportBuilder.GetOfficeReportBuilder(officeDataStream, OfficeFile.ContentType);
            string referenceString = OfficeReportBuilder.GetPropertyValueByName(openXmlPackage, "RexTemplate");
            
            using (var dataStream = DataFile.OpenReadStream())
            using (var dataReader = new StreamReader(dataStream))
            {
                string dataString = dataReader.ReadToEnd();
                ExternalDataContext externalDataContext = new ExternalDataContext(dataString, referenceString);

                Application application = new Application(externalDataContext, openXmlPackage);
                OpenXmlPackage o = application.a();
                var a = "drcfvgbhnjkm";

                MemoryStream ms = new MemoryStream();
                
                o.Clone(ms);

                // Reset the position of the MemoryStream to the beginning
                ms.Seek(0, SeekOrigin.Begin);
                return new FileStreamResult(ms, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = "example.xlsx" // Change the filename as needed
                };
            }
        }

        /*using (StreamReader reader = new StreamReader(@"C:\Users\somay\OneDrive\Documents\dev\OOXMLReportBuilder\OOXMLReportBuilder\Test.json"))
        {
            string jsonString = reader.ReadToEnd();
            XmlDocument document = new XmlDocument();
            document.Load(@"C:\Users\somay\OneDrive\Documents\dev\OOXMLReportBuilder\OOXMLReportBuilder\TestMetaData.xml");

            XmlElement element = document.DocumentElement;
            ExternalDataContext externalDataContext = new ExternalDataContext(jsonString, element);
            ExternalDataContext.ReferenceData a = externalDataContext.GetReferenceData("reportees_seat_nums");
            ExternalDataContext.ReferenceData b = externalDataContext.GetReferenceData("man_seat_num");

            Application application = new Application(externalDataContext);
            application.a();
            
            var qwertyui = 5;
        }*/
    }
}