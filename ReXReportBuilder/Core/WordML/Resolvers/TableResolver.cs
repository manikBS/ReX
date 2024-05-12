using DocumentFormat.OpenXml.Packaging;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class TableResolver: Resolver<Table, Table>
{
    private readonly RexTable _rexTable;

    public TableResolver(Table resolutionObject, ExternalDataContext externalDataContext, ProcessingContext processingContext) : base(resolutionObject, externalDataContext, processingContext)
    {
        _rexTable = new RexTable(resolutionObject, externalDataContext, processingContext);
    }

    public override Table Resolve()
    {
        return _rexTable.GenerateOoxml();
    }
} 