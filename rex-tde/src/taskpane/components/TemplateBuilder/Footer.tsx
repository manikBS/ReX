import { IconButton, TextField, InputAdornment, Toolbar, Dialog, DialogTitle, DialogContent, DialogActions, Button, Tooltip } from "@mui/material";
import React, { ChangeEventHandler, useEffect, useRef, useState } from "react";
import FileUploadIcon from "@mui/icons-material/FileUpload";
import SaveAsIcon from "@mui/icons-material/SaveAs";
import PlayArrowTwoToneIcon from "@mui/icons-material/PlayArrowTwoTone";

interface IFooterProps {}

const Footer: React.FC<IFooterProps> = () => {
  const officeFileInputRef = useRef(null);
  const dataFileInputRef = useRef(null);
  const [isRunDialogOpen, setIsRunDialogOpen] = useState(false);
  const [currentOfficeFile, setCurrentOfficeFile] = useState(null);
  const [currentDataFile, setCurrentDataFile] = useState(null);
  
  const handleTextFieldClick = (ref) => {
    ref.current.click(); // Manually trigger the file selection dialog
    ref.current.value="";
  };
  const handleOfficeFileChange: ChangeEventHandler<HTMLInputElement> = (event) => {
    const file = event.target.files[0];
    if (!file) return;

    setCurrentOfficeFile(file);
  };

  const handleDataFileChange: ChangeEventHandler<HTMLInputElement> = (event) => {
    const file = event.target.files[0];
    if (!file) return;
    
    setCurrentDataFile(file);
  };

  const handleRunAction = async () => {
    const formData = new FormData();
    formData.append('OfficeFile', currentOfficeFile);
    formData.append('DataFile', currentDataFile);

    try {
      const response = await fetch('https://localhost:7069/ReportBuilder/generate', {
        method: 'POST',
        body: formData,
        headers: {
          "access-control-allow-origin" : "*",
        }
      });

      if (!response.ok) {
        throw new Error('Network response was not ok');
      }
          
      const filename =  'downloaded-file';
      const blob = await response.blob();
        
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.style.display = 'none';
      a.href = url;
      a.download = filename;
          
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
    } catch (error) {
      console.error('Error downloading file:', error);
    }
    
    setIsRunDialogOpen(false);
  };

  return (
      <>
        <Toolbar sx={{position: "fixed", bottom: 0}}>
          <input ref={officeFileInputRef} type="file" onChange={handleOfficeFileChange} style={{ display: "none" }} />
          <TextField
            hiddenLabel
            placeholder="Save current file and Select the saved file to enable Run button"
            value={currentOfficeFile ? currentOfficeFile.name : ""}
            onClick={()=>handleTextFieldClick(officeFileInputRef)}
            InputProps={{
              readOnly: true,
              startAdornment: (
                <InputAdornment position="start">
                  <FileUploadIcon />
                </InputAdornment>
              ),
            }}
            variant="standard"
            size="small"
          />
          <Tooltip title="Click to Run Report">
            <IconButton 
              onClick={()=>{setIsRunDialogOpen(true)}} 
              sx={{ verticalAlign: "bottom", padding: 0 }} 
              disabled={null===currentOfficeFile}
            >
              <PlayArrowTwoToneIcon />
            </IconButton>
          </Tooltip>
        </Toolbar>
        <Dialog open={isRunDialogOpen} onClose={() => setIsRunDialogOpen(false)}>
          <DialogTitle>Upload Data</DialogTitle>
          <DialogContent>
              <input ref={dataFileInputRef} type="file" onChange={handleDataFileChange} style={{ display: "none" }} />
              <TextField
                  hiddenLabel
                  placeholder="Update Data File"
                  value={currentDataFile ? currentDataFile.name : ""}
                  onClick={()=>handleTextFieldClick(dataFileInputRef)}
                  InputProps={{
                      readOnly: true,
                      startAdornment: (
                          <InputAdornment position="start">
                              <FileUploadIcon />
                          </InputAdornment>
                      ),
                  }}
                  variant="standard"
                  size="small"
              />
          </DialogContent>
          <DialogActions>
            <Button onClick={handleRunAction}>Run</Button>
          </DialogActions>
        </Dialog>
      </>
  );
};

export default Footer;
