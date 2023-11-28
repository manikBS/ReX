/* eslint-disable no-undef */
import App from "./components/App";
import { AppContainer } from "react-hot-loader";
import * as React from "react";
import * as ReactDOM from "react-dom";
import { ThemeProvider, createTheme } from "@mui/material";
import { Provider } from "react-redux";
import { store } from "./../stateManagement/store";
import { rexThemeSpec } from "./rexTheme.js";

const theme = createTheme(rexThemeSpec(Office.context.host));

let isOfficeInitialized = false;

const title = "ReX TDE";

const render = (Component) => {
  ReactDOM.render(
    <AppContainer>
      <ThemeProvider theme={theme}>
        <Provider store={store}>
          <Component title={title} isOfficeInitialized={isOfficeInitialized} />
        </Provider>
      </ThemeProvider>
    </AppContainer>,
    document.getElementById("container")
  );
};

/* Render application after Office initializes */
Office.onReady(() => {
  isOfficeInitialized = true;
  render(App);
});

if ((module as any).hot) {
  (module as any).hot.accept("./components/App", () => {
    const NextApp = require("./components/App").default;
    render(NextApp);
  });
}
