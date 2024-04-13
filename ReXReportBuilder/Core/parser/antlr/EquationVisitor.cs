using Newtonsoft.Json.Linq;
using ReXReportBuilder.Core.parser.antlr.grammar;
using ReXReportBuilder.Core.parser.antlr.Tree;
using ReXReportBuilder.Core.parser.operations;

namespace ReXReportBuilder.Core.parser.antlr;

public class EquationVisitor: EquationParserBaseVisitor<TypedNode>
{
    private JObject _dataObj;
    public EquationVisitor(string data)
    {
        _dataObj = JObject.Parse(data);
    }

    public override TypedNode VisitAddSubExpr(EquationParser.AddSubExprContext context)
    {
        var left = Visit(context.left);
        var right = Visit(context.right);
        right = EquationLexer.PLUS == context.op.Type ? right : right.Mul(new TypedNode(typeof(int), new List<object>{-1}));
        return left.Plus(right);
    }
    
    public override TypedNode VisitMulDivExpr(EquationParser.MulDivExprContext context)
    {
        var left = Visit(context.left);
        var right = Visit(context.right);
        return EquationLexer.STAR == context.op.Type ? left.Mul(right) : left.Div(right);
    }

    public override TypedNode VisitFunc(EquationParser.FuncContext context)
    {
        var func = context.function();
        var param = func.variables().variable().Select(Visit);
        return func.op.Text switch
        {
            "SUM" => ComplexOps.Sum(param),
            "AVG" => ComplexOps.Avg(param),
            "CONCAT" => ComplexOps.Concat(param),
            _ => throw new NotSupportedException(func.op.Text + " not supported")
        };
    }

    public override TypedNode VisitArray(EquationParser.ArrayContext context)
    {
        var typedNodes = context.variables().variable().Select(Visit).ToList();
        var type = TypeLookup.ResolveType(typedNodes);
        return new TypedNode(type, typedNodes.SelectMany(tn => tn.ToType(type)).ToList());
    }

    public override TypedNode VisitConstant(EquationParser.ConstantContext context)
    {
        if (context.INT() != null)
        {
            return new TypedNode(typeof(int), new List<object>{int.Parse(context.INT().GetText())});
        } 
        if (context.DOUBLE() != null)
        {
            return new TypedNode(typeof(double), new List<object>{double.Parse(context.DOUBLE().GetText())});
        }
        if (context.STRING() != null)
        {
            return new TypedNode(typeof(string), new List<object>{context.STRING().GetText()});
        }

        throw new NotSupportedException("Constants have to be one of Int, Double, String");
    }

    public override TypedNode VisitRexPholder(EquationParser.RexPholderContext context)
    {
        var placeHolder = PlaceholderParser.TrimPlaceHolder(context.GetText());
        var result = _dataObj.SelectTokens(placeHolder.Split("$.")[1]).ToArray();
        if (result.Length == 1)
        {
            return result.First().Type switch
            {
                JTokenType.Integer => new TypedNode(typeof(int), new List<object>(){result.First().Value<int>()}),
                JTokenType.Float => new TypedNode(typeof(double), new List<object>(){result.First().Value<double>()}),
                JTokenType.String => new TypedNode(typeof(string), new List<object>(){result.First().ToString()}),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        return result.First().Type switch
        {
            JTokenType.Integer => new TypedNode(typeof(int),
                result.Select(jt => (object)jt.Value<int>()).ToList()),
            JTokenType.Float => new TypedNode(typeof(double),
                result.Select(jt => (object)jt.Value<double>()).ToList()),
            JTokenType.String => new TypedNode(typeof(string),
                result.Select(jt => (object)jt.ToString()).ToList()),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public override TypedNode VisitParen(EquationParser.ParenContext context)
    {
        return base.Visit(context.expr());
    }
    
    
}