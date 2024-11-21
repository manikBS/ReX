namespace ReXReportBuilder.Model;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class RexTemplateExecutionMetric
{
    [Key]
    public Guid Id { get; set; } 

    public Guid ReportTemplateId { get; set; }  // Foreign key to RexReportTemplate

    public DateTime ExecutionStartTime { get; set; }  // Execution start time
    public DateTime ExecutionEndTime { get; set; }  // Execution end time

    public byte[] Logs { get; set; }  // Logs stored as byte array (or BLOB)

    public byte[] GeneratedReport { get; set; } 


    // ToString() method
    public override string ToString()
    {
        return $"ReportMetric{{Id={Id}, ReportTemplateId={ReportTemplateId}, ExecutionTime={ExecutionTime}, ExecutionDate={ExecutionDate}}}";
    }
}
