using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ReXReportBuilder.Core.SheetML;

public class PivotTableResolver : MSObjectResolver<SpreadsheetDocument>
{
    public void Resolve(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext,
        ProcessingContext processingContext)
    {
        foreach (var worksheetPart in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            foreach (var pivotTablePart in worksheetPart.Item2.PivotTableParts)
            {
                var cacheSource = pivotTablePart.PivotTableCacheDefinitionPart?.PivotCacheDefinition.CacheSource;

                if (cacheSource?.Type == SourceValues.Worksheet)
                {
                    var worksheetSource = cacheSource.WorksheetSource!;

                    worksheetSource.Reference = new StringValue(processingContext.ModifyRange(
                        worksheetSource.Sheet.Value, 
                        worksheetSource.Reference.Value));
                }
            }
        }
    }
}