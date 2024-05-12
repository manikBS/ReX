namespace ReXReportBuilder.Core.WordML.Resolvers;

public abstract class Resolver<T, TR>
{
    protected T ResolutionObject;
    protected ExternalDataContext ExternalDataContext;
    protected ProcessingContext ProcessingContext;

    protected Resolver(T resolutionObject, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        ExternalDataContext = externalDataContext;
        ProcessingContext = processingContext;
        ResolutionObject = resolutionObject;
    }
    
    public abstract TR Resolve();
}