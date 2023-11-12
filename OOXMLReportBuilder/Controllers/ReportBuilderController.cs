using DocumentFormat.OpenXml.Packaging;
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
    
    [HttpGet("whoami")]
    public String whoami()
    {
        _logger.LogInformation("[ReportBuilderController] I am ReX!!!");
        return "[ReportBuilderController] I am ReX!!!";
    }

    [HttpPost("generate")]
    public IActionResult GenearteReport(IFormFile officeFile, IFormFile dataFile)
    {
        _logger.LogInformation("[ReportBuilderController] Generating Report...");
        using MemoryStream officeDataStream = new MemoryStream();
        officeFile.CopyTo(officeDataStream);

        using var dataStream = dataFile.OpenReadStream();
        OfficeReportBuilder officeReportBuilder = OfficeReportBuilder.GetOfficeReportBuilder(officeDataStream, dataStream, officeFile.ContentType );
        OpenXmlPackage generatedReport = officeReportBuilder.GenerateReport();
        MemoryStream resultStream = new MemoryStream();
        generatedReport.Clone(resultStream);
        // Reset the position of the MemoryStream to the beginning
        resultStream.Seek(0, SeekOrigin.Begin);
        return new FileStreamResult(resultStream, Constants.ExcelContentType)
        {
            //TODO: Make it dynamic in nature
            FileDownloadName = "example.xlsx" 
        };
    }
}