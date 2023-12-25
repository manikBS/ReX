import React, { useState, useEffect } from "react";
import { ThemeProvider, createTheme } from "@mui/material";
import Header from "./Header";
import { rexThemeSpec } from "../rexTheme.js";
import Progress from "./Progress";
import TemplateBuilder from "./TemplateBuilder";
import { Modes, appMode } from "./../../stateManagement/modeSlice";
import { useSelector } from "react-redux";
import Templates from "./Templates";
import { Utilities, HostType, PlatformType } from '@microsoft/office-js-helpers';

export interface AppProps {
  title: string;
}

const App: React.FC<AppProps> = (props) => {
  const { title } = props;
  const theme = createTheme(rexThemeSpec(Office.context===undefined || Office.context.host===undefined
      ?"Web"
      :Office.context.host));;
  const nav = useSelector(appMode);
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
        logo={require("./../../../assets/icon-16.png")}
        message="Please sideload your addin to see app body."
      />
    );
  }

  return (
    <div className="ms-welcome">
      <ThemeProvider theme={theme}>
        <Header />
        {nav.appMode === Modes.Templates ? <Templates /> : null}
        {nav.appMode === Modes.TemplateBuilder ? <TemplateBuilder /> : null}
      </ThemeProvider>
    </div>
  );
};

export default App;

