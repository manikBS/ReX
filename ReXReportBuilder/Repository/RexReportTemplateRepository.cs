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

    // Create
    public void CreateReportTemplate(RexReportTemplate reportTemplate)
    {
        reportTemplate.LastModified = DateTime.Now;
        _context.RexReportTemplate.Add(reportTemplate);
        _context.SaveChanges();
    }

    // Read
    public RexReportTemplate? GetReportTemplate(int id)
    {
        return _context.RexReportTemplate.FirstOrDefault(rt => rt.Id == id);
    }

    // Update
    public void UpdateReportTemplate(RexReportTemplate reportTemplate)
    {
        var existingReportTemplate = _context.RexReportTemplate.Find(reportTemplate.Id);
        if (existingReportTemplate != null)
        {
            existingReportTemplate.Name = reportTemplate.Name;
            existingReportTemplate.Content = reportTemplate.Content;
            existingReportTemplate.Type = reportTemplate.Type;
            existingReportTemplate.Owner = reportTemplate.Owner;
            existingReportTemplate.LastModified = DateTime.Now;

            _context.SaveChanges();
        }
    }

    // Delete
    public void DeleteReportTemplate(int id)
    {
        var reportTemplate = _context.RexReportTemplate.Find(id);
        if (reportTemplate != null)
        {
            _context.RexReportTemplate.Remove(reportTemplate);
            _context.SaveChanges();
        }
    }
}