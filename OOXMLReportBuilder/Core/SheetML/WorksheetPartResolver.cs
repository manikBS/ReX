using System.Reflection;
using System.Reflection.Emit;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Validation;

namespace Renderer.Logic.SpreadsheetML;

public class WorksheetPartResolver
{
    public void FindAndReplace(ref WorksheetPart worksheetPart, CustomXmlPart customXmlPart)
    {
        IEnumerable<ChildElementInfoAttribute> customAttributes = typeof(Worksheet).GetCustomAttributes<ChildElementInfoAttribute>();
        foreach (var att in customAttributes)
        {
            Console.WriteLine(att);
        }

        foreach (var sheetEle in worksheetPart.Worksheet.Elements())
        {
            switch (sheetEle)
            {
                case SheetData sheetData:
                    sheetData.Elements<Row>().Select<Row, IEnumerable<string>>(r => 
                        r.Elements<Cell>().Select<Cell, string>(c =>
                        {
                            if (c.DataType == CellValues.SharedString)
                            {
                                
                            }
                        }) );
                    break;
                default:
                    break;
            }
        }

        OpenXmlValidator openXmlValidator = new OpenXmlValidator();
        openXmlValidator.Validate(worksheetPart.Worksheet);

    }
}