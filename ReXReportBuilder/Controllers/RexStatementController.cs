using Antlr4.Runtime;
using Microsoft.AspNetCore.Mvc;
using ReXReportBuilder.Core.parser;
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
        var rexStatement = new RexStatement(dataString);
        return rexStatement.Execute(equation).Values;
    }
}