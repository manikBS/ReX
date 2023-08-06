import { configureStore } from "@reduxjs/toolkit";
import schemaDetailsReducer from "./schemaDetailsSlice";
import appModeReducer from "./modeSlice";
import placeholderDetailsReducer from "./placeholdersSlice";

export const store = configureStore({
  reducer: {
    schemaDetails: schemaDetailsReducer,
    appMode: appModeReducer,
    placeholderDetails: placeholderDetailsReducer,
  },
});
