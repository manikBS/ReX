import { configureStore } from "@reduxjs/toolkit";
import schemaDetailsReducer from "./schemaDetailsSlice";
import appModeReducer from "./modeSlice";

export const store = configureStore({
  reducer: {
    schemaDetails: schemaDetailsReducer,
    appMode: appModeReducer,
  },
});
