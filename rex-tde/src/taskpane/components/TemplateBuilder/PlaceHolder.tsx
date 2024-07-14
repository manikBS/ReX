import React, { useState } from "react";
import {
  Card,
  CardActions,
  CardContent,
  IconButton,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableRow,
  TextField,
  Tooltip,
  Typography,
} from "@mui/material";
import ContentCopySharpIcon from "@mui/icons-material/ContentCopySharp";
import ContentPasteGoSharpIcon from "@mui/icons-material/ContentPasteGoSharp";
import { useDispatch, useSelector } from "react-redux";
import Fuse from "fuse.js"; // Import Fuse.js for fuzzy search
import { allPlaceholders, setCurrentSelectionField, PlaceholderType } from "../../../stateManagement/placeholdersSlice";
import OfficeInteropManager from "../../utils/officeFunctions";

interface IPlaceholderProps {
  readonly: boolean;
}

const PlaceHolder: React.FC<IPlaceholderProps> = ({ readonly }) => {
  const dispatch = useDispatch();
  const selectedPlaceholders: PlaceholderType[] = useSelector(allPlaceholders);
  const [searchQuery, setSearchQuery] = useState<string>(""); // State for search query
  const [filteredPlaceholders, setFilteredPlaceholders] = useState<PlaceholderType[]>(selectedPlaceholders); // State for filtered placeholders

  // Fuse.js configuration for fuzzy search
  const fuse = new Fuse(selectedPlaceholders, {
    keys: ["placeholderName", "jsonPath"], // Define keys to search on
    includeScore: true,
    threshold: 0.4, // Adjust the fuzzy search threshold as needed
  });

  // Function to update filtered placeholders based on search query
  const updateFilteredPlaceholders = (query: string) => {
    setSearchQuery(query);
    if (query.trim() === "") {
      setFilteredPlaceholders(selectedPlaceholders);
    } else {
      const results = fuse.search(query);
      setFilteredPlaceholders(results.map((result) => result.item));
    }
  };

  const handleSubmit = (placeholderName: String, action: "paste" | "copy") => {
    if (action === "paste") OfficeInteropManager().addTextInTemplate(placeholderName);
    else if (action === "copy") OfficeInteropManager().copyTextToClipboard(placeholderName);
  };

  const card = (pl: PlaceholderType) => {
    return (
      <Card variant="outlined" >
        <CardContent>
          <TableContainer>
            <Table>
              <TableBody>
                <TableRow>
                  <TableCell>Placeholder Name</TableCell>
                  <TableCell>
                    <TextField
                      onChange={(event) => dispatch(setCurrentSelectionField({ placeholderName: event.target.value }))}
                      variant="standard"
                      size="small"
                      disabled={readonly}
                      value={pl.placeholderName}
                      sx={{ marginTop: "0px", marginBottom: "2px" }}
                    />
                  </TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>JSON Path</TableCell>
                  <TableCell>
                    <TextField
                      onChange={(event) => dispatch(setCurrentSelectionField({ jsonPath: event.target.value }))}
                      variant="standard"
                      size="small"
                      disabled={readonly}
                      value={pl.jsonPath}
                      sx={{ marginTop: "0px", marginBottom: "2px" }}
                    />
                  </TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>Data Type</TableCell>
                  <TableCell>
                    <TextField
                      variant="standard"
                      size="small"
                      disabled
                      value={pl.dataType}
                      sx={{ marginTop: "0px", marginBottom: "2px" }}
                    />
                  </TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>Placeholder Type</TableCell>
                  <TableCell>
                    <TextField
                      variant="standard"
                      size="small"
                      disabled
                      value={pl.placeholderType}
                      sx={{ marginTop: "0px", marginBottom: "2px" }}
                    />
                  </TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>Format</TableCell>
                  <TableCell>
                    <TextField
                      onChange={(event) => dispatch(setCurrentSelectionField({ format: event.target.value }))}
                      variant="standard"
                      size="small"
                      disabled={readonly}
                      value={pl.format}
                      sx={{ marginTop: "0px", marginBottom: "2px" }}
                    />
                  </TableCell>
                </TableRow>
                <TableRow>
                  <TableCell>To Type</TableCell>
                  <TableCell>
                    <TextField
                      onChange={(event) => dispatch(setCurrentSelectionField({ toType: event.target.value }))}
                      variant="standard"
                      size="small"
                      disabled={readonly}
                      value={pl.toType}
                      sx={{ marginTop: "0px", marginBottom: "2px" }}
                    />
                  </TableCell>
                </TableRow>
              </TableBody>
            </Table>
          </TableContainer>
        </CardContent>
        <CardActions>
          <Tooltip title="Paste it in the template">
            <IconButton
              sx={{ verticalAlign: "bottom", padding: 0 }}
              onClick={() => handleSubmit(pl.placeholderName, "paste")}
            >
              <ContentPasteGoSharpIcon />
            </IconButton>
          </Tooltip>
          <Tooltip title="Copy to Clipboard">
            <IconButton
              sx={{ verticalAlign: "bottom", padding: 0 }}
              onClick={() => handleSubmit(pl.placeholderName, "copy")}
            >
              <ContentCopySharpIcon />
            </IconButton>
          </Tooltip>
        </CardActions>
      </Card>
    );
  };

  return (
    <>
      <div style={{ position: 'sticky', top: 0, background: 'white', zIndex: 1}}>
        <TextField style={{background: 'white'}}
          hiddenLabel
          onChange={(event) => updateFilteredPlaceholders(event.target.value)}
          placeholder="Search Placeholders"
          fullWidth
          variant="standard"
          size="small"
        />
      </div>
      {filteredPlaceholders.length > 0 ? (
        filteredPlaceholders.map((pl) => card(pl))
      ) : (
        <Typography variant="h6" sx={{ opacity: 0.6, position: "relative", top: "35%" }}>
          No matching placeholders found.
        </Typography>
      )}
    </>
  );
};

export default PlaceHolder;
