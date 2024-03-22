namespace ReXReportBuilder.Converter;

public interface IPdfConverterStrategy
{
    MemoryStream ConvertPptxToPdf(Stream stream);
    MemoryStream ConvertDocxToPdf(Stream stream);
}