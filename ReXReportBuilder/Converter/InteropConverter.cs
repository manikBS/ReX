using Microsoft.Office.Interop.PowerPoint;
using Microsoft.Office.Core;

namespace ReXReportBuilder.Converter;

public class InteropConverter : IPdfConverterStrategy
{
    public MemoryStream ConvertPptxToPdf(Stream stream)
    {
        var pdfStream = new MemoryStream();
        var pptApp = new Application();

        try
        {
            var tempPptFile = Path.GetTempFileName();
            File.WriteAllBytes(tempPptFile, ReadFully(stream));
            // Open the PowerPoint presentation
            var presentation = pptApp.Presentations.Open(tempPptFile, MsoTriState.msoFalse, MsoTriState.msoFalse, MsoTriState.msoFalse);

            // Save as PDF
            var tempPdfFile = Path.GetTempFileName();
            presentation.ExportAsFixedFormat(tempPdfFile, PpFixedFormatType.ppFixedFormatTypePDF);
            
            using (var fileStream = File.OpenRead(tempPdfFile))
            {
                fileStream.CopyTo(pdfStream);
            }

            // Close the presentation
            presentation.Close();

            Console.WriteLine("Conversion completed successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error occurred: " + ex.Message);
        }
        finally
        {
            // Close PowerPoint application
            pptApp.Quit();
        }
        pdfStream.Position = 0;
        return pdfStream;
    }

    public MemoryStream ConvertDocxToPdf(Stream stream)
    {
        throw new NotImplementedException();
    }

    private byte[] ReadFully(Stream input)
    {
        using var ms = new MemoryStream();
        input.CopyTo(ms);
        return ms.ToArray();
    }
}