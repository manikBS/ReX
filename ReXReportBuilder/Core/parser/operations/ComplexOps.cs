using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.operations;

public abstract class ComplexOps: IStdOps
{
    public static TypedNode Sum(IEnumerable<TypedNode> typedNodes)
    {
        if(typedNodes.Any(tn => tn.DType==typeof(string)))
            throw new NotSupportedException("String Not Supported for Sum Operation");
        
        var sum = typedNodes.Sum(tn => tn.ToDouble().Sum());
        return new TypedNode(typeof(double), new List<object>{sum});
    }
    
    public static TypedNode Avg(IEnumerable<TypedNode> typedNodes)
    {
        if(typedNodes.Any(tn => tn.DType==typeof(string)))
            throw new NotSupportedException("String Not Supported for Average Operation");
        
        var avg = typedNodes.Average(tn => tn.ToDouble().Average());
        return new TypedNode(typeof(double), new List<object>{avg});
    }
    
    public static TypedNode Concat(IEnumerable<TypedNode> typedNodes)
    {
        if(!typedNodes.Any(tn => tn.DType==typeof(string)))
            throw new NotSupportedException("Only String Supported for Concat Operation");

        var concatStr = string.Join("", 
            typedNodes.Select(tn => string.Join("", tn.ToStringList())).ToList());
        return new TypedNode(typeof(double), new List<object>{concatStr});
    }
}