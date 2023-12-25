import * as React from "react";
import { useAuth0 } from '@auth0/auth0-react';
import { ThemeProvider, createTheme } from "@mui/material";
import Header from "../Header";
import { rexThemeSpec } from "../../rexTheme.js";

const theme = createTheme(rexThemeSpec("Web"));
const Auth: React.FC = () => {
    const { loginWithRedirect, user, isAuthenticated, isLoading, logout } = useAuth0();
    
    return (
        <ThemeProvider theme={theme}>
            <Header />
            {
                isAuthenticated && (
                    <>
                        <div>
                            <img src={user.picture} alt={user.name} />
                            <h2>{user.name}</h2>
                            <p>{user.email}</p>
                        </div>
                        <button onClick={() => logout()}>Log Out</button>
                    </>
                )
            }
            {
                !isAuthenticated && <button onClick={() => loginWithRedirect()}>Log In</button>
            }
        </ThemeProvider>
    );
}

export default Auth;
