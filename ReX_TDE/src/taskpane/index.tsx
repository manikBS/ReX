/* eslint-disable no-undef */
import App from "./components/App";
import { AppContainer } from "react-hot-loader";
import * as React from "react";
import * as ReactDOM from "react-dom";
import { ThemeProvider, createTheme } from "@mui/material";
import { Provider } from "react-redux";
import { store } from "./../stateManagement/store";

const theme = createTheme({
  spacing: 2,
  palette: {
    mode: "light",
  },
  shape: {
    borderRadius: 10,
  },
  typography: {
    fontSize: 12,
    button: {
      fontSize: "1rem",
    },
  },
  components: {
    MuiButton: {
      defaultProps: {
        size: "small",
      },
      styleOverrides: {
        root: {
          textTransform: "none",
          borderRadius: "0px",
        },
      },
    },
    MuiFilledInput: {
      defaultProps: {
        margin: "dense",
      },
    },
    MuiFormControl: {
      defaultProps: {
        margin: "dense",
      },
    },
    MuiFormHelperText: {
      defaultProps: {
        margin: "dense",
      },
    },
    MuiIconButton: {
      defaultProps: {
        size: "small",
      },
    },
    MuiInputBase: {
      defaultProps: {
        margin: "dense",
      },
      styleOverrides: {
        input: {
          paddingBottom: "2px",
          paddingTop: "1px",
          height: "1.2em",
        },
      },
    },
    MuiInputLabel: {
      defaultProps: {
        margin: "dense",
      },
    },
    MuiListItem: {
      defaultProps: {
        dense: true,
      },
    },
    MuiOutlinedInput: {
      defaultProps: {
        margin: "dense",
      },
    },
    MuiFab: {
      defaultProps: {
        size: "small",
      },
    },
    MuiTable: {
      defaultProps: {
        size: "small",
      },
    },
    MuiTextField: {
      defaultProps: {
        margin: "dense",
      },
      styleOverrides: {
        root: {
          display: "flex",
        },
      },
    },
    MuiToolbar: {
      defaultProps: {
        variant: "dense",
      },
    },
    MuiTab: {
      styleOverrides: {
        root: {
          textTransform: "none",
          padding: "5px",
          fontSize: "12px",
          minHeight: "fit-content",
        },
      },
    },
    MuiTabs: {
      styleOverrides: {
        scroller: {
          height: "fit-content",
        },
      },
    },
    MuiTableCell: {
      defaultProps: {
        size: "small",
        padding: "none",
      },
      styleOverrides: {
        root: {
          fontSize: "0.65rem",
        },
      },
    },
    MuiCard: {
      styleOverrides: {
        root: {
          borderRadius: "0px",
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          borderRadius: "0px",
        },
      },
    },
    MuiCardContent: {
      styleOverrides: {
        root: {
          paddingTop: "4px",
          paddingBottom: "4px",
          paddingLeft: "8px",
          paddingRight: "8px",
        },
      },
    },
    MuiCardActions: {
      styleOverrides: {
        root: {
          padding: 0,
          paddingLeft: "8px",
          paddingBottom: "4px",
        },
      },
    },
  },
});

/* global document, Office, module, require */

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
