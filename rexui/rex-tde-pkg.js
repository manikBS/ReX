import { exec } from 'child_process';
import path from 'path';
import { fileURLToPath } from 'url';
import readline from "readline";


const __dirname = path.dirname(process.execPath)

const manifestPath = path.join(__dirname, 'manifest.xml');

// Command to start debugging
const command = `npx office-addin-debugging start manifest.xml`;

console.log(`Executing command: ${command}`);

// Execute the command
exec(command, (error, stdout, stderr) => {
  if (error) {
    console.error(`Error: ${error.message}`);
    return;
  }
  if (stderr) {
    console.error(`Stderr: ${stderr}`);
  }
  console.log(`Output: ${stdout}`);

  const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
  });

  rl.question("Press Enter to exit...", () => {
    rl.close();
  });
});
