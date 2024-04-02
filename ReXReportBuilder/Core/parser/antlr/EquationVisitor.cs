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
        return StdOps.Plus(left, 
            EquationLexer.PLUS == context.op.Type 
                ? right 
                : StdOps.Mul(new TypedNode(typeof(int), -1), right));
    }
    
    public override TypedNode VisitMulDivExpr(EquationParser.MulDivExprContext context)
    {
        var left = Visit(context.left);
        var right = Visit(context.right);
        return EquationLexer.STAR == context.op.Type 
            ? StdOps.Mul(left, right) 
            : StdOps.Div(left, right);
    }

    public override TypedNode VisitFunc(EquationParser.FuncContext context)
    {
        var func = context.function();
        var param = func.variables().variable().Select(Visit);
        return func.op.Text switch
        {
            "SUM" => StdOps.Sum(param),
            _ => throw new NotSupportedException(func.op.Text + " not supported")
        };
    }

    public override TypedNode VisitConstant(EquationParser.ConstantContext context)
    {
        if (context.INT() != null)
        {
            return new TypedNode(typeof(int), int.Parse(context.INT().GetText()));
        } 
        if (context.DOUBLE() != null)
        {
            return new TypedNode(typeof(double), double.Parse(context.DOUBLE().GetText()));
        }
        if (context.STRING() != null)
        {
            return new TypedNode(typeof(string), context.STRING().GetText());
        }

        throw new NotSupportedException("Constants have to be one of Int, Double, String");
    }

    public override TypedNode VisitRexPholder(EquationParser.RexPholderContext context)
    {
        if (PlaceholderParser.CheckValidParser(context.GetText())){


            var placeHolder = PlaceholderParser.TrimPlaceHolder(context.GetText());
            var result = _dataObj.SelectTokens(placeHolder.Split("$.")[1]).ToArray();
            if (result.Length == 1)
            {
                return result.First().Type switch
                {
                    JTokenType.Integer => new TypedNode(typeof(int), result.First().Value<int>()),
                    JTokenType.Float => new TypedNode(typeof(double), result.First().Value<double>()),
                    JTokenType.String => new TypedNode(typeof(string), result.First().ToString()),
                    _ => throw new ArgumentOutOfRangeException()
                };
            }
            else
            {
                return result.First().Type switch
                {
                    JTokenType.Integer => new TypedNode(typeof(List<int>),
                        result.Select(jt => jt.Value<int>()).ToList()),
                    JTokenType.Float => new TypedNode(typeof(List<double>),
                        result.Select(jt => jt.Value<double>()).ToList()),
                    JTokenType.String => new TypedNode(typeof(List<string>),
                        result.Select(jt => jt.ToString()).ToList()),
                    _ => throw new ArgumentOutOfRangeException()
                };
            }
        }
        throw new NotSupportedException(context.GetText() + " not a valid placeholder");
    }

    public override TypedNode VisitParen(EquationParser.ParenContext context)
    {
        return base.Visit(context.expr());
    }
}