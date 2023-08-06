using System.Collections;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using OOXMLReportBuilder.Core.SheetML;
using Renderer.Logic.SpreadsheetML;
using DocumentFormat.OpenXml.Validation;

namespace OOXMLReportBuilder.Core;

public class Application
{
    string filePath = "C:\\Users\\somay\\OneDrive\\Desktop\\ExcelTest12.xlsx";
    private readonly ExternalDataContext _externalDataContext;

    public Application(ExternalDataContext externalDataContext)
    {
        _externalDataContext = externalDataContext;
    }

    public void a()
    {
        using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(filePath, true))
        {
            // Get the workbook part of the document.
            WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;

            // Get the first worksheet.
            WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();

            WorksheetPartResolver worksheetPartResolver = new WorksheetPartResolver();
            worksheetPartResolver.FindAndReplace(ref worksheetPart, _externalDataContext, spreadsheetDocument);
            
            
            OpenXmlValidator validator = new OpenXmlValidator();
            var a = validator.Validate(spreadsheetDocument);

            var asdfg = 454678;
        }
    }
    
}
