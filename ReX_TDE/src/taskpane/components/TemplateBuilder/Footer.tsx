import { Button, TextField, InputAdornment, Container, Grid, Toolbar, AppBar } from "@mui/material";
import React, { ChangeEventHandler, useRef } from "react";
import FileUploadIcon from "@mui/icons-material/FileUpload";

interface IFooterProps {}

const Footer: React.FC<IFooterProps> = () => {
  const fileInputRef = useRef(null);
  const handleTextFieldClick = () => {
    fileInputRef.current.click(); // Manually trigger the file selection dialog
  };

  const handleFileChange: ChangeEventHandler<HTMLInputElement> = (event) => {
    const file = event.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = (event) => {
      try {
        const content = JSON.parse(event.target.result + "");
        // eslint-disable-next-line no-undef
        console.log("root", content);
        // eslint-disable-next-line no-undef
        console.log(file.name);
      } catch (error) {
        // eslint-disable-next-line no-undef
        console.error("Error parsing JSON file:", error);
      }
    };
    reader.readAsText(file);
  };

  return (
    <AppBar position="static" sx={{ bottom: 0 }}>
      <Toolbar>
        <input ref={fileInputRef} type="file" onChange={handleFileChange} style={{ display: "none" }} />
        <TextField
          label="Upload Data File"
          value=""
          onClick={handleTextFieldClick}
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
        <Button variant="contained" color="primary" sx={{ ml: 2, marginTop: 2 }} onClick={() => {}}>
          Run
        </Button>
      </Toolbar>
    </AppBar>
  );
};

export default Footer;
