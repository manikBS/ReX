import React, { useState, useEffect } from "react";
import { ThemeProvider, createTheme } from "@mui/material";
import { HashRouter, Route, Routes } from 'react-router-dom';
import { rexThemeSpec } from "./rexTheme.js";
import Progress from "./taskpane/components/Progress.js";
import TemplateBuilder from "./taskpane/components/TemplateBuilder/index.js";
import logo from "./assets/logo-16.png";

export interface AppProps {
  title: string;
}

const App: React.FC<AppProps> = (props) => {
  const { title } = props;
  const theme = createTheme(rexThemeSpec(Office.context===undefined || Office.context.host===undefined
      ?"Web"
      :Office.context.host));;
  const [isOfficeInitialised, setIsOfficeInitialised] = useState(false);
  
  useEffect(()=>{
    Office.onReady(()=> {
      setIsOfficeInitialised(true);
    });
  })

  if (!isOfficeInitialised) {
    return (
      <Progress
        title={title}
        logo={logo}
        message="Please sideload your addin to see app body."
      />
    );
  }

  return (
    <div className="ms-welcome">
      <ThemeProvider theme={theme}>
        <HashRouter>
          <Routes>
            <Route path="/" element={<TemplateBuilder />} />
            <Route path="/builder" element={<TemplateBuilder />} />
          </Routes>
        </HashRouter>
      </ThemeProvider>
    </div>
  );
};

export default App;

