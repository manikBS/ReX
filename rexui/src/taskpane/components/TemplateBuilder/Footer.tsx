import { IconButton, TextField, InputAdornment, Toolbar, Tooltip } from "@mui/material";
import React, { ChangeEventHandler, useRef, useState } from "react";
import FileUploadIcon from "@mui/icons-material/FileUpload";
import PlayArrowTwoToneIcon from "@mui/icons-material/PlayArrowTwoTone";
import ReportRunModal from "../../../ReportRunModal";

interface IFooterProps {}

const Footer: React.FC<IFooterProps> = () => {
  const officeFileInputRef = useRef(null);
  const [isRunDialogOpen, setIsRunDialogOpen] = useState(false);
  const [currentOfficeFile, setCurrentOfficeFile] = useState<File | null>(null);

  const handleTextFieldClick = (ref: React.RefObject<HTMLInputElement>) => {
    if (ref.current) {
      ref.current.click(); // Manually trigger the file selection dialog
      ref.current.value = ""; // Reset input value
    }
  };

  const handleOfficeFileChange: ChangeEventHandler<HTMLInputElement> = (event) => {
    const file = event.target.files?.[0];
    if (file) setCurrentOfficeFile(file);
  };

  return (
    <>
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
        <ReportRunModal
          open={isRunDialogOpen}
          onClose={() => setIsRunDialogOpen(false)}
          officeFile={currentOfficeFile}
        />
    </>
  );
};

export default Footer;
