using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Model.Request;

namespace ReXReportBuilder.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportHandlingController : ControllerBase
    {
        [HttpPost]
        [Route("uploadfile")]
        internal async Task<ActionResult> UploadTemplateToDB([FromForm] ReportManagementRequest reportManagementRequest)
        {
            try
            {
                await Task.Delay(1000);
                return new OkObjectResult(true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
