import React, { useState, useEffect } from 'react';
import {
  Box,
  Button,
  Typography,
  CircularProgress,
  Alert,
  Tooltip,
  IconButton,
  Collapse
} from '@mui/material';
import { DataGrid, GridActionsCellItem } from '@mui/x-data-grid';
import { useAuth, useUser } from '@clerk/clerk-react';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import DeleteIcon from '@mui/icons-material/Delete';
import DownloadIcon from '@mui/icons-material/Download';
import EditIcon from '@mui/icons-material/Edit';
import PlayArrowIcon from '@mui/icons-material/PlayArrow';
import PlayCircleTwoToneIcon from '@mui/icons-material/PlayCircleTwoTone';
import ViewAgendaTwoToneIcon from '@mui/icons-material/ViewAgendaTwoTone';
import ReportTemplateModal from './ReportTemplateModal';
import ReportRunModal from './ReportRunModal';
import Instructions from './Instructions';
const backendUrl = import.meta.env.VITE_BACKEND_URL;

const Dashboard: React.FC = () => {
  const { user } = useUser();
  const [reportTemplates, setReportTemplates] = useState<any[]>([]);
  const [selectedReportTemplate, setSelectedReportTemplate] = useState<string | null>(null);
  const [reportExecutions, setReportExecutions] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [alertMessage, setAlertMessage] = useState<string | null>(null);
  const [alertOpen, setAlertOpen] = useState(true); 
  const [alertType, setAlertType] = useState<'success' | 'error'>('success');
  const [openCreateModal, setOpenCreateModal] = useState(false);
  const [openEditModal, setOpenEditModal] = useState(false);
  const [openRunModal, setOpenRunModal] = useState(false);
  const { getToken } = useAuth();

  useEffect(() => {
    const fetchReportTemplates = async () => {
      try {
        const response = await fetch(`${backendUrl}/api/ReportTemplates`, {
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
        setReportTemplates(templates); 
      } catch (error) {
        setError(error.message); 
      } finally {
        setLoading(false); 
      }
    };

    fetchReportTemplates();   

    const fetchReportExecutions = async () => {
      setLoading(true);
      try {
        const response = await fetch(`${backendUrl}/api/ReportBuilder`, {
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

  const copyAuthToClipboard = async () => {
    try {
      const token = await getToken({ template: 'default' });
      if (token) {
        navigator.clipboard.writeText(token);
        alert("Auth token copied to clipboard!");
      } else {
        alert("Failed to retrieve auth token!");
      }
    } catch (error) {
      console.error("Error copying token:", error);
      alert("Error copying token. Check console for details.");
    }
  };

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
      const response = await fetch(`${backendUrl}/api/ReportTemplates/${id}`, {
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

  const handleDownloadTemplate = (id: string) => {
    const template = reportTemplates.find((t) => t.id === id);

  if (template) {
    const byteString = atob(template.content);
    const byteNum = Array.from(byteString, (char) => char.charCodeAt(0));
    const byteArray = new Uint8Array(byteNum);
    const blob = new Blob([byteArray], { type: template.contentType });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = `${template.name}`; 
    link.click();
    URL.revokeObjectURL(link.href); 
  } else {
    console.error('Template with ID ', id, 'not found.');
  }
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
            onClick={() => handleDownloadTemplate(params.row.id)}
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
    <Box p={4} >
      <Collapse in={alertOpen}>
        <Alert severity="info" onClose={() => setAlertOpen(false)} sx={{ mb: 3 }}>
            <Typography variant="body1" gutterBottom>
              We are constantly working to enhance ReX with additional features. This UI will be further used for the following:
            </Typography>
            <ul style={{ marginLeft: "16px" }}>
              <li>
                <Typography variant="body1">Support for scheduling reports.</Typography>
              </li>
              <li>
                <Typography variant="body1">Integration with more data source connectors.</Typography>
              </li>
              <li>
                <Typography variant="body1">Automated delivery of reports to various destinations.</Typography>
              </li>
            </ul>
          </Alert>
      </Collapse>
      <Instructions />

      <Box mb={6}
          display="flex"
          alignItems="center"
          justifyContent="flex-end">
        <Tooltip title="Copy Auth Tokens">
          <Button
            variant="contained"
            color="primary"
            startIcon={<ContentCopyIcon />}
            onClick={copyAuthToClipboard}
            size="small"
          >
            Copy Tokens
          </Button>
        </Tooltip>
      </Box>

      <Box mb={6}>
        <Box
          sx={{
            boxShadow: 4,
            overflow: 'hidden',
          }}
        >
          <Box
            display="flex"
            alignItems="center"
            justifyContent="space-between"
            px={2}
            py={1.5}
            borderBottom="1px solid #ddd"
            bgcolor="background.paper"
          >
            <Box display="flex" alignItems="center" gap={1}>
              <ViewAgendaTwoToneIcon fontSize="large" />
              <Typography variant="h6">
                Report Templates
              </Typography>
            </Box>
            <Button
              variant="contained"
              color="primary"
              onClick={() => setOpenCreateModal(true)}
              size="small"
            >
              Create
            </Button>
          </Box>

          {loading ? (
            <Box display="flex" justifyContent="center" py={3}>
              <CircularProgress />
            </Box>
          ) : (
            <Box
              sx={{
                height: 400,
                overflowY: 'auto',
              }}
            >
              <DataGrid
                rows={reportTemplates}
                columns={reportTemplateColumns}
                disableSelectionOnClick
                pageSize={5}
                autoHeight={false}
                sx={{
                  '& .MuiDataGrid-virtualScroller': {
                    overflowY: 'auto',
                  },
                }}
              />
            </Box>
          )}
        </Box>
      </Box>

      <Box mb={6}>
        <Box>
          <Box
            sx={{
              boxShadow: 4,
              overflow: 'hidden',
            }}
          >
            <Box
              display="flex"
              alignItems="center"
              justifyContent="space-between"
              px={2}
              py={1.5}
              borderBottom="1px solid #ddd"
              bgcolor="background.paper"
            >
              <Box display="flex" alignItems="center" gap={1}>
                <PlayCircleTwoToneIcon fontSize="large" />
                <Typography variant="h6">
                  Report Executions
                </Typography>
              </Box>
            </Box>

            {loading ? (
              <Box display="flex" justifyContent="center" py={3}>
                <CircularProgress />
              </Box>
            ) : (
              <Box
                sx={{
                  height: 400, // Fixed height
                  overflowY: 'auto',
                }}
              >
                <DataGrid
                  rows={reportExecutions}
                  columns={reportExecutionColumns}
                  disableSelectionOnClick
                  pageSize={5}
                  autoHeight={false}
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
        </Box>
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
