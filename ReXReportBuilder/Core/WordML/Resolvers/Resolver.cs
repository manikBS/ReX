namespace ReXReportBuilder.Core.WordML.Resolvers;

public abstract class Resolver<T>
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

    protected abstract void PreProcess();
   protected abstract void Resolve();

   public void PreProcessAndResolve()
   {
       PreProcess();
       Resolve();
   }
}