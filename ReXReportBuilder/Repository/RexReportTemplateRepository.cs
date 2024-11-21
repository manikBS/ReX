using ReXReportBuilder.Config;
using ReXReportBuilder.Model;

namespace ReXReportBuilder.Repository;

public class RexReportTemplateRepository
{
    private readonly RexDbContext _context;

    public RexReportTemplateRepository(RexDbContext context)
    {
        _context = context;
    }

    public void CreateReportTemplate(RexReportTemplate reportTemplate)
    {
        reportTemplate.LastModifiedOn = DateTime.Now.ToUniversalTime();
        reportTemplate.CreatedOn = DateTime.Now.ToUniversalTime();
        _context.RexReportTemplate.Add(reportTemplate);
        _context.SaveChanges();
    }

    public RexReportTemplate? GetReportTemplate(Guid id)
    {
        return _context.RexReportTemplate.FirstOrDefault(rt => rt.Id == id);
    }

    public IQueryable<RexReportTemplate> GetAllReportTemplates()
    {
        return _context.RexReportTemplate.AsQueryable();
    }

    public void UpdateReportTemplate(RexReportTemplate reportTemplate)
    {
        var existingReportTemplate = _context.RexReportTemplate.Find(reportTemplate.Id);
        if (existingReportTemplate != null)
        {
            existingReportTemplate.Name = reportTemplate.Name;
            existingReportTemplate.Content = reportTemplate.Content;
            existingReportTemplate.ContentType = reportTemplate.ContentType;
            existingReportTemplate.CreatedBy = reportTemplate.CreatedBy;
            existingReportTemplate.LastModifiedOn = DateTime.Now;

            _context.SaveChanges();
        }
    }

    public void DeleteReportTemplate(Guid id)
    {
        var reportTemplate = _context.RexReportTemplate.Find(id);
        if (reportTemplate != null)
        {
            _context.RexReportTemplate.Remove(reportTemplate);
            _context.SaveChanges();
        }
    }
}