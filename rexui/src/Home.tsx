import React from 'react';
import {
  Container,
  Typography,
  Grid,
  Paper,
  Box,
  Avatar,
  Link,
  Button,
  Divider,
  TextField,
} from '@mui/material';
import { createTheme, ThemeProvider, CssBaseline } from '@mui/material';
import { 
  CloudQueue, 
  AutoAwesome, 
  IntegrationInstructions, 
  DesignServices, 
  Report 
} from '@mui/icons-material';
import Instructions from './Instructions';

// Custom Theme
const theme = createTheme({
  typography: {
    fontFamily: '"Poppins", sans-serif',
    h1: {
      fontFamily: '"Caveat", cursive',
      fontSize: '2.5rem', // Reduced font size
      color: '#333',
    },
    h2: {
      fontSize: '1.8rem', // Slightly smaller
      fontWeight: 'bold',
      color: '#444',
    },
    h3: {
      fontSize: '1.3rem', // Adjusted for readability
      fontWeight: 'bold',
    },
    body1: {
      fontSize: '1rem',
      color: '#555',
    },
    body2: {
      fontSize: '0.9rem',
      color: '#666',
    },
  },
  palette: {
    primary: {
      main: '#007BFF',
    },
    secondary: {
      main: '#FF6F61',
    },
  },
});

