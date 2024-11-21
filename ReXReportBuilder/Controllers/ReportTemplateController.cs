using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Model;
using ReXReportBuilder.Repository;
using System;
using System.Linq;

namespace ReXReportBuilder.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]  
    public class ReportTemplatesController : ControllerBase
    {
        private readonly RexReportTemplateRepository _repository;

        public ReportTemplatesController(RexReportTemplateRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)  // id is now a Guid
        {
            var userName = User?.Identity?.Name;

            if (userName == null)
            {
                return Unauthorized("User not authenticated.");
            }

            var reportTemplate = _repository.GetReportTemplate(id);
            if (reportTemplate == null)
                return NotFound();

            if (reportTemplate.CreatedBy != userName)
                return Forbid(); 

            return Ok(reportTemplate); 
        }

        [HttpPost]
        public IActionResult Post([FromBody] RexReportTemplate reportTemplate)
        {
            if (reportTemplate == null)
                return BadRequest("Invalid report template.");

            var userName = User?.Identity?.Name;
            if (userName == null)
            {
                return Unauthorized("User not authenticated.");
            }
            reportTemplate.CreatedBy = userName;
            reportTemplate.CreatedOn = DateTime.Now;
            
            _repository.CreateReportTemplate(reportTemplate);
            return CreatedAtAction(nameof(Get), new { id = reportTemplate.Id }, reportTemplate);
        }

        [HttpPut("{id}")]
        public IActionResult Put(Guid id, [FromBody] RexReportTemplate reportTemplate)
        {
            if (id != reportTemplate.Id)
                return BadRequest("Report template ID mismatch."); 

            var userName = User?.Identity?.Name;

            if (userName == null)
            {
                return Unauthorized("User not authenticated.");
            }

            var existingTemplate = _repository.GetReportTemplate(id);
            if (existingTemplate == null)
                return NotFound(); 

            if (existingTemplate.CreatedBy != userName)
                return Forbid(); 

            reportTemplate.CreatedBy = existingTemplate.CreatedBy;  
            reportTemplate.CreatedOn = existingTemplate.CreatedOn;
            _repository.UpdateReportTemplate(reportTemplate);

            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)  
        {
            var userName = User?.Identity?.Name;

            if (userName == null)
            {
                return Unauthorized("User not authenticated.");
            }

            var reportTemplate = _repository.GetReportTemplate(id);
            if (reportTemplate == null)
                return NotFound(); 

            if (reportTemplate.CreatedBy != userName)
                return Forbid(); 

            _repository.DeleteReportTemplate(id);
            return NoContent(); 
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var userName = User?.Identity?.Name;

            if (userName == null)
            {
                return Unauthorized("User not authenticated.");
            }

            var reportTemplates = _repository.GetAllReportTemplates()
                .Where(rt => rt.CreatedBy == userName); 
            return Ok(reportTemplates); 
        }
    }
}
