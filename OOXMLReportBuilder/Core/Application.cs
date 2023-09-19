using System.Collections;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using OOXMLReportBuilder.Core.SheetML;
using Renderer.Logic.SpreadsheetML;
using DocumentFormat.OpenXml.Validation;

namespace OOXMLReportBuilder.Core;

public class Application
{
    private readonly ExternalDataContext _externalDataContext;
    private readonly OpenXmlPackage _openXmlPackage;

    public Application(ExternalDataContext externalDataContext, OpenXmlPackage openXmlPackage)
    {
        _externalDataContext = externalDataContext;
        _openXmlPackage = openXmlPackage;
    }

    public OpenXmlPackage a()
    {
        SpreadsheetDocument spreadsheetDocument = (SpreadsheetDocument)_openXmlPackage;
        WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
        
        WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();

        WorksheetPartResolver worksheetPartResolver = new WorksheetPartResolver();
        worksheetPartResolver.FindAndReplace(ref worksheetPart, _externalDataContext, spreadsheetDocument);
        
        
        OpenXmlValidator validator = new OpenXmlValidator();
        validator.Validate(spreadsheetDocument);
        
        return spreadsheetDocument;
    }
    
}
