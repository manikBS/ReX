import React from 'react';
import { AppBar, Toolbar, Typography, Button, Box, IconButton } from '@mui/material';
import { Link, useLocation } from 'react-router-dom';
import { SignedIn, SignedOut, SignInButton, SignUpButton, UserButton } from '@clerk/clerk-react';
import { useUser } from '@clerk/clerk-react';
import { LinkedIn, GitHub } from '@mui/icons-material';


const Header: React.FC = () => {
  const location = useLocation();
  const { user } = useUser();

  return (
    <>
      {location.pathname !== '/tde' && (
        <AppBar 
          position="sticky" 
          sx={{ 
            backgroundColor: '#fff', 
            boxShadow: 3, // adds elevation for a futuristic look
            color: '#333', // dark text color for contrast
            borderBottom: '1px solid #ddd', // subtle border for separation
          }}
        >
          <Toolbar>
            {/* Logo and Navigation Links */}
            <Box sx={{ display: 'flex', alignItems: 'center', flexGrow: 1, gap: 1 }}>
              <Typography
                variant="h6"
                component={Link}
                to="/home"
                sx={{
                  textDecoration: 'none',
                  color: '#333', // dark text for logo
                  fontWeight: 'bold',
                  fontSize: '1.5rem', // modern font size
                  letterSpacing: '1px',
                  '&:hover': {
                    color: '#007BFF', // hover color
                  },
                }}
              >
                <img src='rex.svg' alt="Logo" style={{ marginTop: '10px', marginRight: '50px', height: '2rem' }} />
              </Typography>
              <Button 
                color="inherit" 
                component={Link} 
                to="/home" 
                sx={{
                  fontSize: '1rem', 
                  '&:hover': {
                    color: '#007BFF', // hover effect
                    backgroundColor: 'rgba(0,123,255,0.1)', // soft hover background
                  },
                }}
              >
                Home
              </Button>
              <Button 
                color="inherit" 
                component={Link} 
                to="/dashboard" 
                sx={{
                  fontSize: '1rem',
                  '&:hover': {
                    color: '#007BFF',
                    backgroundColor: 'rgba(0,123,255,0.1)',
                  },
                }}
              >
                Dashboard
              </Button>
            </Box>

            <Box sx={{ display: 'flex', gap: 1 }}>
            <IconButton 
                component="a" 
                href="https://linkedin.comhttps://www.linkedin.com/company/99073957/admin/dashboard/" 
                target="_blank" 
                rel="noopener noreferrer"
                sx={{
                  color: '#0077B5',
                  '&:hover': {
                    color: '#005582',
                  },
                }}
              >
                <LinkedIn fontSize="medium" />
              </IconButton>
              <IconButton 
                component="a" 
                href="https://github.com/manikBS/ReX" 
                target="_blank" 
                rel="noopener noreferrer"
                sx={{
                  color: '#333',
                  '&:hover': {
                    color: '#000',
                  },
                }}
              >
                <GitHub fontSize="medium" />
              </IconButton>
              <Typography gutterBottom sx={{ marginRight: '1rem', marginBottom: '0rem', marginTop: '0.3rem' }}>
                Welcome{' '}
                <Box
                  component="span"
                  sx={{
                    color: 'grey',
                  }}
                >
                  {user?.fullName || 'Guest'}
                </Box>
              </Typography>
              
              <SignedOut>
                <SignInButton mode="modal">
                  <Button 
                    color="inherit" 
                    variant="outlined" 
                    sx={{
                      color: '#007BFF',
                      borderColor: '#007BFF',
                      '&:hover': {
                        backgroundColor: '#007BFF',
                        color: '#fff',
                      },
                    }}
                  >
                    Sign In
                  </Button>
                </SignInButton>
                <SignUpButton mode="modal">
                  <Button 
                    color="inherit" 
                    variant="contained" 
                    sx={{
                      backgroundColor: '#007BFF', 
                      color: '#fff',
                      '&:hover': {
                        backgroundColor: '#0056b3',
                      },
                    }}
                  >
                    Sign Up
                  </Button>
                </SignUpButton>
              </SignedOut>
              <SignedIn>
                <UserButton afterSignOutUrl="/home" />
              </SignedIn>
            </Box>
          </Toolbar>
        </AppBar>
      )}
    </>
  );
};

export default Header;
