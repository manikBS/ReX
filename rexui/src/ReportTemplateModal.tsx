import React, { useState, ChangeEvent, useRef } from 'react';
import {
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  TextField,
  Button,
  LinearProgress,
  InputAdornment,
  Alert,
  Slide,
} from '@mui/material';
import FileUploadIcon from '@mui/icons-material/FileUpload';
import { useAuth } from '@clerk/clerk-react';
const backendUrl = import.meta.env.VITE_BACKEND_URL;

interface CreateReportTemplateModalProps {
  open: boolean;
  onClose: () => void;
  reportTemplateId?: string | null;
}

const ReportTemplateModal: React.FC<CreateReportTemplateModalProps> = ({
  open,
  onClose,
  reportTemplateId,
}) => {
  const [name, setName] = useState('');
  const [file, setFile] = useState<File | null>(null);
  const [contentType, setContentType] = useState('');
  const [isUploading, setIsUploading] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [fileContent, setFileContent] = useState<string | null>(null);
  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const { getToken } = useAuth();

  const handleFileChange = (e: ChangeEvent<HTMLInputElement>) => {
    const selectedFile = e.target.files ? e.target.files[0] : null;
    if (selectedFile) {
      setFile(selectedFile);
      setContentType(selectedFile.type);
      readFileContent(selectedFile);
    }
  };

  const handleTextFieldClick = () => {
    if (fileInputRef.current) {
      fileInputRef.current.click();
    }
  };

  const readFileContent = (file: File) => {
    const reader = new FileReader();
    reader.onloadend = () => {
      if (reader.result) {
        setFileContent(reader.result.toString().split(',')[1]); // Base64 encoding
      }
    };
    reader.readAsDataURL(file);
  };

  const handleCreateOrEdit = async () => {
    if (!name || !fileContent) {
      alert("Please provide a name and a file.");
      return;
    }

    setIsUploading(true);

    const payload = {
      name,
      contentType,
      content: fileContent,
    };

    try {
      if (reportTemplateId) {
        // PUT request for editing an existing template
        await fetch(`${backendUrl}/api/ReportTemplates/${reportTemplateId}`, {
          method: 'PUT',
          headers: {
            'accept': '*/*',
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${await getToken({template: "default"})}` 
          },
          body: JSON.stringify(payload),
        });
      } else {
        // POST request for creating a new template
        await fetch(`${backendUrl}/api/ReportTemplates`, {
          method: 'POST',
          headers: {
            'accept': '*/*',
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${await getToken({template: "default"})}` 
          },
          body: JSON.stringify(payload),
        });
      }
      setErrorMessage(null)
      onClose();
    } catch (error) {
      console.error('Error creating/editing report template:', error);
      setErrorMessage('Error creating/editing report template:' + error)
    } finally {
      setIsUploading(false);
    }
  };

  return (
    <Dialog open={open} onClose={onClose}>
      <DialogTitle>{reportTemplateId ? 'Edit Report Template' : 'Create Report Template'}</DialogTitle>
      <DialogContent>
        {/* Template Name */}
        <TextField
          label="Template Name"
          fullWidth
          value={name}
          onChange={(e) => setName(e.target.value)}
          variant="standard"
          size="small"
          sx={{ mb: 2 }}
        />

        {/* File Upload */}
        <input
          ref={fileInputRef}
          type="file"
          hidden
          onChange={handleFileChange}
        />
        <TextField
          label="Upload Report File"
          fullWidth
          value={file ? file.name : ''}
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
          sx={{ mb: 2 }}
        />

        {/* Display progress bar during upload */}
        {isUploading && <LinearProgress />}
        {!isUploading && errorMessage!==null && (
            <Slide in={true} direction="down">
              <Alert severity="error" sx={{ mb: 2 }} onClose={()=>setErrorMessage(null)} >
                {errorMessage}
              </Alert>
            </Slide>
        )}
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose} color="primary">
          Cancel
        </Button>
        <Button
          onClick={handleCreateOrEdit}
          color="primary"
          variant="contained"
          disabled={isUploading}  
        >
          {reportTemplateId ? 'Save Changes' : 'Create'}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default ReportTemplateModal;
