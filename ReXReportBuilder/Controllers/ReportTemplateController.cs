using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Model;
using ReXReportBuilder.Repository;

namespace ReXReportBuilder.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportTemplatesController : ControllerBase
{
    private readonly RexReportTemplateRepository _repository;

    public ReportTemplatesController(RexReportTemplateRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var reportTemplate = _repository.GetReportTemplate(id);
        if (reportTemplate == null)
            return NotFound();
        return Ok(reportTemplate);
    }

    [HttpPost]
    public IActionResult Post([FromBody] RexReportTemplate reportTemplate)
    {
        _repository.CreateReportTemplate(reportTemplate);
        return CreatedAtAction(nameof(Get), new { id = reportTemplate.Id }, reportTemplate);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, [FromBody] RexReportTemplate reportTemplate)
    {
        if (id != reportTemplate.Id)
            return BadRequest();

        _repository.UpdateReportTemplate(reportTemplate);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repository.DeleteReportTemplate(id);
        return NoContent();
    }
}