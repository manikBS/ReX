import React, { useState, ChangeEvent, useRef } from 'react';
import {
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  TextField,
  FormControlLabel,
  Switch,
  Button,
  LinearProgress,
  InputAdornment,
  Alert,
  Slide,
} from '@mui/material';
import FileUploadIcon from '@mui/icons-material/FileUpload';
import { useAuth } from '@clerk/clerk-react';
const backendUrl = import.meta.env.VITE_BACKEND_URL;

interface RunReportModalProps {
  open: boolean;
  onClose: () => void;
  reportTemplateId?: string | null;
  officeFile?: File | null;
}

const RunReportModal: React.FC<RunReportModalProps> = ({ open, onClose, reportTemplateId, officeFile }) => {
  const [currentDataFile, setCurrentDataFile] = useState<File | null>(null);
  const [outputFileName, setOutputFileName] = useState('');
  const [isPdfConversion, setIsPdfConversion] = useState(false);
  const [isExecuting, setIsExecuting] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const dataFileInputRef = useRef<HTMLInputElement | null>(null);
  const { getToken, isSignedIn } = useAuth();

  const handleDataFileChange = (e: ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files ? e.target.files[0] : null;
    setCurrentDataFile(file);
  };

  const handleTextFieldClick = (inputRef: React.RefObject<HTMLInputElement>) => {
    if (inputRef.current) {
      inputRef.current.click();
    }
  };

  const handleRunAction = async () => {
    if (!officeFile && !reportTemplateId) {
      console.error('Either Office file or reportTemplated should be present.');
      return;
    }
    setIsExecuting(true);

    const formData = new FormData();
    if(reportTemplateId)
        formData.append('ReportTemplateId', reportTemplateId);
    else
        formData.append('OfficeFile', officeFile);
    formData.append('DataFile', currentDataFile);
    formData.append('IsPdfConversion', isPdfConversion.toString());
    formData.append('OutputFileName', outputFileName);
    try {
      const response = await fetch(`${backendUrl}/api/ReportBuilder/${reportTemplateId?"generateById":"generate"}?isPdfConversion=${isPdfConversion}&outputFileName=${outputFileName}`, {
        method: 'POST',
        body: formData,
        headers: {
          "access-control-allow-origin": "*",
          'Authorization': `Bearer ${isSignedIn ? await getToken({template: "default"}) : localStorage.getItem('authToken')}` 
        }
      });

      if (!response.ok) {
        throw new Error('Network response was not ok');
      }

      const filename = outputFileName || 'downloaded-file';
      const blob = await response.blob();

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.style.display = 'none';
      a.href = url;
      a.download = filename;

      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(url);
      setErrorMessage(null)
      onClose();
    } catch (error) {
      console.error('Error downloading file:', error);
      setErrorMessage('Error downloading file:' +  error)
    } finally {
      setIsExecuting(false);
    }
  };

  return (
    <Dialog open={open} onClose={onClose}>
      <DialogTitle>Run Report</DialogTitle>
      <DialogContent>
        <input
          ref={dataFileInputRef}
          type="file"
          onChange={handleDataFileChange}
          style={{ display: "none" }}
        />
        <TextField
          hiddenLabel
          placeholder="Select Data File"
          value={currentDataFile ? currentDataFile.name : ""}
          onClick={() => handleTextFieldClick(dataFileInputRef)}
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
        <FormControlLabel
          control={
            <Switch
              checked={isPdfConversion}
              onChange={(e) => setIsPdfConversion(e.target.checked)}
              color="primary"
              inputProps={{ 'aria-label': 'pdf conversion switch' }}
              size="small"
            />
          }
          label="Is PDF Conversion Req."
        />
        <TextField
          label="Output File Name"
          value={outputFileName}
          onChange={(e: ChangeEvent<HTMLInputElement>) => setOutputFileName(e.target.value)}
          variant="standard"
          fullWidth
          size="small"
        />
        {isExecuting && <LinearProgress />}
        {!isExecuting && errorMessage!==null && (
            <Slide in={true} direction="down">
              <Alert severity="error" sx={{ mb: 2 }} onClose={()=>setErrorMessage(null)} >
                {errorMessage}
              </Alert>
            </Slide>
        )}
      </DialogContent>
      <DialogActions>
        <Button onClick={handleRunAction} disabled={isExecuting}>Run</Button>
      </DialogActions>
    </Dialog>
  );
};

export default RunReportModal;
