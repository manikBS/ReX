import React from 'react';
import { Container, Typography, Grid, Paper } from '@mui/material';
import { createTheme, ThemeProvider, CssBaseline } from '@mui/material';

// Create a custom theme with Poppins font for everything and Caveat for Hero section
const theme = createTheme({
  typography: {
    fontFamily: '"Poppins", sans-serif', // Use Poppins font for everything
    h1: {
      fontFamily: '"Caveat", cursive', // Use Caveat font for Hero section
      fontSize: '3.5rem', // Increase the size for the Hero section
    },
    h2: {
      fontSize: '2rem',
    },
    h3: {
      fontSize: '1.5rem',
    },
    h4: {
      fontSize: '1.2rem',
    },
    body1: {
      fontSize: '1.125rem', // Slightly larger font size for body text
    },
    body2: {
      fontSize: '1rem',
    },
  },
});

const HomePage: React.FC = () => {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Container maxWidth="lg">
        <Grid container spacing={4} justifyContent="center" alignItems="center">
          {/* Hero Section */}
          <Grid item xs={12}>
            <Typography variant="h1" align="center" gutterBottom style={{margin:'2rem'}}>
              Extending the Reporting Capabilities...
            </Typography>
            <Typography variant="body1" align="center" paragraph>
              <br />
              <span style={{ fontSize: '1.25rem' }}>
                Re-X is a software that specializes in generating Word, Excel, PowerPoint, and PDF reports. With our seamless solution, you can elevate your client presentations with ease and efficiency, taking your reporting to the next level.
              </span>
            </Typography>
          </Grid>

          {/* Features Section */}
          <Grid item xs={12} sm={6} md={4}>
            <Paper sx={{ padding: 3, textAlign: 'center' }}>
              <Typography variant="h3" gutterBottom>
                🏎 Re-X seamlessly integrates with M365.
              </Typography>
              <Typography variant="body2">
                Collaborate effortlessly, whether across the hall or the globe.
              </Typography>
            </Paper>
          </Grid>

          <Grid item xs={12} sm={6} md={4}>
            <Paper sx={{ padding: 3, textAlign: 'center' }}>
              <Typography variant="h3" gutterBottom>
                🎨 A powerful, web-based Template Editor.
              </Typography>
              <Typography variant="body2">
                No additional software downloads needed.
              </Typography>
            </Paper>
          </Grid>

          <Grid item xs={12} sm={6} md={4}>
            <Paper sx={{ padding: 3, textAlign: 'center' }}>
              <Typography variant="h3" gutterBottom>
                📐 A one-stop solution for reporting.
              </Typography>
              <Typography variant="body2">
                Say goodbye to juggling multiple tools for diverse reports. Simplify with Re-X.
              </Typography>
            </Paper>
          </Grid>

          <Grid item xs={12} sm={6} md={4}>
            <Paper sx={{ padding: 3, textAlign: 'center' }}>
              <Typography variant="h3" gutterBottom>
                ⭐️ Smart automation with our REST-based approach.
              </Typography>
              <Typography variant="body2">
                Streamline your reporting effortlessly by seamlessly integrating with our services.
              </Typography>
            </Paper>
          </Grid>

          <Grid item xs={12} sm={6} md={4}>
            <Paper sx={{ padding: 3, textAlign: 'center' }}>
              <Typography variant="h3" gutterBottom>
                🚀 Cloud-native architecture designed for scale.
              </Typography>
              <Typography variant="body2">
                Built from the ground up to handle large scale operations with ease.
              </Typography>
            </Paper>
          </Grid>

          {/* Comparison Section */}
          <Grid item xs={12}>
            <Typography 
              variant="h3" 
              align="center" 
              gutterBottom 
              style={{ 
                marginTop: '1rem', 
                letterSpacing: '1px' 
              }}
            >
              Comparison of Reporting Tools:
            </Typography>
            <Grid container spacing={2}>
              <Grid item xs={12}>
                <Paper sx={{ padding: 3 }}>
                  <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                    <thead>
                      <tr style={{ backgroundColor: '#f4f4f4' }}>
                        <th style={{ fontSize: '1rem', padding: '8px', textAlign: 'center' }}>
                          Aspect
                        </th>
                        <th style={{ fontSize: '1rem', padding: '8px', textAlign: 'center' }}>
                          QlikSense + NPrinting
                        </th>
                        <th style={{ fontSize: '1rem', padding: '8px', textAlign: 'center' }}>
                          SmartDx
                        </th>
                        <th style={{ fontSize: '1rem', padding: '8px', textAlign: 'center' }}>
                          ReX
                        </th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Ecosystem
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Closed ecosystem, reliant on QlikSense for data
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Data can come from any JSON with any JSON schema
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Data can come from any JSON with any schema, databases, connectors to various BI tools.
                        </td>
                      </tr>
                      <tr>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          User Experience
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Intuitive UI to design templates (opens up the MS Office applications iframed within their desktop application).
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Web application with poor UI, steep learning curve.
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          UI accessible via MS Office desktop app and M365 web version.
                        </td>
                      </tr>
                      <tr>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Collaborative Editing
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Desktop application so Collaborative editing not possible
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Collaborative editing not supported
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Collaborative editing supported
                        </td>
                      </tr>
                      <tr>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Speed/Scalability
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Slow rendering (30 sec to 10 minutes)
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Very fast
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Very fast (10 sec to generate report with 600 charts, 400 tables, 100 pages)
                        </td>
                      </tr>
                      <tr>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Types of Reports
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Pixel-perfect reporting
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          Pixel-perfect reporting
                        </td>
                        <td style={{ fontSize: '0.875rem', padding: '8px', textAlign: 'center' }}>
                          All types of reports supported (PDF, XLSX, PPTX, DOCX, Custom Formats, etc.)
                        </td>
                      </tr>
                    </tbody>
                  </table>
                </Paper>
              </Grid>
            </Grid>
          </Grid>
        </Grid>
      </Container>
    </ThemeProvider>
  );
};

export default HomePage;
