namespace ReXReportBuilder.Model.Request
{
    public class ReportGenerateRequest
    {
        public IFormFile? OfficeTemplateFile { get; set; }
        public IFormFile? DataFile { get; set; }
        public string? NewReportFileName { get; set; }
        public string? UserId { get; set; }
    }
}
