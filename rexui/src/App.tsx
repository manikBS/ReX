import React, { useState, useEffect } from "react";
import { ThemeProvider, createTheme } from "@mui/material";
import { BrowserRouter, Navigate, Route, Routes, useLocation } from 'react-router-dom';
import { rexThemeSpec } from "./rexTheme.js";
import Progress from "./taskpane/components/Progress.js";
import TemplateBuilder from "./taskpane/components/TemplateBuilder/index.js";
import logo from "./assets/logo-16.png";
import Header from "./taskpane/components/Header.js";
import { RedirectToSignIn, SignedIn, SignedOut } from "@clerk/clerk-react";
import { Dashboard } from "@mui/icons-material";
import Home from "./Home.js";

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
        <BrowserRouter>
          <Header />
          <Routes>
            <Route path="/home" element={<Home />} />
            <Route
              path="/dashboard"
              element={
                <>
                  <SignedIn>
                    <Dashboard />
                  </SignedIn>
                  <SignedOut>
                    <RedirectToSignIn />
                  </SignedOut>
                </>
              }
            />
            <Route
              path="/tde"
              element={
                <>
                  <SignedIn>
                    <TemplateBuilder />
                  </SignedIn>
                  <SignedOut>
                    <RedirectToSignIn />
                  </SignedOut>
                </>
              }
            />
            <Route path="/" element={<Navigate to="/home" replace />} />
          </Routes>
        </BrowserRouter>
      </ThemeProvider>
    </div>
  );
};

export default App;

