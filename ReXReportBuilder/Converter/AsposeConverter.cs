using Aspose.Slides;
using Aspose.Slides.Export;

namespace ReXReportBuilder.Converter;

public class AsposeConverter : IPdfConverterStrategy
{
    public MemoryStream ConvertPptxToPdf(Stream stream)
    {
        using var presentation = new Presentation(stream);
        var pdfStream = new MemoryStream();
        presentation.Save(pdfStream, SaveFormat.Pdf);
        pdfStream.Position = 0;
        return pdfStream;
    }

    public MemoryStream ConvertDocxToPdf(Stream stream)
    {
        throw new NotImplementedException();
    }
}