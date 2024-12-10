namespace ReXReportBuilder.Controllers;

using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Converter;
using ReXReportBuilder.Core;
using ReXReportBuilder.Model;
using ReXReportBuilder.Repository;

//[Authorize]
[ApiController]
[Route("api/[controller]")]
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

        var userName = "sss";//AuthUtility.GetUserIdFromIdentity(User);

        if (userName == null)
        {
            return Unauthorized("User not authenticated.");
        }

        /*var executionMetric = new RexTemplateExecutionMetric
        {
            Id = Guid.NewGuid(),
            ReportTemplateId = Guid.Empty,
            TriggeredBy = userName,
            ExecutionStartTime = DateTime.UtcNow,
            Status = "In Progress",
        };
        _repository.CreateExecutionMetric(executionMetric);
*/
        try
        {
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

            /*executionMetric.Status = "Completed";
            executionMetric.GeneratedReport = resultStream.ToArray();
            _repository.UpdateExecutionMetric(executionMetric);*/

            return new FileStreamResult(resultStream ?? throw new InvalidOperationException(), contentType)
            {
                //TODO: Make it dynamic in nature
                FileDownloadName = outputFileName.Length==0 ? "example" : outputFileName + "." + GetExtension(contentType)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report");

            /*executionMetric.ExecutionEndTime = DateTime.UtcNow;
            executionMetric.Status = "Failed";
            executionMetric.Logs = Encoding.UTF8.GetBytes(ex.ToString());
            _repository.UpdateExecutionMetric(executionMetric); */

            return StatusCode(500, "An error occurred while generating the report." + ex.Message);
        }
    }

    [HttpPost("generateById")]
    public IActionResult GenerateReportById(
        [FromForm] string reportTemplateId,
        [FromForm] IFormFile dataFile, 
        [FromForm] bool isPdfConversion, 
        [FromForm] string outputFileName)
    {
        var userName = AuthUtility.GetUserIdFromIdentity(User);

        if (userName == null)
        {
            return Unauthorized("User not authenticated.");
        }


        _logger.LogInformation("Generating Report...");
        if (!Guid.TryParse(reportTemplateId, out var templateGuid))
        {
            return BadRequest("Invalid report template ID.");
        }
        RexReportTemplate? rexReportTemplate = _templateRepository.GetReportTemplate(templateGuid);
        if (rexReportTemplate == null)
        {
            return NotFound(); 
        }

        // Initialize execution metric
        var executionMetric = new RexTemplateExecutionMetric
        {
            Id = Guid.NewGuid(),
            ReportTemplateId = templateGuid,
            TriggeredBy = userName,
            ExecutionStartTime = DateTime.UtcNow,
            Status = "In Progress",
        };
        _repository.CreateExecutionMetric(executionMetric);

        try
        {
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

            executionMetric.Status = "Completed";
            executionMetric.GeneratedReport = resultStream.ToArray();
            _repository.UpdateExecutionMetric(executionMetric);

            return new FileStreamResult(resultStream ?? throw new InvalidOperationException(), contentType)
            {
                //TODO: Make it dynamic in nature
                FileDownloadName = outputFileName.Length==0 ? "example" : outputFileName + "." + GetExtension(contentType)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating report");

            executionMetric.ExecutionEndTime = DateTime.UtcNow;
            executionMetric.Status = "Failed";
            executionMetric.Logs = Encoding.UTF8.GetBytes(ex.ToString());
            _repository.UpdateExecutionMetric(executionMetric); 

            return StatusCode(500, "An error occurred while generating the report." + ex.Message);
        }
    }

    [HttpGet("{id}")]
    public IActionResult Get(Guid id)
    {
        var userName = AuthUtility.GetUserIdFromIdentity(User);

        if (userName == null)
        {
            return Unauthorized("User not authenticated.");
        }

        var reportMetric = _repository.GetExecutionMetric(id);
        if (reportMetric == null)
            return NotFound();
        return Ok(reportMetric);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var userName = AuthUtility.GetUserIdFromIdentity(User);

        if (userName == null)
        {
            return Unauthorized("User not authenticated.");
        }

        var executionMetrics = _repository.GetAllExecutionMetrics()
            .Where(rt => rt.TriggeredBy == userName)
            .OrderByDescending(rt => rt.ExecutionStartTime)
            .Take(50) ; 
        return Ok(executionMetrics); 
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

