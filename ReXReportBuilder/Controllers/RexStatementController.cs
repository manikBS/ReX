using Antlr4.Runtime;
using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Core.parser.antlr;
using ReXReportBuilder.Core.parser.antlr.grammar;
using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Controllers;

[Route("statement/[controller]")]
[ApiController]
public class RexStatementController
{
    private readonly ILogger<RexStatementController> _logger;
    
    public RexStatementController(ILogger<RexStatementController> logger)
    {
        _logger = logger;
    }

    [HttpPost("exec/{equation}")]
    public object Post(string equation, IFormFile dataFile)
    {
        using var dataStream = dataFile.OpenReadStream();
        var dataString = new StreamReader(dataStream).ReadToEnd();
        var st = new AntlrInputStream(equation);
        var lexer = new EquationLexer(st);

        var tokenStream = new CommonTokenStream(lexer);
        var p = new EquationParser(tokenStream);

        return new EquationVisitor(dataString).VisitCalc(p.calc()).NodeValue;
    }
}