using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ReXReportBuilder.Core.Utils;

public static class DocumentUtils
{
    public static Document? GetMainDocument(WordprocessingDocument wordProcessingDocument)
    {
        return wordProcessingDocument.MainDocumentPart?.Document;
    }
}