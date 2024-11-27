import React, { useState, useEffect } from 'react';
import {
  Box,
  Button,
  Typography,
  CircularProgress,
  Alert,
  Tooltip,
  IconButton,
  Accordion,
  AccordionDetails,
  AccordionSummary
} from '@mui/material';
import { DataGrid, GridActionsCellItem } from '@mui/x-data-grid';
import { useAuth, useUser } from '@clerk/clerk-react';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import DeleteIcon from '@mui/icons-material/Delete';
import DownloadIcon from '@mui/icons-material/Download';
import EditIcon from '@mui/icons-material/Edit';
import PlayArrowIcon from '@mui/icons-material/PlayArrow';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import ReportTemplateModal from './ReportTemplateModal';
import ReportRunModal from './ReportRunModal';
import PlayCircleOutlineIcon from '@mui/icons-material/PlayCircleOutline';
import DesktopWindowsIcon from '@mui/icons-material/DesktopWindows';
import AppleIcon from '@mui/icons-material/Apple'
import ComputerIcon from '@mui/icons-material/Computer';

const Dashboard: React.FC = () => {
  const { user } = useUser();
  const [reportTemplates, setReportTemplates] = useState<any[]>([]);
  const [selectedReportTemplate, setSelectedReportTemplate] = useState<string | null>(null);
  const [reportExecutions, setReportExecutions] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [alertMessage, setAlertMessage] = useState<string | null>(null);
  const [alertType, setAlertType] = useState<'success' | 'error'>('success');
  const [openCreateModal, setOpenCreateModal] = useState(false);
  const [openEditModal, setOpenEditModal] = useState(false);
  const [openRunModal, setOpenRunModal] = useState(false);
  const { getToken } = useAuth();

  useEffect(() => {
    const fetchReportTemplates = async () => {
      try {
        const response = await fetch('https://d1635wk9i9xvey.cloudfront.net/api/ReportTemplates', {
          method: 'GET',
          headers: {
            'accept': '*/*',
            'Authorization': `Bearer ${await getToken({template: "default"})}` 
          },
        });

        if (!response.ok) {
          throw new Error('Failed to fetch report templates');
        }

        const templates = await response.json();
        setReportTemplates(templates); // Store templates in the state
      } catch (error) {
        setError(error.message); // Handle error
      } finally {
        setLoading(false); // Stop loading
      }
    };

    fetchReportTemplates();   

    const fetchReportExecutions = async () => {
      setLoading(true);
      try {
        const response = await fetch('https://d1635wk9i9xvey.cloudfront.net/api/ReportBuilder', {
          method: 'GET',
          headers: {
            'accept': '*/*',
            'Authorization': `Bearer ${await getToken({ template: "default" })}`, 
          },
        });

        if (!response.ok) {
          throw new Error('Failed to fetch report executions');
        }

        const executions = await response.json();
        // Set the fetched report executions data
        setReportExecutions(executions);
      } catch (error) {
        console.error('Error fetching report executions:', error);
      } finally {
        setLoading(false);
      }
    };

    fetchReportExecutions();
  }, [user]);

  const handleActionFeedback = (message: string, type: 'success' | 'error') => {
    setAlertMessage(message);
    setAlertType(type);
    setTimeout(() => setAlertMessage(null), 3000);
  };

  const handleCopyId = (id: string) => {
    navigator.clipboard.writeText(id);
    handleActionFeedback(`Copied ID: ${id}`, 'success');
  };

  const handleRunTemplate = (id: string) => {
    setSelectedReportTemplate(id);
    setOpenRunModal(true);
    handleActionFeedback(`Running template ID: ${id}`, 'success');
  };

  const handleDeleteTemplate = async (id: string) => {
    try {
      const response = await fetch(`https://d1635wk9i9xvey.cloudfront.net/api/ReportTemplates/${id}`, {
        method: 'DELETE',
        headers: {
          'Authorization': `Bearer ${await getToken({template: "default"})}`,
          'accept': '*/*',
        },
      });
  
      if (!response.ok) {
        throw new Error('Failed to delete the report template');
      }
  
      // Update the state to remove the deleted template
      setReportTemplates((prevTemplates) =>
        prevTemplates.filter((template) => template.id !== id)
      );
  
      handleActionFeedback(`Successfully deleted template ID: ${id}`, 'success');
    } catch (error: any) {
      handleActionFeedback(`Error deleting template ID: ${id}. ${error.message}`, 'error');
    }
  };

  const handleDownloadTemplate = (name: string) => {
    handleActionFeedback(`Downloading template: ${name}`, 'success');
  };

  const handleEditTemplate = (id: string) => {
    setSelectedReportTemplate(id);
    setOpenEditModal(true);
    handleActionFeedback(`Editing template ID: ${id}`, 'success');
  };

  const reportTemplateColumns = [
    {
      field: 'id',
      headerName: 'ID',
      flex: 1.5,
      renderCell: (params: any) => (
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
          <Tooltip title="Copy ID">
            <IconButton onClick={() => handleCopyId(params.value)}>
              <ContentCopyIcon fontSize="small" />
            </IconButton>
          </Tooltip>
          <Typography>{params.value}</Typography>
        </Box>
      ),
    },
    { field: 'name', headerName: 'Report Template Name', flex: 1 },
    { field: 'createdBy', headerName: 'Created By', flex: 1 },
    { field: 'createdOn', headerName: 'Created On', flex: 1 },
    { field: 'contentType', headerName: 'Type', flex: 1 },
    {
      field: 'actions',
      headerName: 'Actions',
      type: 'actions',
      flex: 2,
      getActions: (params: any) => [
        <Tooltip title="Run Template">
          <GridActionsCellItem
            icon={<PlayArrowIcon />}
            label="Run"
            onClick={() => handleRunTemplate(params.row.id)}
          />
        </Tooltip>,
        <Tooltip title="Edit Template">
          <GridActionsCellItem
            icon={<EditIcon />}
            label="Edit"
            onClick={() => handleEditTemplate(params.row.id)}
          />
        </Tooltip>,
        <Tooltip title="Download Template">
          <GridActionsCellItem
            icon={<DownloadIcon />}
            label="Download"
            onClick={() => handleDownloadTemplate(params.row.name)}
          />
        </Tooltip>,
        <Tooltip title="Delete Template">
          <GridActionsCellItem
            icon={<DeleteIcon />}
            label="Delete"
            onClick={() => handleDeleteTemplate(params.row.id)}
          />
        </Tooltip>,
      ],
    },
  ];

  const handleDownloadReport = (id: string) => {
    handleActionFeedback(`Downloading report for Execution ID: ${id}`, 'success');
  };

  const handleDownloadLogs = (id: string) => {
    handleActionFeedback(`Downloading logs for Execution ID: ${id}`, 'success');
  };

  const reportExecutionColumns = [
    { field: 'id', headerName: 'Execution ID', flex: 1 },
    { field: 'reportTemplateId', headerName: 'Template ID', flex: 1 },
    { field: 'executionStartTime', headerName: 'Report Run On', flex: 1 },
    { field: 'executionEndTime', headerName: 'Completed At', flex: 1 },
    { field: 'triggeredBy', headerName: 'Triggered By', flex: 1 },
    { field: 'status', headerName: 'Status', flex: 1 },
    {
      field: 'actions',
      headerName: 'Actions',
      type: 'actions',
      flex: 2,
      getActions: (params: any) => [
        <Tooltip title="Download Logs">
          <GridActionsCellItem
            icon={<DownloadIcon />}
            label="Download Logs"
            onClick={() => handleDownloadLogs(params.row.id)}
          />
        </Tooltip>,
        <Tooltip title="Download Generated Report">
          <GridActionsCellItem
            icon={<DownloadIcon />}
            label="Download Report"
            onClick={() => handleDownloadReport(params.row.id)}
          />
        </Tooltip>,
      ],
    },
  ];

  return (
    <Box p={4}>

<Box mb={4} sx={{borderRadius: 0}}>
  <Accordion
    sx={{
      borderRadius: 0, 
      border: '1px solid',
      borderColor: 'divider',
    }}
  >
    <AccordionSummary
      expandIcon={<ExpandMoreIcon />}
      aria-controls="rex-documentation-content"
      id="rex-documentation-header"
    >
      <Typography variant="h6" gutterBottom>
          How to Use <Box component="span" sx={{ fontWeight: 'bold', color: 'primary.main' }}>ReX</Box>
      </Typography>
    </AccordionSummary>
    <AccordionDetails>
      <Box sx={{ p: 3, bgcolor: 'background.paper', borderRadius: 0, borderLeft: '4px solid', borderColor: 'primary.main'}}>
        <Typography variant="body1" gutterBottom>
          ReX simplifies the management of <Box component="span" sx={{ fontWeight: 'bold' }}>report templates</Box> and <Box component="span" sx={{ fontWeight: 'bold' }}>executions</Box>. Follow the steps below to integrate and start using ReX effectively.
        </Typography>

        <Box sx={{ mt: 4 }}>
          <Typography variant="h6" gutterBottom>
            Step 1: Install TDE(Template Development Environment) in Microsoft Office
          </Typography>
          <Typography variant="body1">
            For web applications, download the manifest file by clicking the button below and upload it to your Microsoft Office application.
          </Typography>
          <Button
            variant="contained"
            color="primary"
            startIcon={<DownloadIcon />}
            href="https://d1ky8bh11jlyuq.cloudfront.net/manifest.xml"
            target="_blank"
            rel="noopener noreferrer"
            sx={{ mt: 2 }}
          >
            Download Manifest File
          </Button>
          <Typography variant="body1" sx={{ mt: 2 }}>
            For desktop applications, download the appropriate installer based on your operating system:
          </Typography>
          <Box sx={{ display: 'flex', gap: 2, mt: 2 }}>
            <Button
              variant="contained"
              startIcon={<DesktopWindowsIcon />}
              href="https://d1ky8bh11jlyuq.cloudfront.net/rex-tde-win.exe"
              target="_blank"
              rel="noopener noreferrer"
            >
              Download for Windows
            </Button>
            <Button
              variant="contained"
              startIcon={<AppleIcon />}
              href="https://d1ky8bh11jlyuq.cloudfront.net/rex-tde-macos"
              target="_blank"
              rel="noopener noreferrer"
            >
              Download for macOS
            </Button>
            <Button
              variant="contained"
              startIcon={<ComputerIcon />}
              href="https://d1ky8bh11jlyuq.cloudfront.net/rex-tde-linux"
              target="_blank"
              rel="noopener noreferrer"
            >
              Download for Linux
            </Button>
          </Box>
          <Typography variant="body1" sx={{ mt: 4, fontStyle: 'italic' }}>
            <strong>Note:</strong> This is a temporary solution until the TDE add-in becomes available on the Microsoft Store.
          </Typography>
        </Box>

        <Box sx={{ mt: 4 }}>
          <Typography variant="h6" gutterBottom>
            Step 2: Create Templates in TDE
          </Typography>
          <Typography variant="body1">
            Use the TDE add-in to create templates by adding <Box component="span" sx={{ fontWeight: 'bold' }}>placeholders</Box>. TDE supports all standard Microsoft Office features for template creation and design.
          </Typography>
          <Typography variant="body1" gutterBottom>
            Learn how to use TDE for templating by watching the following videos:
          </Typography>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, mt: 2 }}>
            <Button
              variant="outlined"
              startIcon={<PlayCircleOutlineIcon />}
              href="https://www.youtube.com/watch?v=cX9eZ6JaXrI"
              target="_blank"
              rel="noopener noreferrer"
            >
              Watch: How Templating Works with ReX
            </Button>
            <Button
              variant="outlined"
              startIcon={<PlayCircleOutlineIcon />}
              href="https://www.youtube.com/watch?v=9J6nXdzq_lA"
              target="_blank"
              rel="noopener noreferrer"
            >
              Watch: Advanced Templating in ReX
            </Button>
          </Box>
        </Box>

        <Box sx={{ mt: 4 }}>
          <Typography variant="h6" gutterBottom>
            Step 3: Test and Execute Reports
          </Typography>
          <Typography variant="body1">
            Once your template is created, test and execute reports within TDE. If the output meets your expectations, create a new template in ReX. Use the template ID to generate reports by sending the required data.
          </Typography>
        </Box>

        <Box sx={{ mt: 4, p: 2, color: 'text.primary', borderLeft: '4px solid', borderColor: 'primary.main' }}>
          <Typography variant="body1" gutterBottom>
             We are constantly working to enhance ReX with additional features. This UI will be further used for below features
          </Typography>
          <Box sx={{ mt: 2, ml: 2 }}>
            <Typography variant="body1">
              - Support for scheduling reports.
            </Typography>
            <Typography variant="body1">
              - Integration with more data source connectors.
            </Typography>
            <Typography variant="body1">
              - Automated delivery of reports to various destinations.
            </Typography>
          </Box>
        </Box>
      </Box>
    </AccordionDetails>
  </Accordion>
