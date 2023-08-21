import { createSlice } from "@reduxjs/toolkit";

export const enum Modes {
  Templates = 0,
  TemplateBuilder = 1,
}

const initialState = {
  appMode: Modes.TemplateBuilder,
};

const appModeSlice = createSlice({
  name: "appMode",
  initialState,
  reducers: {
    setAppMode: (state, action) => {
      state.appMode = action.payload;
    },
  },
});

export const appMode = (state) => state.appMode;

export const { setAppMode } = appModeSlice.actions;

export default appModeSlice.reducer;
