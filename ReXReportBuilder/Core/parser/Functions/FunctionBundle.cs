using System.Reflection;

namespace ReXReportBuilder.Core.parser.Functions;

public class FunctionBundle
{
    private static FunctionBundle? _functionBundle;
    private Dictionary<string, RexFunction> _rexFunctionsCache;

    private FunctionBundle()
    {
        _rexFunctionsCache = new Dictionary<string, RexFunction>();
        var assembly = Assembly.GetExecutingAssembly();
        var types = assembly.GetTypes();
        
        foreach (var type in types)
        {
            if (type.GetCustomAttribute<RexFunctionAttribute>() == null) continue;
            var rexFunctionInstance = (RexFunction)Activator.CreateInstance(type)!;
            _rexFunctionsCache.Add(rexFunctionInstance.FuncName, rexFunctionInstance);
            Console.WriteLine($"Registered ReX function with id: {rexFunctionInstance.FuncId} of type: {type.Name}");
        }
    }

    public static FunctionBundle Instance()
    {
        return _functionBundle ??= new FunctionBundle();
    }
    
    public RexFunction GetFunction(string funcName)
    {
        if(!_rexFunctionsCache.ContainsKey(funcName))
            throw new Exception(funcName + " not registered in ReX.");
        return _rexFunctionsCache[funcName];
    }
}