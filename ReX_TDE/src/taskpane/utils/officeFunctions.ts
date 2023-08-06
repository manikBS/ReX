/* eslint-disable no-undef */
export async function addTextToSelectedCell(placeholderName) {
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

export async function copyTextToClipboard(placeholderName) {
  try {
    await navigator.clipboard.writeText("<" + placeholderName + ">");
  } catch (error) {
    console.error(error);
  }
}
