using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.Functions;

public abstract class RexFunction
{
    private readonly string _funcName;
    private readonly string _funcId;

    protected RexFunction(string funcName)
    {
        _funcId = funcName + "_" + Guid.NewGuid();
        _funcName = funcName;
    }

    public string FuncName => _funcName;

    public string FuncId => _funcId;

    protected abstract void ValidateInput(List<TypedNode> typedNodes);
    protected abstract TypedNode Evaluate(List<TypedNode> typedNodes);

    public TypedNode ValidateAndEvaluate(List<TypedNode> typedNodes)
    {
        ValidateInput(typedNodes);
        return Evaluate(typedNodes);
    }
}