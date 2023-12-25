import { Box, Tabs, Tab, Button, TextField, InputAdornment, Container, Divider, Grid } from "@mui/material";
import React, { ChangeEventHandler, useRef, useState } from "react";
import { nanoid } from "@reduxjs/toolkit";
import ConstructionIcon from "@mui/icons-material/Construction";
import SettingsSuggestIcon from "@mui/icons-material/SettingsSuggest";
import StackedBarChartIcon from "@mui/icons-material/StackedBarChart";
import FileUploadIcon from "@mui/icons-material/FileUpload";
import CloudDoneIcon from "@mui/icons-material/CloudDone";
import SchemaIcon from "@mui/icons-material/Schema";
import GenerateSchema from "generate-schema";
import OfficeInteropManager from "../../utils/officeFunctions";
import { generateRandomName } from "../../utils/randomUtils";

interface ISchemaFormProps {
  schemaDetails: {
    schemaId: string;
    schemaName: string;
    schemaSource: { type: number; uri: string };
    schemaTree: object;
  };
  updateSchemaDetails: (schemaDetails: ISchemaFormProps["schemaDetails"]) => void;
}
interface IInferFromJsonProps {
  handleFileChange: ChangeEventHandler<HTMLInputElement>;
  selectedFile;
}
interface IJsonSchemaProps {
  handleFileChange: ChangeEventHandler<HTMLInputElement>;
  selectedFile;
}
interface IRedashProps {}

const SchemaForm: React.FC<ISchemaFormProps> = ({ schemaDetails, updateSchemaDetails }) => {
  const updateMode = schemaDetails ? true : false;
  const [schemaName, setSchemaName] = useState(updateMode ? schemaDetails.schemaName : generateRandomName());
  const [activeTab, setActiveTab] = useState(updateMode ? schemaDetails.schemaSource.type : 0);
  const [schemaTree, setSchemaTree] = useState(updateMode ? schemaDetails.schemaTree : null);
  const [selectedFile, setSelectedFile] = useState(updateMode ? schemaDetails.schemaSource.uri : "");

  const createSchema = () => {
    console.log(schemaTree);
    var schemaId = updateMode ? schemaDetails.schemaId : nanoid();
    var sd = {
      schemaId,
      schemaName,
      schemaSource: { type: activeTab, uri: selectedFile },
      schemaTree,
    };
    OfficeInteropManager().createRexSchemaBinding(sd);
    updateSchemaDetails(sd);
  };

  const handleTabChange = (_event, newValue) => {
    setActiveTab(newValue);
  };

  const handleNameChange = (event) => {
    setSchemaName(event.target.value);
  };

  const handleFileChange: ChangeEventHandler<HTMLInputElement> = (event) => {
    const file = event.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = (event) => {
      try {
        const content = JSON.parse(event.target.result + "");
        setSchemaTree(GenerateSchema.json("root", content));
        setSelectedFile(file.name);
      } catch (error) {
        // eslint-disable-next-line no-undef
        console.error("Error parsing JSON file:", error);
      }
    };
    reader.readAsText(file);
  };

  return (
    <Container>
      <Grid container spacing={2}>
        <Grid item xs={10}>
          <TextField
            id="input-with-icon-textfield"
            label="Schema Name"
            onChange={handleNameChange}
            InputProps={{
              startAdornment: (
                <InputAdornment position="start">
                  <SchemaIcon />
                </InputAdornment>
              ),
            }}
            variant="standard"
            size="small"
            value={schemaName}
          />
        </Grid>
      </Grid>
      <Divider variant="middle" />
      <Grid container>
        <Tabs
          value={activeTab}
          onChange={handleTabChange}
          indicatorColor="primary"
          textColor="primary"
          scrollButtons="auto"
          variant="scrollable"
          sx={{ height: "10px" }}
        >
          <Tab icon={<ConstructionIcon />} iconPosition="start" label="Infer from JSON"></Tab>
          <Tab icon={<SettingsSuggestIcon />} iconPosition="start" label="JSON Schema" />
          <Tab icon={<StackedBarChartIcon />} iconPosition="start" label="Redash" />
        </Tabs>
      </Grid>
      <Grid container>
        {activeTab === 0 && <InferFromJson handleFileChange={handleFileChange} selectedFile={selectedFile} />}
        {activeTab === 1 && <JsonSchema handleFileChange={handleFileChange} selectedFile={selectedFile} />}
        {activeTab === 2 && <RedashSchema />}
      </Grid>
      <Divider variant="middle" />

      <Button variant="contained" color="primary" sx={{ ml: 2, marginTop: 2 }} onClick={createSchema}>
        {updateMode ? "Update" : "Create"}
      </Button>
    </Container>
  );
};

const InferFromJson: React.FC<IInferFromJsonProps> = (props) => {
  const fileInputRef = useRef(null);
  const handleTextFieldClick = () => {
    fileInputRef.current.click(); // Manually trigger the file selection dialog
  };
  return (
    <Box mt={2}>
      <input ref={fileInputRef} type="file" onChange={props.handleFileChange} style={{ display: "none" }} />
      <TextField
        label="Upload JSON File"
        value={props.selectedFile ? props.selectedFile : ""}
        onClick={handleTextFieldClick}
        InputProps={{
          readOnly: true,
          startAdornment: (
            <InputAdornment position="start">
              <FileUploadIcon />
            </InputAdornment>
          ),
        }}
        variant="standard"
        size="small"
      />
    </Box>
  );
};

const JsonSchema: React.FC<IJsonSchemaProps> = (props) => {
  const fileInputRef = useRef(null);
  const handleTextFieldClick = () => {
    fileInputRef.current.click(); // Manually trigger the file selection dialog
  };
  return (
    <Box mt={2}>
      <input ref={fileInputRef} type="file" onChange={props.handleFileChange} style={{ display: "none" }} />
      <TextField
        label="Upload JSON Schema File"
        value={props.selectedFile ? props.selectedFile : ""}
        onClick={handleTextFieldClick}
        InputProps={{
          readOnly: true,
          startAdornment: (
            <InputAdornment position="start">
              <FileUploadIcon />
            </InputAdornment>
          ),
        }}
        variant="standard"
        size="small"
      />
    </Box>
  );
};

const RedashSchema: React.FC<IRedashProps> = () => {
  return (
    <Box mt={2}>
      <TextField
        label="Add Redash URL"
        InputProps={{
          readOnly: true,
          startAdornment: (
            <InputAdornment position="start">
              <CloudDoneIcon />
            </InputAdornment>
          ),
        }}
        variant="standard"
        size="small"
      />
    </Box>
  );
};

export default SchemaForm;
