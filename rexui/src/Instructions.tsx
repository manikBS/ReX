import {
  Accordion,
  AccordionSummary,
  AccordionDetails,
  Typography,
  Box,
  Button,
} from '@mui/material';
import {
  ExpandMore as ExpandMoreIcon,
  Download as DownloadIcon,
  DesktopWindows as DesktopWindowsIcon,
  Apple as AppleIcon,
  Computer as ComputerIcon,
  PlayCircleOutline as PlayCircleOutlineIcon,
} from '@mui/icons-material';
const uiUrl = import.meta.env.VITE_REX_UI;

const Instructions = () => {
  return (
    <Box
      mb={4}
      sx={{
        boxShadow: 4,
        backgroundColor: 'background.paper',
        borderRadius: 0,
      }}
    >
      <Accordion
        sx={{
          backgroundColor: 'white',
          borderRadius: 0,
          mb: 2,
        }}
        defaultExpanded={false} // Closed by default
      >
        <AccordionSummary
          expandIcon={<ExpandMoreIcon />}
          aria-controls="rex-documentation-content"
          id="rex-documentation-header"
          sx={{ borderBottom: '1px solid', borderColor: 'divider' }}
        >
          <Typography variant="h6">
            How to Use{' '}
            <Box component="span" sx={{ fontWeight: 'bold', color: 'primary.main' }}>
              ReX
            </Box>
          </Typography>
        </AccordionSummary>
        <AccordionDetails sx={{ p: 0, marginRight: '10px' }}>
            <Typography variant="body1" gutterBottom>
                ReX is a highly scalable and flexible reporting tool designed to automate and streamline the generation, management, and delivery of reports.
            </Typography>
          <Accordion
            sx={{
              backgroundColor: 'white',
              mb: 6,
              boxShadow: 4,
              ml: 2,
            }}
            defaultExpanded={false} 
          >
            <AccordionSummary
              expandIcon={<ExpandMoreIcon />}
              aria-controls="step1-content"
              id="step1-header"
              sx={{ borderBottom: '1px solid', borderColor: 'divider' }}
            >
              <Typography variant="h6">Step 1: Install TDE (Template Development Environment)</Typography>
            </AccordionSummary>
            <AccordionDetails>
              <Typography variant="body1" gutterBottom>
                For web applications, download the manifest file and upload it to Microsoft Office. Refer <a href="https://learn.microsoft.com/en-us/office/dev/add-ins/testing/sideload-office-add-ins-for-testing#manually-sideload-an-add-in-to-office-on-the-web">here</a>
              </Typography>
              <Button
                variant="contained"
                color="primary"
                startIcon={<DownloadIcon />}
                href={`https://d1ky8bh11jlyuq.cloudfront.net/manifest.xml`}
                target="_blank"
                rel="noopener noreferrer"
                sx={{ mt: 2 }}
              >
                Download Manifest File
              </Button>
              <Typography variant="body1" sx={{ mt: 2 }} gutterBottom>
                For desktop applications, download the appropriate installer for your operating system. Ensure that the Microsoft Office application is installed on your system before running the launcher.              </Typography>
              <Box sx={{ display: 'flex', gap: 2, mt: 2 }}>
                <Button
                  variant="contained"
                  startIcon={<DesktopWindowsIcon />}
                  href={`https://d1ky8bh11jlyuq.cloudfront.net/rex-launcher-win32-x64.zip`}
                  target="_blank"
                  rel="noopener noreferrer"
                >
                  Download for Windows
                </Button>
                <Button
                  variant="contained"
                  startIcon={<AppleIcon />}
                  href={`https://d1ky8bh11jlyuq.cloudfront.net/rex-launcher-macos.zip`}
                  target="_blank"
                  rel="noopener noreferrer"
                >
                  Download for macOS
                </Button>
                <Button
                  variant="contained"
                  startIcon={<ComputerIcon />}
                  href={`https://d1ky8bh11jlyuq.cloudfront.net/rex-launcher-linux-x64.zip`}
                  target="_blank"
                  rel="noopener noreferrer"
                >
                  Download for Linux
                </Button>
              </Box>
              <Typography variant="body1" sx={{ mt: 4, fontStyle: 'italic' }}>
                <strong>Note:</strong> This is a temporary solution until the TDE add-in is available on the Microsoft Store.
              </Typography>
            </AccordionDetails>
          </Accordion>

          <Accordion
            sx={{
              backgroundColor: 'white',
              mb: 6,
              boxShadow: 4,
              ml: 2, 
            }}
            defaultExpanded={false} 
          >
            <AccordionSummary
              expandIcon={<ExpandMoreIcon />}
              aria-controls="step2-content"
              id="step2-header"
              sx={{ borderBottom: '1px solid', borderColor: 'divider' }}
            >
              <Typography variant="h6">Step 2: Create Templates in TDE</Typography>
            </AccordionSummary>
            <AccordionDetails>
              <Typography variant="body1" gutterBottom>
                Use the TDE add-in to design templates with placeholders. Leverage standard Microsoft Office features for a seamless experience.
              </Typography>
              <Typography variant="body1" gutterBottom>
                Watch these helpful videos to get started:
              </Typography>
              <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, mt: 2 }}>
                <Button
                  variant="outlined"
                  startIcon={<PlayCircleOutlineIcon />}
                  href="https://www.youtube.com/watch?v=cX9eZ6JaXrI"
                  target="_blank"
                  rel="noopener noreferrer"
                >
                  How Templating Works with ReX
                </Button>
                <Button
                  variant="outlined"
                  startIcon={<PlayCircleOutlineIcon />}
                  href="https://www.youtube.com/watch?v=9J6nXdzq_lA"
                  target="_blank"
                  rel="noopener noreferrer"
                >
                  Advanced Templating Guide
                </Button>
              </Box>
            </AccordionDetails>
          </Accordion>

          <Accordion
            sx={{
              backgroundColor: 'white',
              mb: 6,
              boxShadow: 4,
              ml: 2, 
            }}
            defaultExpanded={false} 
          >
            <AccordionSummary
              expandIcon={<ExpandMoreIcon />}
              aria-controls="step3-content"
              id="step3-header"
              sx={{ borderBottom: '1px solid', borderColor: 'divider' }}
            >
              <Typography variant="h6">Step 3: Test and Execute Reports</Typography>
            </AccordionSummary>
            <AccordionDetails>
              <Typography variant="body1">
                Test and execute reports within TDE. Once satisfied, upload the template here. Use the template ID to generate reports with your data.
              </Typography>
            </AccordionDetails>
          </Accordion>
        </AccordionDetails>
      </Accordion>
    </Box>
  );
};

export default Instructions;
