using Antlr4.Runtime;
using ReXReportBuilder.Core.parser.antlr;
using ReXReportBuilder.Core.parser.antlr.grammar;
using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser;

public class RexStatement
{
    private readonly EquationVisitor _equationVisitor;

    public RexStatement(string dataString)
    {
        _equationVisitor = new EquationVisitor(dataString);
    }

    public TypedNode Execute(string equation)
    {
        var equationInputStream = new AntlrInputStream(equation);
        var lexer = new EquationLexer(equationInputStream);

        var tokenStream = new CommonTokenStream(lexer);
        var p = new EquationParser(tokenStream);
        return _equationVisitor.VisitCalc(p.calc());
    }
}