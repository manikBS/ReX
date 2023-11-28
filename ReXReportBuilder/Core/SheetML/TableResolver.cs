using DocumentFormat.OpenXml.Packaging;

namespace OOXMLReportBuilder.Core.SheetML;

public class TableResolver
{
    public void FindAndReplace(SpreadsheetDocument spreadsheetDocument, ExternalDataContext externalDataContext, ProcessingContext processingContext)
    {
        SharedStringTablePart s = spreadsheetDocument.WorkbookPart!.SharedStringTablePart!;
        foreach (var worksheetPart in SheetUtils.GetWorksheetParts(spreadsheetDocument))
        {
            var sheetName = worksheetPart.Item1;
            foreach (var tableDefinition in worksheetPart.Item2.GetPartsOfType<TableDefinitionPart>())
            {
                var attributes = tableDefinition.Table.GetAttributes()
                    .Where(attr => attr.LocalName.Equals("ref"))
                    .Select(attr =>
                    {
                        attr.Value = processingContext.ModifyRange(sheetName, attr.Value);
                        return attr;
                    });
                tableDefinition.Table.SetAttributes(attributes);

                tableDefinition.Table.AutoFilter.Reference =
                    processingContext.ModifyRange(sheetName, tableDefinition.Table.AutoFilter.Reference.Value);
            }
        }
    }
}