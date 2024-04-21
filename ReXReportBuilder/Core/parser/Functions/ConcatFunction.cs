using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.Functions;

[RexFunction]
public class ConcatFunction: RexFunction
{
    private const string Name = "CONCAT";

    public ConcatFunction() : base(Name)
    {
    }
    protected override void ValidateInput(List<TypedNode> inputParams)
    {
        if(inputParams.Count!=2)
            throw new NotSupportedException("CONCAT requires two parameters");
        
        if(inputParams.First().DType!=typeof(string))
            throw new NotSupportedException("Only String Supported for Concat Operation");
    }

    protected override TypedNode Evaluate(List<TypedNode> typedNodes)
    {
        var join = typedNodes.Skip(1).First().ToStringList().First();
        var concatStr = string.Join(join, typedNodes.First().ToStringList());
        return new TypedNode(typeof(string), new List<object>{concatStr});
    }
}