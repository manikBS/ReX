using Microsoft.EntityFrameworkCore;
using ReXReportBuilder.Model;

namespace ReXReportBuilder.Config;

public class RexDbContext : DbContext
{
    public RexDbContext(DbContextOptions<RexDbContext> options) : base(options)
    {
    }

    public DbSet<RexReportTemplate> RexReportTemplate { get; set; }
    public DbSet<RexTemplateExecutionMetric> RexTemplateExecutionMetric { get; set; }
}