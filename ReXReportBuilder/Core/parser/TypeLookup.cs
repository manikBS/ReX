using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser;

public static class TypeLookup
{
    public static Type ResolveType(List<TypedNode> typedNodes)
    {
        if (typedNodes.Any(t => t.DType == typeof(string)))
            return typeof(string);
        
        return typedNodes.Any(t => t.DType == typeof(double)) 
            ? typeof(double) 
            : typeof(int);
    }
}