using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Mvc;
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
    

    [HttpGet("g")]
    public void g()
        {
            // Example with 4 lists, you can add more lists as needed
            List<string> list1 = new List<string> { "3", "4", "12", "3", "4", "5", "6", "8", "0" };
            List<string> list2 = new List<string> { "5", "12", "3", "4", "5", "6", "8", "0", "7" };

            List<List<string>> allLists = new List<List<string>> { list1, list2};


            CountPivotFields(allLists);

        }
    
    private static int CountPivotFields(List<List<string>> fieldValues)
    {
        int count = 0;
        List<string> a = new List<string>();
        foreach (var rvals in fieldValues)
        {
            if (!a.Any())
            {
                count += rvals.Distinct().Count();
                a = rvals;
            }
            else
            {
                a = rvals.Zip(a, (x, y) => x + y).ToList();
                count += a.Distinct().Count();
            }
        }

        return count;
    }
}

