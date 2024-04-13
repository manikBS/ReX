using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.operations;

public abstract class RexFunction
{
    protected abstract void ValidateInput(List<TypedNode> typedNodes);
    protected abstract TypedNode Evaluate(List<TypedNode> typedNodes);

    public TypedNode ValidateAndEvaluate(List<TypedNode> typedNodes)
    {
        ValidateInput(typedNodes);
        return Evaluate(typedNodes);
    }
}