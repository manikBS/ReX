 const primaryColors = {
  [Office.HostType.Excel]: "#217346",
  [Office.HostType.PowerPoint]: "#B7472A",
  [Office.HostType.Word]: "#2B579A",
  "Web": "#2B579A"
};

export const rexThemeSpec = (host) => {
  return {
    spacing: 2,
    palette: {
      primary: {
        main: primaryColors[host],
      },
      background: {
        paper: "#f3f2f1"
      }
    },
    shape: {
      borderRadius: 0,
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
          padding: 0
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
            width: "100%",
            display: "flex",
            marginTop: "2px",
          },
        },
      },
      MuiToolbar: {
        defaultProps: {
          variant: "dense",
        },
        styleOverrides: {
          root: {
            borderRadius: "0px",
            height: "38px",
            minHeight: "30px",
          },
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
      MuiAccordion: {
        styleOverrides: {
          root: {
            borderRadius: 0, // Removes border-radius for all accordions
            '&:first-of-type': {
              borderTopLeftRadius: 0, // Ensures square edges for the first accordion
              borderTopRightRadius: 0,
            },
            '&:last-of-type': {
              borderBottomLeftRadius: 0, // Ensures square edges for the last accordion
              borderBottomRightRadius: 0,
            },
          },
        },
      },
      MuiAccordionSummary: {
        styleOverrides: {
          root: {
            borderBottom: '1px solid', // Adds a bottom border for separation
            marginLeft: '5px',
            marginBottom: 0,
            '&.Mui-expanded': {
              minHeight: '48px', // Adjust the height when expanded
            },
          },
          content: {
            margin: '12px 0', // Adjusts inner spacing
            '&.Mui-expanded': {
              margin: '12px 0',
            },
          },
        },
      },
      MuiAccordionDetails: {
        styleOverrides: {
          root: {
            margin: '16px', // Consistent padding for content
            backgroundColor: 'background.paper', // Ensure same background
          },
        },
      },
    },
  };
};
