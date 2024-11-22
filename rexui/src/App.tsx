import React, { useState, useEffect } from "react";
import { ThemeProvider, createTheme } from "@mui/material";
import { BrowserRouter, HashRouter, Navigate, Route, Routes } from 'react-router-dom';
import { rexThemeSpec } from "./rexTheme.js";
import Progress from "./taskpane/components/Progress.js";
import TemplateBuilder from "./taskpane/components/TemplateBuilder/index.js";
import Header from "./taskpane/components/Header.js";
import { RedirectToSignIn, SignedIn, SignedOut } from "@clerk/clerk-react";
import Home from "./Home.js";
import Dashboard from "./Dashboard.js";


const App: React.FC = () => {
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
        title={"ReX TDE"}
      />
    );
  }

  return (
    <div className="ms-welcome">
      <ThemeProvider theme={theme}>
        <HashRouter>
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
        </HashRouter>
      </ThemeProvider>
    </div>
  );
};

export default App;

