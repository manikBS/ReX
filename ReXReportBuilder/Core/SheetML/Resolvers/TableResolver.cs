using DocumentFormat.OpenXml.Packaging;

namespace ReXReportBuilder.Core.SheetML.Resolvers;

public class TableResolver: IMsObjectResolver<SpreadsheetDocument>
{
    public void Resolve(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        var s = spreadsheetDocument.WorkbookPart!.SharedStringTablePart!;
        foreach (var (sheetName, worksheetPart) in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            foreach (var tableDefinition in worksheetPart.GetPartsOfType<TableDefinitionPart>())
            {
                var attributes = tableDefinition.Table.GetAttributes()
                    .Where(attr => attr.LocalName.Equals("ref"))
                    .Select(attr =>
                    {
                        attr.Value = processingContext.ModifyRange(sheetName, attr.Value);
                        return attr;
                    });
                tableDefinition.Table.SetAttributes(attributes);
                
                if (tableDefinition.Table.AutoFilter != null)
                    tableDefinition.Table.AutoFilter.Reference =
                        processingContext.ModifyRange(sheetName, tableDefinition.Table.AutoFilter?.Reference?.Value);
            }
        }
    }
}