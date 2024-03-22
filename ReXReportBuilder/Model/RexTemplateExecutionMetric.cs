namespace ReXReportBuilder.Model;

public class RexTemplateExecutionMetric {
    public int Id { get; set; }
    public int ReportTemplateId { get; set; }
    public long ExecutionTime { get; set; }
    public DateTime ExecutionDate { get; set; }

    // Constructors
    public RexTemplateExecutionMetric()
    {
    }

    public RexTemplateExecutionMetric(int reportTemplateId, long executionTime, DateTime executionDate)
    {
        ReportTemplateId = reportTemplateId;
        ExecutionTime = executionTime;
        ExecutionDate = executionDate;
    }

    // ToString() method
    public override string ToString()
    {
        return $"ReportMetric{{Id={Id}, ReportTemplateId={ReportTemplateId}, ExecutionTime={ExecutionTime}, ExecutionDate={ExecutionDate}}}";
    }
}
