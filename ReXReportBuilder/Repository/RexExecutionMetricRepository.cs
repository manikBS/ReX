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

    public void CreateExecutionMetric(RexTemplateExecutionMetric executionMetric)
    {
        _context.RexTemplateExecutionMetric.Add(executionMetric);
        _context.SaveChanges();
    }

    public void UpdateExecutionMetric(RexTemplateExecutionMetric executionMetric)
    {
        var existingMetric = _context.RexTemplateExecutionMetric.Find(executionMetric.Id);

        if (existingMetric == null)
        {
            throw new KeyNotFoundException("Execution metric not found.");
        }

        // Update properties
        existingMetric.ExecutionEndTime = DateTime.UtcNow;
        existingMetric.Status = executionMetric.Status;
        existingMetric.Logs = executionMetric.Logs;
        existingMetric.GeneratedReport = executionMetric.GeneratedReport;

        _context.RexTemplateExecutionMetric.Update(existingMetric);
        _context.SaveChanges();
    }

    public RexTemplateExecutionMetric? GetExecutionMetric(Guid id)
    {
        return _context.RexTemplateExecutionMetric.FirstOrDefault(em => em.Id == id);
    }

    public IQueryable<RexTemplateExecutionMetric> GetAllExecutionMetrics()
    {
        return _context.RexTemplateExecutionMetric.AsQueryable();
    }

    public void DeleteExecutionMetric(Guid id)
    {
        var reportMetric = _context.RexTemplateExecutionMetric.Find(id);
        if (reportMetric != null)
        {
            _context.RexTemplateExecutionMetric.Remove(reportMetric);
            _context.SaveChanges();
        }
    }
}