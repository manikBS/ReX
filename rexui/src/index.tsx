import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.tsx'
import { Provider } from "react-redux";
import { store } from "./stateManagement/store.tsx";

createRoot(document.getElementById('container')!).render(
  <StrictMode>
    <Provider store={store}>
      <App title='ReX TDE' />
    </Provider>
  </StrictMode>,
)


