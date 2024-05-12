using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ReXReportBuilder.Core.WordML.Resolvers;

public class RunResolver: Resolver<Run, List<Run>>
{
    private readonly RexRun _rexRun;
    private readonly bool _isFlatResolution;
    public RunResolver(Run run, bool isFlatResolution, ExternalDataContext externalDataContext, ProcessingContext processingContext) 
        : base(run, externalDataContext, processingContext)
    {
        _isFlatResolution = isFlatResolution;
        if (IsAltRun(run))
            _rexRun = new AltRexRun(run, externalDataContext, processingContext);
        else
            _rexRun = new TextRexRun(run, externalDataContext, processingContext);
    }

    public override List<Run> Resolve()
    {
        return _isFlatResolution ? _rexRun.GenerateOoxmlFlat() : _rexRun.GenerateOoxml();
    }
    
    private bool IsAltRun(Run run)
    {
        return run.GetFirstChild<AlternateContent>() != null;
    }
}