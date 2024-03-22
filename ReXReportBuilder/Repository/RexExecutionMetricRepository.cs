using ReXReportBuilder.Config;
using ReXReportBuilder.Model;

namespace ReXReportBuilder.Repository;

public class RexExecutionMetricRepository
{
    private readonly RexDbContext _context;

    public RexExecutionMetricRepository(RexDbContext context)
    {
        _context = context;
    }

    // Create
    public void CreateReportMetric(RexTemplateExecutionMetric reportMetric)
    {
        _context.RexTemplateExecutionMetric.Add(reportMetric);
        _context.SaveChanges();
    }

    // Read
    public RexTemplateExecutionMetric GetReportMetric(int id)
    {
        return _context.RexTemplateExecutionMetric.FirstOrDefault(rm => rm.Id == id);
    }

    // Update
    public void UpdateReportMetric(RexTemplateExecutionMetric executionMetric)
    {
        var existingReportMetric = _context.RexTemplateExecutionMetric.Find(executionMetric.Id);
        if (existingReportMetric != null)
        {
            existingReportMetric.ReportTemplateId = executionMetric.ReportTemplateId;
            existingReportMetric.ExecutionTime = executionMetric.ExecutionTime;
            existingReportMetric.ExecutionDate = executionMetric.ExecutionDate;

            _context.SaveChanges();
        }
    }

    // Delete
    public void DeleteReportMetric(int id)
    {
        var reportMetric = _context.RexTemplateExecutionMetric.Find(id);
        if (reportMetric != null)
        {
            _context.RexTemplateExecutionMetric.Remove(reportMetric);
            _context.SaveChanges();
        }
    }
}