namespace ReXReportBuilder.Core.parser.operations;

public class FunctionBundle
{
    private static FunctionBundle? _functionBundle = null;
    public Dictionary<string, RexFunction> RexFunctions;

    private FunctionBundle()
    {
        RexFunctions = new Dictionary<string, RexFunction>
        {
            { "SUM", new SumFunction() },
            { "AVG", new AvgFunction() },
            { "CONCAT", new ConcatFunction() }
        };
    }

    public static FunctionBundle Instance()
    {
        return _functionBundle ??= new FunctionBundle();
    }
    
    public RexFunction GetFunction(string funcName)
    {
        if(!RexFunctions.ContainsKey(funcName))
            throw new Exception(funcName + " not registered in ReX.");
        return RexFunctions[funcName];
    }
}