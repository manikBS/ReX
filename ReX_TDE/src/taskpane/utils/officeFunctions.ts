/* eslint-disable no-undef */
import { PlaceholderType } from "../../stateManagement/placeholdersSlice";

abstract class OfficeInteropManager {
  abstract stampRexTemplateId(templateId: string): void;
  abstract stampRexSchemaId(schemaId: string): void;
  abstract addTextInTemplate(placeholderName: string): void;

  createRexTemplateSetting(templateId: string): string {
    try {
      this.stampRexTemplateId(templateId);
      const rexTemplateSetting = Office.context.document.settings.get("RexTemplate");
      if (!rexTemplateSetting) {
        Office.context.document.settings.set("RexTemplate", { rexTemplateId: templateId });

        Office.context.document.settings.saveAsync(function (asyncResult) {
          console.log("Settings saved with status: " + asyncResult.status);
        });
        return templateId;
      }

      console.log("Rex Template settings is already created: ", rexTemplateSetting["rexTemplateId"]);
      return rexTemplateSetting["rexTemplateId"];
    } catch (error) {
      console.error(error);
    }
    return "";
  }

  createRexSchemaBinding(schemaId: string, schemaName: string) {
    try {
      this.stampRexSchemaId(schemaId);
      const rexTemplateSetting = Office.context.document.settings.get("RexTemplate");
      if (rexTemplateSetting) {
        let rsb = { rexSchemaId: schemaId, rexSchemaName: schemaName, placeHolders: [] };
        rexTemplateSetting["rexSchemaBinding"] = rsb;

        Office.context.document.settings.set("RexTemplate", rexTemplateSetting);

        Office.context.document.settings.saveAsync(function (asyncResult) {
          console.log("Settings saved with status: " + asyncResult.status);
        });
      }
    } catch (error) {
      console.error(error);
    }
  }

  deleteRexSchemaBinding() {
    try {
      this.stampRexSchemaId(null);
      const rexTemplateSetting = Office.context.document.settings.get("RexTemplate");
      if (rexTemplateSetting) {
        delete rexTemplateSetting["rexSchemaBinding"];

        Office.context.document.settings.set("RexTemplate", rexTemplateSetting);

        Office.context.document.settings.saveAsync(function (asyncResult) {
          console.log("Settings saved with status: " + asyncResult.status);
        });
      }
    } catch (error) {
      console.error(error);
    }
  }

  addPlaceholdersToSchemaBinding(placeholders: PlaceholderType[]) {
    try {
      const rexTemplateSetting = Office.context.document.settings.get("RexTemplate");
      if (rexTemplateSetting) {
        rexTemplateSetting["rexSchemaBinding"]["placeholders"].concat(placeholders);

        Office.context.document.settings.set("RexTemplate", rexTemplateSetting);

        Office.context.document.settings.saveAsync(function (asyncResult) {
          console.log("Settings saved with status: " + asyncResult.status);
        });
      }
    } catch (error) {
      console.error(error);
    }
  }

  getAllPlaceHolders(): PlaceholderType[] {
    try {
      const rexTemplateSetting = Office.context.document.settings.get("RexTemplate");
      if (rexTemplateSetting) {
        return rexTemplateSetting["rexSchemaBinding"]["placeholders"];
      }
    } catch (error) {
      console.error(error);
    }
    return [];
  }

  async copyTextToClipboard(placeholderName) {
    try {
      await navigator.clipboard.writeText("<" + placeholderName + ">");
    } catch (error) {
      console.error(error);
    }
  }
}

class DocumentInteropManager extends OfficeInteropManager {
  async stampRexTemplateId(templateId: string) {
    await Word.run(async (context) => {
      const document = context.document;
      const customProperties = document.properties.customProperties;

      customProperties.add("RexTemplateId", templateId);

      await context.sync();
    });
  }
  async stampRexSchemaId(schemaId: string) {
    await Word.run(async (context) => {
      const document = context.document;
      const customProperties = document.properties.customProperties;

      customProperties.add("RexSchemaId", schemaId);

      await context.sync();
    });
  }
  async addTextInTemplate(placeholderName: string) {
    Word.run(async (context) => {
      var document = context.document;
      var range = document.getSelection();

      range.insertText(placeholderName, Word.InsertLocation.replace);

      return context.sync();
    }).catch((error) => {
      console.error(error);
    });
  }
}

class WorkbookInteropManager extends OfficeInteropManager {
  async stampRexTemplateId(templateId: string) {
    await Excel.run(async (context) => {
      const sheet = context.workbook.worksheets.getActiveWorksheet();
      await context.sync();
      // eslint-disable-next-line office-addins/load-object-before-read
      const customProperties = sheet.customProperties;

      customProperties.add("RexTemplateId", templateId);

      await context.sync();
    });
  }
  async stampRexSchemaId(schemaId: string) {
    await Excel.run(async (context) => {
      const sheet = context.workbook.worksheets.getActiveWorksheet();
      await context.sync();
      // eslint-disable-next-line office-addins/load-object-before-read
      const customProperties = sheet.customProperties;

      customProperties.add("RexSchemaId", schemaId);

      await context.sync();
    });
  }
  async addTextInTemplate(placeholderName: string): Promise<void> {
    try {
      await Excel.run(async (context) => {
        const activeCell = context.workbook.getActiveCell();
        activeCell.values = [["<" + placeholderName + ">"]];

        await context.sync();
      });
    } catch (error) {
      console.error(error);
    }
  }
  async createRexTemplateCustomXml(templateId: String) {
    try {
      await Excel.run(async (context) => {
        const settings = context.workbook.settings;
        const xmlPartIDSetting = settings.getItemOrNullObject("RexTemplateXmlPartId").load("value");
        await context.sync();

        if (!xmlPartIDSetting.value) {
          const originalXml = `<RexTemplate xmlns='http://schemas.rex.com/template/1.0'>
              <TemplateId>${templateId}</TemplateId>
            </RexTemplate>`;
          const customXmlPart = context.workbook.customXmlParts.add(originalXml);
          customXmlPart.load("id");

          await context.sync();

          settings.add("RexTemplateXmlPartId", customXmlPart.id);

          await context.sync();
        }
      });
    } catch (error) {
      console.error(error);
    }
  }
}

class PresentationInteropManager extends OfficeInteropManager {
  async stampRexTemplateId(templateId: string) {
    await PowerPoint.run(async (context) => {
      const customProperties = context.presentation.tags;
      customProperties.add("RexTemplateId", templateId);

      await context.sync();
    });
  }
  async stampRexSchemaId(schemaId: string) {
    await PowerPoint.run(async (context) => {
      const customProperties = context.presentation.tags;
      customProperties.add("RexSchemaId", schemaId);

      await context.sync();
    });
  }
  async addTextInTemplate(placeholderName: string) {
    Office.context.document.setSelectedDataAsync(placeholderName, (asyncResult) => {
      if (asyncResult.status === Office.AsyncResultStatus.Failed) {
        console.error(asyncResult.error.message);
      }
    });
  }
}

const officeInteropManager = (() => {
  console.log("+++++++++++++++++++++++")
  const applicationType = Office.context.host;
  switch (applicationType) {
    case Office.HostType.Word:
      return new DocumentInteropManager();
    case Office.HostType.Excel:
      return new WorkbookInteropManager();
    case Office.HostType.PowerPoint:
      return new PresentationInteropManager();
    default:
      console.error("Unsupported Office application");
      throw new Error("Unsupported Office application");
  }
})();

export default officeInteropManager;
