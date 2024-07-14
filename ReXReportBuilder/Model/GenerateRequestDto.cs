namespace ReXReportBuilder.Model;

public class GenerateRequestDto
{
    public IFormFile OfficeFile { get; set; }
    public IFormFile DataFile { get; set; }
    public bool IsPdfConversion { get; set; }
    public string OutputFileName { get; set; }
}