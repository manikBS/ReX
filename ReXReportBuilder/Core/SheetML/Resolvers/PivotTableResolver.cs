using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ReXReportBuilder.Core.parser;
using ReXReportBuilder.Core.Utils;

namespace ReXReportBuilder.Core.SheetML.Resolvers;

public class PivotTableResolver : IMsObjectResolver<SpreadsheetDocument>
{
    public void Resolve(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext,
        IOfficeProcessingContext processingContext)
    {
        var context = (ProcessingContext)processingContext;
        var updatedPivotTableDef = new HashSet<string>();
        foreach (var (sheetName, worksheetPart) in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            foreach (var pivotTablePart in worksheetPart.PivotTableParts)
            {
                var pivotTableCacheDefPart = pivotTablePart.PivotTableCacheDefinitionPart;
                if (!updatedPivotTableDef.Contains(pivotTableCacheDefPart?.Uri.ToString()!))
                {
                    var cacheDefinition = pivotTableCacheDefPart?.PivotCacheDefinition;
                    if (cacheDefinition.CacheSource?.Type != null &&
                        cacheDefinition.CacheSource?.Type == SourceValues.Worksheet)
                    {
                        var worksheetSource = cacheDefinition.CacheSource.WorksheetSource!;
                        worksheetSource.Reference = new StringValue(context.ModifyRange(
                            worksheetSource.Sheet.Value, worksheetSource.Reference.Value));
                    }
                    
                    updatedPivotTableDef.Add(pivotTableCacheDefPart?.Uri.ToString()!);
                }

                pivotTablePart.PivotTableDefinition.Location.Reference = new StringValue(
                    context.ModifyRange(sheetName, 
                        pivotTablePart.PivotTableDefinition.Location.Reference.ToString()));
            }
        }
        
        spreadsheetDocument.WorkbookPart!.DeletePart(spreadsheetDocument.WorkbookPart.CalculationChainPart!);
    }
    
    public static bool IsCellPartOfPivotTable(WorksheetPart worksheetPart, Cell cell)
    {
        return IsCellPartOfPivotTable(worksheetPart.GetPartsOfType<PivotTablePart>(), cell);
    }
    
    public static bool IsCellPartOfPivotTable(IEnumerable<PivotTablePart> pivotTableParts, Cell cell)
    {
        return pivotTableParts
            .Select(tableDefinition => new RexCellRange(tableDefinition.PivotTableDefinition.Location.Reference))
            .All(rexCellRange => !rexCellRange.Contains(new RexCell(cell.CellReference!.Value!)));
    }
    
    public static IEnumerable<int> GetPivotFieldIndices(IEnumerable<Field> fields)
    {
        return fields.Select(field =>
        {
            var indexStr = field.GetAttributes().First(att => att.LocalName.Equals("x")).Value!;
            return int.Parse(indexStr);
        });
    }

    public static List<List<string>> GetPivotFieldValues(IEnumerable<int> indices, CacheFields? cacheFields,
        ExternalDataContext externalDataContext)
    {
        var fieldValueList = new List<List<string>>();
        foreach (var index in indices)
        {
            var cacheField = cacheFields!.Descendants<CacheField>().ElementAt(index);
            var fieldValues = cacheField.SharedItems.Descendants()
                .SelectMany<OpenXmlElement, string>(item =>
                {
                    return item switch
                    {
                        NumberItem numberItem => new[] { $"<{numberItem.Val}>" },
                        StringItem stringItem => PlaceholderParser.GetRexDataToReplace(stringItem.Val!.ToString()!, 
                            externalDataContext, d => $"<{d}>"),
                        _ => Enumerable.Empty<string>()
                    };
                }).ToList();
            fieldValueList.Add(fieldValues);
        }

        return fieldValueList;
    }

    public static int CountPivotFields(List<List<string>> fieldValues)
    {
        var count = 0;
        var a = new List<string>();
        foreach (var val in fieldValues)
        {
            a = !a.Any() ? val : val.Zip(a, (x, y) => x + y).ToList();
            count += a.Distinct().Count();
        }
        return count;
    }
}