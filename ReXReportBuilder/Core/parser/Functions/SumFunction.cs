                         using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.Functions;

[RexFunction]
public class SumFunction: RexFunction
{
    private const string Name = "SUM";

    public SumFunction() : base(Name)
    {
    }
    protected override void ValidateInput(List<TypedNode> inputParams)
    {
        if (inputParams.Count != 1)
            throw new NotSupportedException("SUM requires not more than one parameter");
        if(inputParams.First().DType==typeof(string))
            throw new NotSupportedException("String Not Supported for Sum Operation");
    }

    protected override TypedNode Evaluate(List<TypedNode> typedNodes)
    {
        var sum = typedNodes.First().ToDouble().Sum();
        return new TypedNode(typeof(double), new List<object>{sum});
    }
}