const HomePage: React.FC = () => {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Container maxWidth="lg">
        {/* Hero Section */}
        <Box
          sx={{
            textAlign: 'center',
            my: 6,
            py: 8,
            backgroundSize: 'contain',
            backgroundRepeat: 'no-repeat',
            backgroundPosition: 'center',
          }}
        >
          <Box sx={{ 
            width: 200, 
            height: 120, 
            mx: 'auto', 
            mb: 2, 
            overflow: 'hidden', 
          }}>
            <img
              src="/rex-logo.png" // Square logo or image path
              alt="Re-X Logo"
              style={{ width: '100%', height: '100%', objectFit: 'cover' }}
            />
          </Box>
          <Typography variant="h1" gutterBottom>
            Extending Reporting Capabilities Beyond Limits
          </Typography>
          <Typography variant="body1" sx={{ mx: 'auto', maxWidth: 800 }}>
            Welcome to Re-X, the premier platform for transforming your business reporting process. Our innovative software facilitates seamless creation of professional-grade Word, Excel, PowerPoint, and PDF reports. Whether for internal stakeholders or external clients, Re-X empowers you to present information with unmatched clarity and sophistication, ensuring your success in the competitive marketplace.
          </Typography>
        </Box>

        {/* Features Section */}
        <Typography variant="h2" align="center" gutterBottom>
          Our Distinctive Features
        </Typography>
        <Typography variant="body1" align="center" sx={{ mx: 'auto', maxWidth: 900, mb: 4 }}>
          Re-X is designed to provide unparalleled reporting solutions tailored to meet diverse organizational needs. Each feature has been carefully crafted to ensure enhanced productivity, superior user experience, and seamless adaptability.
        </Typography>
        <Grid container spacing={4} justifyContent="center">
          {[
            {
              title: 'Seamless Microsoft 365 Integration',
              description:
                'Collaborate effortlessly across teams and geographies with our deep integration into the Microsoft 365 suite. Enjoy unmatched synergy between your data sources and reporting tools.',
              icon: <IntegrationInstructions fontSize="large" color="primary" />,
            },
            {
              title: 'Advanced Template Editing',
              description:
                'Utilize our robust, template editor to design visually compelling reports. Save time and resources with intuitive editing capabilities, requiring no additional software installation.',
              icon: <DesignServices fontSize="large" color="primary" />,
            },
            {
              title: 'Comprehensive Reporting Capabilities',
              description:
                'Eliminate the hassle of managing multiple tools. Re-X consolidates reporting functionalities, enabling you to generate all types of reports, from analytical dashboards to operational summaries.',
              icon: <Report fontSize="large" color="primary" />,
            },
            {
              title: 'Intelligent Automation',
              description:
                'Leverage the power of automation to simplify repetitive tasks. With our REST-based system, Re-X ensures efficient report generation without compromising on quality or accuracy.',
              icon: <AutoAwesome fontSize="large" color="primary" />,
            },
            {
              title: 'Scalable Cloud-Native Infrastructure',
              description:
                'Built on modern cloud architecture, Re-X is optimized to handle large-scale operations effortlessly. Whether processing extensive datasets or delivering intricate visualizations, scalability is at the core of our solution.',
              icon: <CloudQueue fontSize="large" color="primary" />,
            },
          ].map((feature, index) => (
            <Grid item xs={12} sm={6} md={4} key={index}>
              <Paper
                sx={{
                  p: 3,
                  textAlign: 'center',
                  boxShadow: '0px 5px 15px rgba(0,0,0,0.1)',
                  '&:hover': {
                    transform: 'scale(1.05)',
                    transition: '0.3s',
                  },
                }}
              >
                <Box sx={{ mb: 2, display: 'flex', justifyContent: 'center' }}>
                    {feature.icon}
                  </Box>
                <Typography variant="h3" gutterBottom>
                  {feature.title}
                </Typography>
                <Typography variant="body2">{feature.description}</Typography>
              </Paper>
            </Grid>
          ))}
        </Grid>
        <Instructions />
        {/* Comparison Section */}
        <Box sx={{ my: 6 }}>
          <Typography
            variant="h2"
            align="center"
            gutterBottom
            sx={{ mb: 4 }}
          >
            Comprehensive Comparison of Reporting Tools
          </Typography>
          <Typography variant="body1" sx={{ mx: 'auto', maxWidth: 900, mb: 4 }}>
            To illustrate the advantages of Re-X, we present a comparative analysis against other leading reporting tools. This detailed comparison underscores our commitment to delivering superior performance, unmatched flexibility, and a streamlined user experience.
          </Typography>
          <Paper sx={{ p: 4, overflowX: 'auto' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ backgroundColor: '#f4f4f4' }}>
                  {['Aspect', 'QlikSense + NPrinting', 'SmartDx', 'ReX'].map(
                    (header, index) => (
                      <th
                        key={index}
                        style={{
                          padding: '10px',
                          fontSize: '1rem',
                          textAlign: 'center',
                        }}
                      >
                        {header}
                      </th>
                    )
                  )}
                </tr>
              </thead>
              <tbody>
                {[
                  [
                    'Ecosystem',
                    'Closed ecosystem, reliant on QlikSense for data',
                    'Limited to structured data from predefined sources',
                    'Supports diverse data sources, including JSON, databases, and BI connectors',
                  ],
                  [
                    'User Experience',
                    'Desktop-based, reliant on outdated interfaces',
                    'Complex and slow learning curve',
                    'Seamless integration with MS Office desktop and web environments',
                  ],
                  [
                    'Collaborative Editing',
                    'Unsupported',
                    'Unsupported',
                    'Fully supported, enabling real-time collaboration',
                  ],
                  [
                    'Speed and Scalability',
                    'Variable, dependent on system resources',
                    'Fast but lacks multi-threaded support',
                    'Optimized for large-scale reporting, delivering rapid performance',
                  ],
                  [
                    'Report Types',
                    'Supports all major formats, including PDFs, Excel, PowerPoint, and Word',
                    'Focused only on PDFs',
                    'Supports all major formats, including PDFs, Excel, PowerPoint, and Word',
                  ],
                ].map((row, rowIndex) => (
                  <tr key={rowIndex}>
                    {row.map((cell, cellIndex) => (
                      <td
                        key={cellIndex}
                        style={{
                          padding: '10px',
                          fontSize: '0.875rem',
                          textAlign: 'center',
                          border: '1px solid #ddd',
                        }}
                      >
                        {cell}
                      </td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </Paper>
        </Box>

        <Box sx={{ my: 6, py: 4, backgroundColor: '#f4f9ff', borderRadius: 2 }}>
          <Typography variant="h2" align="center" gutterBottom>
            Contact Us
          </Typography>
          <Divider sx={{ mb: 4, mx: 'auto', width: '10%', backgroundColor: '#007BFF' }} />
          <Typography variant="body1" align="center" sx={{ mb: 4 }}>
            Have any questions or need support? Feel free to reach out to us.
          </Typography>
          <Grid container spacing={4} justifyContent="center">
            <Grid item xs={12} sm={8} md={6}>
              <Paper sx={{ p: 3 }}>
                <Box component="form" noValidate autoComplete="off">
                  <TextField
                    label="Name"
                    variant="outlined"
                    fullWidth
                    sx={{ mb: 2 }}
                  />
                  <TextField
                    label="Email"
                    type="email"
                    variant="outlined"
                    fullWidth
                    sx={{ mb: 2 }}
                  />
                  <TextField
                    label="Message"
                    multiline
                    rows={4}
                    variant="outlined"
                    fullWidth
                    sx={{ mb: 2 }}
                  />
                  <Button variant="contained" color="primary" fullWidth>
                    Submit
                  </Button>
                </Box>
              </Paper>
            </Grid>
          </Grid>
        </Box>

        {/* Footer */}
        <Box sx={{ textAlign: 'center', py: 4, backgroundColor: '#f8f8f8' }}>
          <Typography variant="body2" sx={{ mb: 1 }}>
            © 2024 Re-X. All rights reserved.
          </Typography>
          <Link href="/privacy" underline="hover" sx={{ mx: 1 }}>
            Privacy Policy
          </Link>
          <Link href="/terms" underline="hover" sx={{ mx: 1 }}>
            Terms of Service
          </Link>
          <Typography variant="body2" sx={{ mt: 1 }}>
            Empowering businesses with cutting-edge reporting solutions.
          </Typography>
        </Box>
      </Container>
    </ThemeProvider>
  );
};

export default HomePage;
