using System.Xml;
using Microsoft.AspNetCore.Mvc;
using OOXMLReportBuilder.Core;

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

    [HttpGet(Name = "Test")]
    public void Get()
    {
        using (StreamReader reader = new StreamReader(@"C:\Users\somay\OneDrive\Documents\dev\OOXMLReportBuilder\OOXMLReportBuilder\Test.json"))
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
        }
    }
}