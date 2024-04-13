using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.operations;

public class AvgFunction: RexFunction
{
    protected override void ValidateInput(List<TypedNode> inputParams)
    {
        if (inputParams.Count != 1)
            throw new NotSupportedException("AVG requires not more than one parameter");
        if(inputParams.First().DType==typeof(string))
            throw new NotSupportedException("String Not Supported for AVG Operation");
    }

    protected override TypedNode Evaluate(List<TypedNode> typedNodes)
    {
        var avg = typedNodes.First().ToDouble().Average();
        return new TypedNode(typeof(double), new List<object>{avg});
    }
}