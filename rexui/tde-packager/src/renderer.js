async function startDebugging(appType) {
    const statusElement = document.getElementById('status');
    statusElement.textContent = `Starting to launch for ${appType}...`;
  
    const result = await window.electronAPI.startDebugging(appType);
  
    if (result.success) {
      statusElement.textContent = `Launcher started successfully for ${appType}.`;
    } else {
      statusElement.textContent = `Failed to start launcher: ${result.message}`;
    }
  }
  