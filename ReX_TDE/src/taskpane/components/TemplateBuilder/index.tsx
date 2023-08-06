import { Box, Container, Divider, Grid, InputAdornment, TextField, Typography } from "@mui/material";
import React, { useEffect, useState } from "react";
import ConstructionIcon from "@mui/icons-material/Construction";
import Schema from "../Schema";
import SchemaTree from "./SchemaTree";
import PlaceHolder from "./PlaceHolder";

interface ITemplateBuilderProps {}

interface ISchemaDetails {
  schemaId: String;
  schemaName: String;
  schemaSource: { type: number; uri: String };
  schemaTree: Object;
}

const TemplateBuilder: React.FC<ITemplateBuilderProps> = () => {
  const [templateName, setTemplateName] = useState("");
  const [schemaDetails, setSchemaDetails] = useState<ISchemaDetails>(null);

  useEffect(() => {
    //TODO: check the schemaid in the customxml file in the attached excel, if found fetch from the schemadetails list
  }, []);

  const updateSchemaDetails = (details) => {
    setSchemaDetails(details);
  };

  const handleNameChange = (event) => {
    setTemplateName(event.target.value);
  };
  return (
    <Container>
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
      <Box sx={{ height: "40vh", flexGrow: 1, overflowY: "auto" }}>
        <SchemaTree schemaDetails={schemaDetails} />
      </Box>
      <Divider variant="middle" />
      <Typography variant="caption" gutterBottom>
        Placeholders
      </Typography>
      <Box sx={{ height: "30vh", flexGrow: 1, overflowY: "auto" }}>
        <PlaceHolder />
      </Box>
    </Container>
  );
};

export default TemplateBuilder;
