const { app, BrowserWindow, ipcMain } = require('electron');
const path = require('path');
const office = require('office-addin-debugging');
const { OfficeApp } = require('office-addin-manifest');

let mainWindow;

async function startOfficeAddinDebugging(appType, manifestPath) {
  var app;
  if(appType==='Word')
    app = OfficeApp.Word;
  else if(appType=='Excel')
    app = OfficeApp.Excel;
  else
    app = OfficeApp.PowerPoint;

  try {
    // Start debugging the add-in
    await office.startDebugging(manifestPath, {
      appType: office.AppType.Desktop, 
      app: app
    });
    return { success: true, message: `Launcher started for ${appType}.` };
  } catch (error) {
    return { success: false, message: error.message || 'An error occurred.' };
  }
}

app.on('ready', () => {
  mainWindow = new BrowserWindow({
    width: 800,
    height: 600,
    webPreferences: {
      preload: path.join(__dirname, 'preload.js'),
      contextIsolation: true,
    },
  });

  mainWindow.loadFile('index.html');

  // Handle IPC calls for debugging
  ipcMain.handle('start-debugging', async (event, appType) => {
    const manifestPath = path.join(__dirname, '../manifest.xml'); // Adjust the path to your manifest
    return await startOfficeAddinDebugging(appType, manifestPath);
  });
});

app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') {
    app.quit();
  }
});
