import React from "react";
import Header from "./Header";
import Progress from "./Progress";
import TemplateBuilder from "./TemplateBuilder";
import { Modes, appMode } from "./../../stateManagement/modeSlice";
import { useSelector } from "react-redux";
import Templates from "./Templates";

export interface AppProps {
  title: string;
  isOfficeInitialized: boolean;
}

const App: React.FC<AppProps> = (props) => {
  const { title, isOfficeInitialized } = props;
  const nav = useSelector(appMode);

  if (!isOfficeInitialized) {
    return (
      <Progress
        title={title}
        logo={require("./../../../assets/icon-16.png")}
        message="Please sideload your addin to see app body."
      />
    );
  }

  return (
    <div className="ms-welcome">
      <Header />
      {nav.appMode === Modes.Templates ? <Templates /> : null}
      {nav.appMode === Modes.TemplateBuilder ? <TemplateBuilder /> : null}
    </div>
  );
};

export default App;
