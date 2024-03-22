namespace ReXReportBuilder.Model;

public class RexReportTemplate
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Content { get; set; }
    public string Type { get; set; }
    public string Owner { get; set; }
    public DateTime LastModified { get; set; }
}