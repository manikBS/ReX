@echo on

REM Check if the manifest file path is passed as argument
IF "%1"=="" (
    echo No manifest file path provided. Exiting...
    exit /b 1
)

SET MANIFEST_PATH=%1

REM Check if the manifest file exists
IF NOT EXIST "%MANIFEST_PATH%" (
    echo Manifest file not found at: %MANIFEST_PATH%. Exiting...
    exit /b 1
)

REM Run office-addin-debugging with the manifest file
echo Starting office-addin-debugging with manifest file: %MANIFEST_PATH%...
office-addin-debugging start "%MANIFEST_PATH%"

IF %ERRORLEVEL% EQU 0 (
    echo Add-in debugging started successfully.
) ELSE (
    echo Failed to start add-in debugging. Please check the error logs.
    exit /b 1
)
