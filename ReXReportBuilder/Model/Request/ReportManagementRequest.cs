namespace ReXReportBuilder.Model.Request
{
    internal class ReportManagementRequest
    {
        IFormFile ReportTemplateInExcel { get; set; }
        string UserId { get; set; }

        //It'll be empty if it needs to be created
        string Id { get; set; }

    }
}
