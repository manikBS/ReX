/* eslint-disable no-undef */
import App from "./components/App";
import { AppContainer } from "react-hot-loader";
import * as React from "react";
import * as ReactDOM from "react-dom";
import { Provider } from "react-redux";
import { store } from "./../stateManagement/store";

const title = "ReX TDE";

const render = () => {
  ReactDOM.render(
    <AppContainer>
        <Provider store={store}>
            <App title='ReX TDE' />
        </Provider>
    </AppContainer>,
    document.getElementById("container")
  );
};

render();

if ((module as any).hot) {
  (module as any).hot.accept("./components/App", () => {
    const NextApp = require("./components/App").default;
    render();
  });
}
