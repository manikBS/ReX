namespace ReXReportBuilder.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Converter;
using ReXReportBuilder.Core;
using ReXReportBuilder.Model;
using ReXReportBuilder.Repository;

[ApiController]
[Route("[controller]")]
public class ReportBuilderController : ControllerBase
{
    private readonly ILogger<ReportBuilderController> _logger;
    private readonly RexExecutionMetricRepository _repository;
    private readonly RexReportTemplateRepository _templateRepository;
    private readonly IPdfConverterStrategy? _converterStrategy;
    private readonly IConfiguration _configuration;

    public ReportBuilderController(ILogger<ReportBuilderController> logger, IConfiguration configuration, RexExecutionMetricRepository executionMetricRepository, RexReportTemplateRepository rexReportTemplateRepository)
    {
        _logger = logger;
        _configuration = configuration;
        _repository = executionMetricRepository;
        _templateRepository = rexReportTemplateRepository;
        _converterStrategy = _configuration["PdfConverterStrategy"] switch
        {
            Constants.Aspose => new AsposeConverter(),
            Constants.GoogleDrive => new GoogleDriveConverter(),
            Constants.Interop => new InteropConverter(),
            _ => throw new ArgumentOutOfRangeException(
                $"PdfConverterStrategy needs to be one of \"Aspose\", \"GoogleDrive\", \"Interop\"")
        };
    }
    
    /// <summary>
    /// Returns information about the controller.
    /// </summary>
    /// <returns>Information about the controller.</returns>
    [HttpGet("whoami")]
    public string WhoAmI()
    {
        _logger.LogInformation("[ReportBuilderController] I am ReX!!!");
        return "[ReportBuilderController] I am ReX!!!";
    }

    [HttpGet("whoami1")]
    [Authorize]
    [Authorize(Roles = "Admin")]
    public string WhoAmI1()
    {
        _logger.LogInformation("[ReportBuilderController] I am ReX!!!");
        return "[ReportBuilderController] I am ReX!!!";
    }

    /// <summary>
    /// Generates a report.
    /// </summary>
    /// <param name="officeFile">The office file to use for report generation.</param>
    /// <param name="dataFile">The data file to use for report generation.</param>
    /// <param name="isPdfConversionRequired">The office file to use for report generation.</param>
    /// <param name="outputFileName">The data file to use for report generation.</param>
    /// <returns>The generated report.</returns>
    [HttpPost("generate")]
    public IActionResult GenerateReport(IFormFile officeFile, IFormFile dataFile, bool isPdfConversion, string outputFileName)
    {
        _logger.LogInformation("Generating Report...");
        using var officeDataStream = new MemoryStream();
        officeFile.CopyTo(officeDataStream);

        using var dataStream = dataFile.OpenReadStream();
        var officeReportBuilder = OfficeReportBuilder.GetOfficeReportBuilder(officeDataStream, dataStream, officeFile.ContentType );
        var generatedReport = officeReportBuilder.GenerateReport();
        var generatedReportStream = new MemoryStream();
        generatedReport.Item1.Clone(generatedReportStream);
        
        generatedReportStream.Seek(0, SeekOrigin.Begin);
        
        _logger.LogInformation("Report generated successfully");

        var resultStream = generatedReportStream;
        var contentType = officeFile.ContentType;

        if (isPdfConversion)
        {
            switch (officeFile.ContentType)
            {
                case Constants.PresentationContentType:
                    _logger.LogInformation("Initiating report conversion from PPTX to PDF");
                    resultStream = _converterStrategy?.ConvertPptxToPdf(generatedReportStream);
                    break;
                case Constants.WordContentType:
                    _logger.LogInformation("Initiating report conversion from DOCX to PDF");
                    resultStream = _converterStrategy?.ConvertDocxToPdf(generatedReportStream);
                    break;
            }

            contentType = Constants.PdfContentType;
        }

        return new FileStreamResult(resultStream ?? throw new InvalidOperationException(), contentType)
        {
            //TODO: Make it dynamic in nature
            FileDownloadName = outputFileName.Length==0 ? "example" : outputFileName + "." + GetExtension(contentType)
        };
    }

    [HttpPost("generateById")]
    public IActionResult GenerateReportById(Guid reportTemplateId, IFormFile dataFile, bool isPdfConversion, string outputFileName)
    {
        _logger.LogInformation("Generating Report...");
        RexReportTemplate? rexReportTemplate = _templateRepository.GetReportTemplate(reportTemplateId);
        if (rexReportTemplate == null)
        {
            return NotFound(); 
        }

        using var officeDataStream = new MemoryStream(rexReportTemplate.Content);

        using var dataStream = dataFile.OpenReadStream();
        var officeReportBuilder = OfficeReportBuilder.GetOfficeReportBuilder(officeDataStream, dataStream, rexReportTemplate.ContentType );
        var generatedReport = officeReportBuilder.GenerateReport();
        var generatedReportStream = new MemoryStream();
        generatedReport.Item1.Clone(generatedReportStream);
        
        generatedReportStream.Seek(0, SeekOrigin.Begin);
        
        _logger.LogInformation("Report generated successfully");

        var resultStream = generatedReportStream;
        var contentType = rexReportTemplate.ContentType;

        if (isPdfConversion)
        {
            switch (rexReportTemplate.ContentType)
            {
                case Constants.PresentationContentType:
                    _logger.LogInformation("Initiating report conversion from PPTX to PDF");
                    resultStream = _converterStrategy?.ConvertPptxToPdf(generatedReportStream);
                    break;
                case Constants.WordContentType:
                    _logger.LogInformation("Initiating report conversion from DOCX to PDF");
                    resultStream = _converterStrategy?.ConvertDocxToPdf(generatedReportStream);
                    break;
            }

            contentType = Constants.PdfContentType;
        }

        return new FileStreamResult(resultStream ?? throw new InvalidOperationException(), contentType)
        {
            //TODO: Make it dynamic in nature
            FileDownloadName = outputFileName.Length==0 ? "example" : outputFileName + "." + GetExtension(contentType)
        };
    }

    [HttpGet("{id}")]
    public IActionResult Get(Guid id)
    {
        var reportMetric = _repository.GetExecutionMetric(id);
        if (reportMetric == null)
            return NotFound();
        return Ok(reportMetric);
    }

    [HttpPost]
    public IActionResult Post([FromBody] RexTemplateExecutionMetric reportMetric)
    {
        _repository.CreateExecutionMetric(reportMetric);
        return CreatedAtAction(nameof(Get), new { id = reportMetric.Id }, reportMetric);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        _repository.DeleteExecutionMetric(id);
        return NoContent();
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

