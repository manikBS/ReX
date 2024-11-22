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
        const response = await fetch('https://localhost:7069/api/ReportTemplates', {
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
        // Fetching report executions from the API
        const response = await fetch('https://localhost:7069/ReportBuilder', {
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
      const response = await fetch(`https://localhost:7069/api/ReportTemplates/${id}`, {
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
      {/* Welcome Message */}
      <Typography variant="h4" gutterBottom>
        Welcome{' '}
        <Box
          component="span"
          sx={{
            fontFamily: `'Caveat', cursive`,
            fontStyle: 'italic',
            color: 'blue',
          }}
        >
          {user?.fullName || 'Guest'}
        </Box>
        !!
      </Typography>

      {/* How to Use ReX Section */}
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
            ReX helps you manage report templates and executions effectively. You can:
            <ul>
              <li>Create and edit templates.</li>
              <li>Run reports and view execution logs.</li>
              <li>Download generated reports and execution logs.</li>
            </ul>
            Explore the actions in the tables below to start managing your data!
          </Alert>
        </Collapse>
      </Box>

      {/* Action Feedback Alert */}
      {alertMessage && (
        <Alert severity={alertType} sx={{ mb: 3 }}>
          {alertMessage}
        </Alert>
      )}

      <Box mb={4}>
        <Button
          variant="contained"
          color="primary"
          onClick={() => setOpenCreateModal(true)}
        >
          Create Report Template
        </Button>
      </Box>

      <Box mb={6}>
        <Typography variant="h6" gutterBottom>
          Report Templates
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
