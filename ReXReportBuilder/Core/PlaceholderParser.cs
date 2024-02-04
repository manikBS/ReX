using System;
using System.Text.RegularExpressions;

namespace ReXReportBuilder.Core;
public class PlaceholderParser
{
    internal static bool CheckValidParser(string valToReplace)
    {
        return valToReplace.StartsWith("<") && valToReplace.EndsWith(">");
    }

    internal static string TrimPlaceHolder(string placeHolder)
    {
        return Regex.Replace(placeHolder, @"[<>]", "");
    }
    
    public static IEnumerable<string> GetRexDataToReplace(string valToReplace, ExternalDataContext externalDataContext, Func<object, string> format)
    {
        if (CheckValidParser(valToReplace))
        {
            var reference = externalDataContext.GetReferenceData(valToReplace);
            if (reference.PlaceHolderType.Equals(Constants.ReXSingleValue, StringComparison.CurrentCultureIgnoreCase))
            {
                return new List<string> { format(reference.Value) };
            }
            if (reference.PlaceHolderType.Equals(Constants.ReXColumn, StringComparison.CurrentCultureIgnoreCase))
            {
                return ((List<string>)reference.Value).Select(s=>format(s)).ToList();
            }
        }
        else
        {
            return new List<string> { format(valToReplace) };
        }

        return new List<string>();
    }
}

