import React, { useState } from "react";
import Tabs from '@mui/material/Tabs';
import Tab from '@mui/material/Tab';
import TabPanel from '@mui/lab/TabPanel';
import TabContext from '@mui/lab/TabContext';
import TextField from '@mui/material/TextField';
import TreeViewWithMaterialUI from './TreeComp';

function SelectJsonFile(props) {
    const [fileName, setFileName] = useState("");

    const handleFileSelect = (event) => {
        const file = event.target.files[0];
        const reader = new FileReader();
        reader.onload = (event) => {
            const content = event.target.result;
            props.onJsonLoad(JSON.parse(content));
            setFileName(file.name);
        };
        reader.readAsText(file);
    };

    return (
        <div>
            <TextField
                label="Select a JSON file"
                value={fileName}
                InputProps={{ readOnly: true }}
                variant="outlined"
                onClick={() => {
                    document.getElementById("file-input").click();
                }}
            />
            <input
                type="file"
                id="file-input"
                style={{ display: "none" }}
                onChange={handleFileSelect}
            />
        </div>
    );
}

function JsonFetchTabs() {
    const [tabIndex, setTabIndex] = useState("0");
    const [data, setData] = useState({});

    const handleTabChange = (event, newValue) => {
        setTabIndex(newValue);
    };

    const loadJsonData = (json) => {
        setData(json);
    };

    return (
        <>
            <div>Choose Json Source</div>
            <TabContext value={tabIndex}>
                <Tabs onChange={handleTabChange}>
                    <Tab label="Local Storage" value="0" />
                    <Tab label="API" value="1" />
                    <Tab label="DataBase" value="2" />
                </Tabs>
                <TabPanel value="0">
                    <SelectJsonFile onJsonLoad={loadJsonData}/>
                </TabPanel>
                <TabPanel value="1">
                    <div>Enter URL here</div>
                </TabPanel>
                <TabPanel value="2">
                    <div>Enter URL here</div>
                    <div>Enter Query</div>
                </TabPanel>
            </TabContext>
            <TreeViewWithMaterialUI data={data} />
        </>
    );
}

export default JsonFetchTabs;