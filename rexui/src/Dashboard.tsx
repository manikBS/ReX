import React, { useState, useEffect } from 'react';
import {
  Box,
  Button,
  Typography,
  CircularProgress,
  Collapse,
  Alert,
  Tooltip,
  IconButton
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

const Dashboard: React.FC = () => {
  const { user } = useUser();
  const [reportTemplates, setReportTemplates] = useState<any[]>([]);
  const [selectedReportTemplate, setSelectedReportTemplate] = useState<string | null>(null);
  const [reportExecutions, setReportExecutions] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [alertMessage, setAlertMessage] = useState<string | null>(null);
  const [alertType, setAlertType] = useState<'success' | 'error'>('success');
  const [helpOpen, setHelpOpen] = useState(false);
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

      <Box mb={4}>
        <Button
          variant="outlined"
          startIcon={<ExpandMoreIcon />}
          onClick={() => setHelpOpen(!helpOpen)}
        >
          How to Use ReX
        </Button>
        <Collapse in={helpOpen}>
          <Alert severity="info" sx={{ mt: 2 }}>
          <Typography variant="h5" gutterBottom>
  How to Use <Box component="span" sx={{ fontWeight: 'bold', color: 'primary.main' }}>ReX</Box>
</Typography>
<Typography variant="body1" gutterBottom>
  ReX helps you manage <Box component="span" sx={{ fontWeight: 'bold' }}>report templates</Box> and 
  <Box component="span" sx={{ fontWeight: 'bold' }}>executions</Box> effectively. Follow these steps to get started:
</Typography>

<Box component="ol" sx={{ pl: 2 }}>
  <li>
    <Typography variant="body1" gutterBottom>
      Use the <Box component="span" sx={{ fontWeight: 'bold', color: 'primary.main' }}>manifest file</Box> to add the ReX add-in to your Microsoft application (desktop or Office 365).
    </Typography>
  </li>
  <li>
    <Typography variant="body1" gutterBottom>
      Create a template by adding <Box component="span" sx={{ fontWeight: 'bold' }}>placeholders</Box> using the 
      <Box component="span" sx={{ fontStyle: 'italic', color: 'secondary.main' }}>TDE add-in</Box>. 
      All Microsoft Office features are supported.
    </Typography>
  </li>
  <li>
    <Typography variant="body1" gutterBottom>
      Once the template is created, you can <Box component="span" sx={{ fontWeight: 'bold', color: 'primary.main' }}>run reports</Box> in TDE.
    </Typography>
  </li>
  <li>
    <Typography variant="body1" gutterBottom>
      If the template looks good, <Box component="span" sx={{ fontWeight: 'bold', color: 'secondary.main' }}>create a new template</Box> here. 
      Use the template ID to generate reports by sending the required data.
    </Typography>
  </li>
</Box>

<Typography variant="h6" gutterBottom sx={{ mt: 3 }}>
  Future Enhancements
</Typography>

<Box component="ul" sx={{ pl: 2 }}>
  <li>
    <Typography variant="body1" gutterBottom>
      Add support for <Box component="span" sx={{ fontWeight: 'bold', color: 'primary.main' }}>scheduling reports</Box>.
    </Typography>
  </li>
  <li>
    <Typography variant="body1" gutterBottom>
      Include <Box component="span" sx={{ fontWeight: 'bold', color: 'secondary.main' }}>more connectors</Box> to integrate with diverse data sources.
    </Typography>
  </li>
  <li>
    <Typography variant="body1" gutterBottom>
      Enable <Box component="span" sx={{ fontWeight: 'bold', color: 'primary.main' }}>automated delivery</Box> of reports to various destinations.
    </Typography>
  </li>
</Box>

          </Alert>
        </Collapse>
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
