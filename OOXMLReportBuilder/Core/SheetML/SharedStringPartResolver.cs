using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Renderer.Logic.SpreadsheetML;

public class SharedStringPartResolver
{
    public void FindAndReplace(ref SharedStringTablePart sharedStringTablePart, CustomXmlPart customXmlPart)
    {
        foreach(SharedStringItem si in sharedStringTablePart.SharedStringTable.Elements<SharedStringItem>())
        {
            string innerText = si.Text.Text;
            innerText = Regex.Replace(innerText, @"(?:&lt;|<)((?:(?:[\w\[\]]+)\.)+(?:[\w\[\]]+))(?:&gt;|>)", match => GetValueFromDataSource("gcff"));
            si.Text = new Text(innerText);
        }
        sharedStringTablePart.SharedStringTable.Save();
    }

    private string GetValueFromDataSource(string placeHolder)
    {
        return "AAAA";
    }

    public void Next()
    {
        throw new NotImplementedException();
    }

    public void TakeCareOfEffectedParts()
    {
        throw new NotImplementedException();
    }
}