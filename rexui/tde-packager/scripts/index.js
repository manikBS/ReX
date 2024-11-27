const office = require('office-addin-debugging');
const path = require('path');
const fs = require('fs');
const tmp = require('tmp');
const readline = require('readline');


const manifestPath = path.resolve(__dirname, 'manifest.xml'); 

const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
  });

async function sideloadAddin() {
  try {
    console.log("Manifest Path:", manifestPath);
    var tempManifestPath = manifestPath;
    tmp.dir({ unsafeCleanup: true }, async (err, directory) => {
        if (err) throw err;
      
        tempManifestPath = path.join(directory, 'manifest.xml');
        fs.copyFileSync(path.resolve(__dirname, 'manifest.xml'), tempManifestPath);
      
        console.log('Manifest copied to temporary directory:', tempManifestPath);

        console.log("Manifest Path:", tempManifestPath);
        console.log(office.Platform)
        await office.startDebugging(tempManifestPath, {appType: office.AppType.Desktop});

        rl.question('Press Enter to continue...', (answer) => {
            rl.close();
            process.exit(0); // Exit the process after user input
          });
      });
      console.log('Add-in sideloaded successfully!');
  } catch (error) {
    console.error('Error during sideloading the add-in:', error);
    rl.question('Press Enter to continue...', (answer) => {
      rl.close();
      process.exit(0); // Exit the process after user input
    });
  }
}

sideloadAddin();
