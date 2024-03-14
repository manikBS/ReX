using System.Net.Mime;
using Aspose.Slides;
using Aspose.Slides.Export;
using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Converter;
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
    public string Whoami()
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
        generatedReport.Item1.Clone(resultStream);
        
        resultStream.Seek(0, SeekOrigin.Begin);
        /*if (officeFile.ContentType == Constants.PresentationContentType)
        {
            var pdfStream = InteropConverter.ConvertPptToPdf(resultStream);
            return new FileStreamResult(pdfStream, Constants.PdfContentType)
            {
                //TODO: Make it dynamic in nature
                FileDownloadName = "example." + GetExtension(Constants.PdfContentType)
            };
        }*/
        return new FileStreamResult(resultStream, officeFile.ContentType)
        {
            //TODO: Make it dynamic in nature
            FileDownloadName = "example." + GetExtension(officeFile.ContentType)
        };
    }

    private string GetExtension(string officeFileContentType)
    {
        return officeFileContentType switch
        {
            Constants.ExcelContentType => Constants.ExcelExt,
            Constants.PresentationContentType => Constants.PresentationExt,
            Constants.WordContentType => Constants.WordExt,
            Constants.PdfContentType => Constants.PdfExt,
            _ => throw new ArgumentOutOfRangeException(nameof(officeFileContentType), officeFileContentType,
                "File Type needs to be one of \"Excel\", \"Presentation\", \"Word\"")
        };
    }
}

