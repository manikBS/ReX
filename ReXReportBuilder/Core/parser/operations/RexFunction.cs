using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.operations;

public abstract class RexFunction
{
    protected abstract bool ValidateInput();
    protected abstract TypedNode Evaluate();

    public TypedNode ValidateAndEvaluate()
    {
        ValidateInput();
        return Evaluate();
    }
}