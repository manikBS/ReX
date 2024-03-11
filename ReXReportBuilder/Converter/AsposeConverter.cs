using Aspose.Slides;
using Aspose.Slides.Export;

namespace ReXReportBuilder.Converter;

public class AsposeConverter
{
    public static MemoryStream ConvertPptToPdf(Stream stream)
    {
        using var presentation = new Presentation(stream);
        var pdfStream = new MemoryStream();
        presentation.Save(pdfStream, SaveFormat.Pdf);
        pdfStream.Position = 0;
        return pdfStream;
    }
}