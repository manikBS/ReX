#!/bin/bash

# Define the manifest file path (replace with the actual path)
MANIFEST_FILE="./manifest.xml"

# Function to check for valid app type
function validate_app_type() {
  local app_type="$1"
  if [[ "$app_type" != "Word" && "$app_type" != "Excel" && "$app_type" != "PowerPoint" ]]; then
    echo "Invalid app type. Please choose Word, Excel, or PowerPoint."
    return 1
  fi
  return 0
}

# Prompt the user to select the app type
while true; do
  read -p "Enter the app type (Word, Excel, PowerPoint): " APP_TYPE
  if validate_app_type "$APP_TYPE"; then
    break
  fi
done

# Define target folders based on app type
TARGET_FOLDERS=(
  "/Users/$USER/Library/Containers/com.microsoft.Word/Data/Documents/wef"
  "/Users/$USER/Library/Containers/com.microsoft.Excel/Data/Documents/wef"
  "/Users/$USER/Library/Containers/com.microsoft.PowerPoint/Data/Documents/wef"
)

# Get the index of the target folder based on app type
case "$APP_TYPE" in
  "Word")
    SELECTED_INDEX=0
    ;;
  "Excel")
    SELECTED_INDEX=1
    ;;
  "PowerPoint")
    SELECTED_INDEX=2
    ;;
  *)
    echo "Invalid app type."
    exit 1
    ;;
esac

echo $SELECTED_INDEX
# Copy the manifest file
cp "$MANIFEST_FILE" "${TARGET_FOLDERS[$SELECTED_INDEX]}" && echo "Manifest file copied successfully to: ${TARGET_FOLDERS[$SELECTED_INDEX]}" || echo "Error copying manifest file."