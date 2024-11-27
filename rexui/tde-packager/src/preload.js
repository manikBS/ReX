const { contextBridge, ipcRenderer } = require('electron');

contextBridge.exposeInMainWorld('electronAPI', {
  startDebugging: (appType) => ipcRenderer.invoke('start-debugging', appType),
});
