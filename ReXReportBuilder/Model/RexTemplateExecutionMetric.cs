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

    public string Status { get; set; } 
    
    public string TriggeredBy { get; set; } 

    public byte[]? Logs { get; set; }  

    public byte[]? GeneratedReport { get; set; } 

}
