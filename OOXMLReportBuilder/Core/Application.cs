using Renderer.Logic.SpreadsheetML;

namespace OOXMLReportBuilder.Core;

public class Application
{
    string filePath = "C:\\Users\\somay\\OneDrive\\Documents\\Excel add-in bcf28bc8-4b79-4ab8-b929-95f3218a6f18.xlsx";

    public void a()
    {
        using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(filePath, true))
        {
            // Get the workbook part of the document.
            WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;

            // Get the first worksheet.
            WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();
            Worksheet worksheet = worksheetPart.Worksheet;

            // Get the shared string table if it exists.
            /*SharedStringTablePart sharedStringTablePart = workbookPart.SharedStringTablePart;
        
            SharedStringPartResolver sharedStringPartResolver = new SharedStringPartResolver();
            sharedStringPartResolver.FindAndReplace(ref sharedStringTablePart, null);*/

            WorksheetPartResolver worksheetPartResolver = new WorksheetPartResolver();
            worksheetPartResolver.FindAndReplace(ref worksheetPart, null);
    
    
            var a = 454678;
        }
    }
    
}