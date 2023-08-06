using System;
using System.Text.RegularExpressions;

namespace OOXMLReportBuilder.Core;
public class PlaceholderParser
{
    public PlaceholderParser()
    {

    }

    internal static bool CheckValidParser(string valToreplace)
    {
        return valToreplace.StartsWith("<") && valToreplace.EndsWith(">");
    }

    internal static string TrimPlaceHolder(string placeHolder)
    {
        return Regex.Replace(placeHolder, @"[<>]", "");
    }
}

