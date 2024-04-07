using System.Text.RegularExpressions;

namespace ReXReportBuilder.Core.parser;
public abstract class PlaceholderParser
{
    //private const string PlaceholderPattern = @"<\$((\.[a-zA-Z0-9_\-]+)|(\[['""][a-zA-Z0-9_\-]+['""]\])|(\[[0-9\*]+\]))+>";
    private const string PlaceholderPattern = @"<.*>";
    
    internal static bool CheckValidParser(string valToReplace)
    {
        return valToReplace.StartsWith("<") && valToReplace.EndsWith(">");
    }
    
    /*
     * internal static bool CheckValidParser(string valToReplace)
    {
        var regex = new Regex(PlaceholderPattern);
        return regex.Matches(valToReplace).Count>0;
    }
     */
    
    internal static MatchCollection GetPatternMatches(string valToReplace)
    {
        var regex = new Regex(PlaceholderPattern);
        return regex.Matches(valToReplace);
    }
    
    internal static IEnumerable<string> SplitStringByPattern(string valToReplace)
    {
        var matches = Regex.Matches(valToReplace, PlaceholderPattern);

        // Extract segments based on the pattern matches
        var segments = new List<string>();
        var currentIndex = 0;
        foreach (Match match in matches)
        {
            if (match.Index > currentIndex)
            {
                segments.Add(valToReplace.Substring(currentIndex, match.Index - currentIndex));
            }
            segments.Add(match.Value);
            currentIndex = match.Index + match.Length;
        }
        if (currentIndex < valToReplace.Length)
        {
            segments.Add(valToReplace[currentIndex..]);
        }

        return segments;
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