</Box>


      {alertMessage && (
        <Alert severity={alertType} sx={{ mb: 3 }}>
          {alertMessage}
        </Alert>
      )}

      <Box mb={6}>
        <Box
          sx={{
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            mb: 2, // optional, adds margin-bottom for spacing
          }}
        >
          <Typography variant="h6" gutterBottom>
            Report Templates
          </Typography>
          <Button
            variant="contained"
            color="primary"
            onClick={() => setOpenCreateModal(true)}
          >
            Create
          </Button>
        </Box>
        {loading ? (
          <CircularProgress />
        ) : (
          <Box
            sx={{
              boxShadow: 3,
              overflow: 'hidden',
              height: 400,
            }}
          >
            <DataGrid
              rows={reportTemplates}
              columns={reportTemplateColumns}
              autoHeight
              disableSelectionOnClick
              pageSize={5}
              sx={{
                '& .MuiDataGrid-virtualScroller': {
                  overflowY: 'auto',
                },
              }}
            />
          </Box>
        )}
      </Box>

      <Box>
        <Typography variant="h6" gutterBottom>
          Report Executions
        </Typography>
        {loading ? (
          <CircularProgress />
        ) : (
          <Box
            sx={{
              boxShadow: 3,
              overflow: 'hidden',
              height: 400,
            }}
          >
            <DataGrid
              rows={reportExecutions}
              columns={reportExecutionColumns}
              autoHeight
              disableSelectionOnClick
              pageSize={5}
              getRowId={(row) => row.id}
              sx={{
                '& .MuiDataGrid-virtualScroller': {
                  overflowY: 'auto',
                },
              }}
            />
          </Box>
        )}
      </Box>

      <ReportTemplateModal
        open={openCreateModal}
        onClose={() => setOpenCreateModal(false)}
      />

      <ReportTemplateModal
        open={openEditModal}
        onClose={() => setOpenEditModal(false)}
        reportTemplateId={selectedReportTemplate}
      />

      <ReportRunModal
          open={openRunModal}
          onClose={() => setOpenRunModal(false)}
          reportTemplateId={selectedReportTemplate}
      />
    </Box>
  );
};

export default Dashboard;
