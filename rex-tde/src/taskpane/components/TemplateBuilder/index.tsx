import { Box, Container, Divider, Grid, InputAdornment, Switch, TextField, Typography } from "@mui/material";
import React, { useEffect, useState } from "react";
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

  return (
    <>
      <Container sx={{ background:"white" }}>
        <div>
          <Typography variant="caption" gutterBottom>
            Template Name
          </Typography>
        </div>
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
        <Typography variant="caption" gutterBottom>
          Schema Tree
        </Typography>
        <Box sx={{ height: "45vh", flexGrow: 1, overflowY: "auto", background: "#f3f2f1" }}>
          <SchemaTree schemaDetails={schemaDetails} />
        </Box>
        <Divider variant="middle" />
        <Typography variant="caption" gutterBottom>
          Placeholders
        </Typography>
        <Switch
          size="small"
          onChange={(event) => setshowSelectedPlaceholders(event.target.checked)}
          checked={showSelectedPlaceholders}
        />
        <Box sx={{ height: "28vh", flexGrow: 1, overflowY: "auto", overflowX: "hidden", background: "#f3f2f1" }}>
          {showSelectedPlaceholders ? <PlaceHolder readonly /> : <CurrentSelectionPlaceHolder />}
        </Box>
        <Footer />
      </Container>
    </>
  );
};

export default TemplateBuilder;