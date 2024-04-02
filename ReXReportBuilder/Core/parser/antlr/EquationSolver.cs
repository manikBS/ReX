using Antlr4.Runtime;

namespace ReXReportBuilder.Core.parser.antlr;

public class EquationSolver
{
    public static void Main(string[] args)
    {
        const string eq = "(SUM(SUM(300, 2, 3)/10, 2, 3) + 2)/AVG(2,3,4)";
        var st = new AntlrInputStream(eq);
        var lexer = new EquationLexer(st);

        var tokenStream = new CommonTokenStream(lexer);
        var p = new EquationParser(tokenStream);
        var result = new EquationVisitor().VisitCalc(p.calc());
        Console.WriteLine(result);
    }
}