using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ReXReportBuilder.Core;

namespace ReXReportBuilder.Controllers;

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
    public String Whoami()
    {
        _logger.LogInformation("[ReportBuilderController] I am ReX!!!");
        return "[ReportBuilderController] I am ReX!!!";
    }

    [HttpPost("generate")]
    public IActionResult GenearteReport(IFormFile officeFile, IFormFile dataFile)
    {
        _logger.LogInformation("[ReportBuilderController] Generating Report...");
        using var officeDataStream = new MemoryStream();
        officeFile.CopyTo(officeDataStream);

        using var dataStream = dataFile.OpenReadStream();
        var officeReportBuilder = OfficeReportBuilder.GetOfficeReportBuilder(officeDataStream, dataStream, officeFile.ContentType );
        var generatedReport = officeReportBuilder.GenerateReport();
        var resultStream = new MemoryStream();
        generatedReport.Clone(resultStream);
        
        resultStream.Seek(0, SeekOrigin.Begin);
        return new FileStreamResult(resultStream, officeFile.ContentType)
        {
            //TODO: Make it dynamic in nature
            FileDownloadName = "example." + GetExtension(officeFile.ContentType)
        };
    }

    private string GetExtension(string officeFileContentType)
    {
        switch(officeFileContentType) {
            case Constants.ExcelContentType:
                return "xlsx";
            case Constants.PresentationContentType:
                return "pptx";
            case Constants.WordContentType:
                return "docx";
            default:
                throw new ArgumentOutOfRangeException(nameof(officeFileContentType), officeFileContentType,
                    "File Type needs to be one of \"Excel\", \"Presentation\", \"Word\"");
        };
    }
}

