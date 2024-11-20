import React, { useEffect, useState } from 'react';
import {
  Box,
  Button,
  Typography,
  CircularProgress,
  Collapse,
  Alert,
  Tooltip,
  IconButton,
} from '@mui/material';
import { DataGrid, GridActionsCellItem } from '@mui/x-data-grid';
import { useUser } from '@clerk/clerk-react';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import DeleteIcon from '@mui/icons-material/Delete';
import DownloadIcon from '@mui/icons-material/Download';
import EditIcon from '@mui/icons-material/Edit';
import PlayArrowIcon from '@mui/icons-material/PlayArrow';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';

const Dashboard: React.FC = () => {
  const { user } = useUser();
  const [reportTemplates, setReportTemplates] = useState<any[]>([]);
  const [reportExecutions, setReportExecutions] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [alertMessage, setAlertMessage] = useState<string | null>(null);
  const [alertType, setAlertType] = useState<'success' | 'error'>('success');
  const [helpOpen, setHelpOpen] = useState(false);

  // Dummy Data for Demonstration
  useEffect(() => {
    // Report Templates
    setReportTemplates([
      {
        id: '1',
        name: 'Monthly Sales Report',
        createdBy: user?.fullName || 'Anonymous',
        createdOn: '2024-11-15',
        type: 'xlsx',
      },
      {
        id: '2',
        name: 'Employee Performance Review',
        createdBy: user?.fullName || 'Anonymous',
        createdOn: '2024-11-10',
        type: 'ppt',
      },
    ]);

    // Report Executions
    setReportExecutions([
      {
        templateId: '1',
        templateName: 'Monthly Sales Report',
        executionId: 'E-001',
        runOn: '2024-11-18 10:00:00',
        completedAt: '2024-11-18 10:15:00',
      },
      {
        templateId: '2',
        templateName: 'Employee Performance Review',
        executionId: 'E-002',
        runOn: '2024-11-19 14:00:00',
        completedAt: '2024-11-19 14:20:00',
      },
    ]);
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
    handleActionFeedback(`Running template ID: ${id}`, 'success');
  };

  const handleDeleteTemplate = (id: string) => {
    handleActionFeedback(`Deleted template ID: ${id}`, 'success');
  };

  const handleDownloadTemplate = (name: string) => {
    handleActionFeedback(`Downloading template: ${name}`, 'success');
  };

  const handleEditTemplate = (id: string) => {
    handleActionFeedback(`Editing template ID: ${id}`, 'success');
  };

  const reportTemplateColumns = [
    {
      field: 'id',
      headerName: 'ID',
      flex: 1,
      renderCell: (params: any) => (
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
          <Typography>{params.value}</Typography>
          <Tooltip title="Copy ID">
            <IconButton onClick={() => handleCopyId(params.value)}>
              <ContentCopyIcon fontSize="small" />
            </IconButton>
          </Tooltip>
        </Box>
      ),
    },
    { field: 'name', headerName: 'Report Template Name', flex: 2 },
    { field: 'createdBy', headerName: 'Created By', flex: 1 },
    { field: 'createdOn', headerName: 'Created On', flex: 1 },
    { field: 'type', headerName: 'Type', flex: 1 },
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
    { field: 'templateId', headerName: 'Template ID', flex: 1 },
    { field: 'templateName', headerName: 'Template Name', flex: 2 },
    { field: 'executionId', headerName: 'Execution ID', flex: 1 },
    { field: 'runOn', headerName: 'Report Run On', flex: 1 },
    { field: 'completedAt', headerName: 'Completed At', flex: 1 },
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
                onClick={() => handleDownloadLogs(params.row.executionId)}
            />
        </Tooltip>,
        <Tooltip title="Download Generated Report">
            <GridActionsCellItem
            icon={<DownloadIcon />}
            label="Download Report"
            onClick={() => handleDownloadReport(params.row.executionId)}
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

      {/* Report Templates Table */}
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
                  overflowY: 'auto', // Scroll when content exceeds height
                }
              }}
            />
          </Box>
        )}
      </Box>

      {/* Report Executions Table */}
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
              getRowId={(row) => row.executionId}
              sx={{
                '& .MuiDataGrid-virtualScroller': {
                  overflowY: 'auto', // Scroll when content exceeds height
                }
              }}
            />
          </Box>
        )}
      </Box>
    </Box>
  );
};

export default Dashboard;
