import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './src/App.tsx'
import { Provider } from "react-redux";
import { store } from "./src/stateManagement/store.tsx";
import { ClerkProvider } from '@clerk/clerk-react';
import React from 'react';

createRoot(document.getElementById('container')!).render(
  <StrictMode>
    <ClerkProvider publishableKey="pk_test_c3dlZXBpbmctYm9hLTMuY2xlcmsuYWNjb3VudHMuZGV2JA">
      <Provider store={store}>
        <App />
      </Provider>
    </ClerkProvider>
  </StrictMode>,
)


