import React, { useEffect, useState } from "react";
import {
  Box,
  Container,
  Divider,
  Grid,
  IconButton,
  InputAdornment,
  Switch,
  TextField,
  Typography,
  Button,
  Toolbar,
  Tooltip,
} from "@mui/material";
import ConstructionIcon from "@mui/icons-material/Construction";
import Schema from "../Schema";
import SchemaTree from "./SchemaTree";
import CurrentSelectionPlaceHolder from "./CurrentSelectionPlaceHolder";
import { nanoid } from "@reduxjs/toolkit";
import { useDispatch } from "react-redux";
import { addAllPlaceholders } from "../../../stateManagement/placeholdersSlice";
import OfficeInteropManager from "../../utils/officeFunctions";
import PlaceHolder from "./PlaceHolder";
import { generateRandomName } from "../../utils/randomUtils";
import Footer from "./Footer";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";
import ExpandLessIcon from "@mui/icons-material/ExpandLess";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";

interface ITemplateBuilderProps {}

export interface ISchemaDetails {
  schemaId: string;
  schemaName: string;
  schemaSource: { type: number; uri: string };
  schemaTree: object;
}

const TemplateBuilder: React.FC<ITemplateBuilderProps> = () => {
  const dispatch = useDispatch();
  const [templateName, setTemplateName] = useState(generateRandomName());
  const [schemaDetails, setSchemaDetails] = useState<ISchemaDetails>(null);
  const [showSelectedPlaceholders, setshowSelectedPlaceholders] = useState(false);
  const [isExpanded, setIsExpanded] = useState(false);
  const [authToken, setAuthToken] = useState("");
  const [isAuthenticated, setIsAuthenticated] = useState(false);

  useEffect(() => {
    (async () => {
      OfficeInteropManager().createRexTemplateSetting(nanoid());
      const sd = OfficeInteropManager().getSchemaDetailsFromSettings();
      if (sd !== null) {
        dispatch(addAllPlaceholders(sd.placeholders));
        setSchemaDetails({
          schemaId: sd.schemaId,
          schemaName: sd.schemaName,
          schemaSource: sd.schemaSource,
          schemaTree: sd.schemaTree,
        });
      }
    })();
  }, []);

  const updateSchemaDetails = (details) => {
    setSchemaDetails(details);
  };

  const handleNameChange = (event) => {
    setTemplateName(event.target.value);
  };

  const showPlaceholders = (event) => {
    setIsExpanded(false);
    setshowSelectedPlaceholders(event.target.checked);
  };

  const handleBackToLogin = () => {
    setIsAuthenticated(false);
    setAuthToken("");
  };

  if (!isAuthenticated) {
    return (
      <Container
        sx={{
          background: "white",
          display: "flex",
          flexDirection: "column",
          justifyContent: "center",
          alignItems: "center",
          height: "100vh",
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
        <Typography variant="body2" sx={{ lineHeight: 1.6 }}>
          After logging into the Rex UI, copy your authentication token and paste it below to proceed.{" "}
          <a
            href="https://d1ky8bh11jlyuq.cloudfront.net/#/dashboard"
            target="_blank"
            rel="noopener noreferrer"
            style={{ color: "#1976d2", textDecoration: "underline" }}
          >
            Access Rex UI here.
          </a>
        </Typography>
        <TextField
          label="Auth Token"
          variant="outlined"
          type="password"
          value={authToken}
          onChange={(e) => setAuthToken(e.target.value)}
          fullWidth
          sx={{ marginBottom: 2 }}
        />
        <Button
          variant="contained"
          color="primary"
          onClick={() => {
            setIsAuthenticated(true);
            localStorage.setItem("authToken", authToken);
          }}
        >
          Login
        </Button>
      </Container>
    );
  }

  return (
    <>
      <Container
        sx={{
          display: "flex",
          flexDirection: "column",
          height: "100vh",
          overflow: "hidden",
          bgcolor: "white",
        }}
      >
        {!isExpanded && (
          <Box
            sx={{
              position: "fixed",
              top: 0,
              left: 0,
              width: "100%",
              height: "100vh - 56px",
              background: "white",
              zIndex: 100,
              display: "flex",
              flexDirection: "column",
            }}
          >
            <Box sx={{ flexShrink: 0 }}>
              <Typography variant="caption" gutterBottom>
                Template Name
              </Typography>
              <Grid container spacing={2}>
                <Grid item xs={10}>
                  <TextField
                    id="template-name"
                    onChange={handleNameChange}
                    InputProps={{
                      startAdornment: (
                        <InputAdornment position="start">
                          <ConstructionIcon />
                        </InputAdornment>
                      ),
                    }}
                    variant="standard"
                    size="small"
                    value={templateName}
                  />
                </Grid>
              </Grid>
              <Divider variant="middle" />
              <Typography variant="caption" gutterBottom>
                Schema Binding
              </Typography>
              <Schema schemaDetails={schemaDetails} updateSchemaDetails={updateSchemaDetails} />
              <Divider variant="middle" />
            </Box>
            <Box sx={{ flexGrow: 1, marginBottom: "8px", height: "45vh" }}>
              <Typography variant="caption" gutterBottom>
                Schema Tree
              </Typography>
              <Box
                sx={{
                  height: "calc(45vh - 8px)",
                  overflowY: "auto",
                  background: "#f3f2f1",
                }}
              >
                <SchemaTree schemaDetails={schemaDetails} />
              </Box>
            </Box>
            <Divider variant="middle" />
            <Box sx={{ flexShrink: 0, height: "35vh" }}>
              <Grid container alignItems="center" justifyContent="space-between">
                <Typography variant="caption" gutterBottom>
                  Placeholders
                </Typography>
                <Grid item>
                  <Switch
                    size="small"
                    onChange={(event) => showPlaceholders(event)}
                    checked={showSelectedPlaceholders}
                  />
                  <IconButton onClick={() => setIsExpanded(true)}>
                    <ExpandLessIcon />
                  </IconButton>
                </Grid>
              </Grid>
              <Box
                sx={{
                  height: "calc(35vh - 8px)",
                  overflowY: "auto",
                  background: "#f3f2f1",
                }}
              >
                {showSelectedPlaceholders ? <PlaceHolder readonly /> : <CurrentSelectionPlaceHolder />}
              </Box>
            </Box>
          </Box>
        )}
        {isExpanded && (
          <Box
            sx={{
              position: "fixed",
              top: 0,
              left: 0,
              width: "100%",
              height: "100vh - 56px",
              background: "white",
              zIndex: 100,
              display: "flex",
              flexDirection: "column",
            }}
          >
            <Grid container alignItems="center" justifyContent="space-between" sx={{ padding: 2 }}>
              <Typography variant="caption" gutterBottom>
                Placeholders
              </Typography>
              <Grid item>
                <Switch
                  size="small"
                  onChange={(event) => showPlaceholders(event)}
                  checked={showSelectedPlaceholders}
                />
                <IconButton onClick={() => setIsExpanded(false)}>
                  <ExpandMoreIcon />
                </IconButton>
              </Grid>
            </Grid>
            <Box sx={{ flexGrow: 1, overflowY: "auto", background: "#f3f2f1" }}>
              <PlaceHolder readonly />
            </Box>
          </Box>
        )}
        <Toolbar
          sx={{
            position: "fixed",
            bottom: 0,
            left: 0,
            zIndex: 1000,
            bgcolor: "white",
            boxShadow: 2,
            display: "flex",
            justifyContent: "space-between",
            paddingX: 2,
            width: "100%",
          }}
        >
          <Box sx={{ display: "flex", width: "100%", alignItems: "center" }}>
            <Tooltip title="Back to upload auth token">
              <IconButton
                onClick={handleBackToLogin}
                sx={{
                  backgroundColor: "#ffffff",
                  "&:hover": {
                    backgroundColor: "#e0e0e0",
                  },
                  size: "small",
                }}
              >
                <ArrowBackIcon />
              </IconButton>
            </Tooltip>
            <Footer />
          </Box>
        </Toolbar>
      </Container>
    </>
  );
};

export default TemplateBuilder;
