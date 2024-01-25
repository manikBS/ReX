/* eslint-disable no-undef */
import * as React from "react";
import { AppBar, Toolbar, Typography, Button } from "@mui/material";
import { Link } from 'react-router-dom';
import { Modes, setAppMode } from "../../stateManagement/modeSlice";
import { useDispatch } from "react-redux";

export interface HeaderProps {}

const pages = ["Templates", "Template Builder"];

const Header: React.FC<HeaderProps> = () => {
  const dipatch = useDispatch();
  const handleNavChange = (page) => {
    if (page === "Templates") dipatch(setAppMode(Modes.Templates));
    else if (page === "Template Builder") dipatch(setAppMode(Modes.TemplateBuilder));
  };

  return (
    <div>
      <AppBar position="static">
        <Toolbar>
          <img src={require("./../../../assets/logo-64.png")} alt="Logo" style={{ height: 30, marginRight: 16 }} />
          <Typography variant="h6" component="div" sx={{ flexGrow: 1, maxWidth: "fit-content" }}>
            ReX
          </Typography>
          {pages.map((page) => (
            <Button key={page} onClick={() => handleNavChange(page)} sx={{ my: 2, color: "white", display: "block" }}>
              {page}
            </Button>
          ))}
          <Link to="/auth">Auth</Link>
        </Toolbar>
      </AppBar>
    </div>
  );
};

export default Header;
