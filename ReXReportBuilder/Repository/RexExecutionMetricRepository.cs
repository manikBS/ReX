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
        executionMetric.Id = Guid.NewGuid();  // Manually generate GUID for the execution metric
        _context.RexTemplateExecutionMetric.Add(executionMetric);
        _context.SaveChanges();
    }

    public RexTemplateExecutionMetric? GetExecutionMetric(Guid id)
    {
        return _context.RexTemplateExecutionMetric.FirstOrDefault(em => em.Id == id);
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