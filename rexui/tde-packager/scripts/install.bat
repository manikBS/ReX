@echo on

REM Check if npm is installed
where npm >nul 2>nul
IF %ERRORLEVEL% NEQ 0 (
    echo npm not found. Installing npm...
    REM Install npm (assumes PowerShell is available)
    powershell -Command "Invoke-WebRequest -Uri https://www.npmjs.com/install.sh -OutFile install.ps1; .\install.ps1"
    IF %ERRORLEVEL% NEQ 0 (
        echo Failed to install npm. Exiting...
        exit /b 1
    )
    echo npm installed successfully.
)

REM Check if office-addin-debugging is installed
echo Checking if office-addin-debugging is installed globally...
npm list -g office-addin-debugging
IF %ERRORLEVEL% NEQ 0 (
    echo office-addin-debugging not found. Installing office-addin-debugging...
    npm install -g office-addin-debugging
    IF %ERRORLEVEL% NEQ 0 (
        echo Failed to install office-addin-debugging. Exiting...
        exit /b 1
    )
    echo office-addin-debugging installed successfully.
) ELSE (
    echo office-addin-debugging is already installed.
)
