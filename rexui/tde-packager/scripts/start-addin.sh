#!/bin/bash

# Check if manifest file path is passed as argument
if [ -z "$1" ]; then
    echo "No manifest file path provided. Exiting..."
    exit 1
fi

MANIFEST_PATH=$1

# Check if npm is installed
if ! command -v npm &> /dev/null
then
    echo "npm not found. Installing npm..."
    # Install npm (assuming you're on a Unix-like system with curl and bash)
    curl -sL https://www.npmjs.com/install.sh | bash
    if [ $? -ne 0 ]; then
        echo "Failed to install npm. Exiting..."
        exit 1
    fi
    echo "npm installed successfully."
fi

# Check if office-addin-debugging is installed
if ! npm list -g office-addin-debugging &> /dev/null
then
    echo "office-addin-debugging not found. Installing office-addin-debugging..."
    npm install -g office-addin-debugging
    if [ $? -ne 0 ]; then
        echo "Failed to install office-addin-debugging. Exiting..."
        exit 1
    fi
    echo "office-addin-debugging installed successfully."
fi

# Check if the manifest file exists
if [ ! -f "$MANIFEST_PATH" ]; then
    echo "Manifest file not found at: $MANIFEST_PATH. Exiting..."
    exit 1
fi

# Run office-addin-debugging with the manifest file
echo "Starting office-addin-debugging with manifest file: $MANIFEST_PATH..."
office-addin-debugging start "$MANIFEST_PATH"

if [ $? -eq 0 ]; then
    echo "Add-in debugging started successfully."
else
    echo "Failed to start add-in debugging. Please check the error logs."
    exit 1
fi
