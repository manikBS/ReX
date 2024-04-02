using Antlr4.Runtime;
using Antlr4.Runtime.Tree;

namespace ReXReportBuilder.Core.parser.antlr;

public class EquationVisitor: EquationParserBaseVisitor<int>
{
    public override int VisitAddSubExpr(EquationParser.AddSubExprContext context)
    {
        var left = Visit(context.left);
        var right = Visit(context.right);
        if (EquationLexer.PLUS == context.op.Type) return left + right;
        return left - right;
    }
    
    public override int VisitMulDivExpr(EquationParser.MulDivExprContext context)
    {
        var left = Visit(context.left);
        var right = Visit(context.right);
        if (EquationLexer.STAR == context.op.Type) return left * right;
        return left / right;
    }

    public override int VisitFunc(EquationParser.FuncContext context)
    {
        var func = context.function();
        var param = func.variables().variable().Select(Visit);
        return func.op.Text switch
        {
            "SUM" => param.Sum(),
            "MAX" => param.Max(),
            "AVG" => (int)param.Average(),
            _ => 0
        };
    }

    public override int VisitConstant(EquationParser.ConstantContext context)
    {
        if (context.INT() != null)
        {
            return int.Parse(context.INT().GetText());
        }

        return 0;
    }

    public override int VisitParen(EquationParser.ParenContext context)
    {
        return base.Visit(context.expr());
    }
}