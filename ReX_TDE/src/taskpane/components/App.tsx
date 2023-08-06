import React from "react";
import Header from "./Header";
import Progress from "./Progress";
import TemplateBuilder from "./TemplateBuilder";
import { Modes, appMode } from "./../../stateManagement/modeSlice";
import { useSelector } from "react-redux";
import Templates from "./Templates";

/* global console, Excel, require  */

export interface AppProps {
  title: string;
  isOfficeInitialized: boolean;
}

const App: React.FC<AppProps> = (props) => {
  const { title, isOfficeInitialized } = props;
  const nav = useSelector(appMode);

  const click = async () => {
    try {
      await Excel.run(async (context) => {
        /**
         * Insert your Excel code here
         */
        const range = context.workbook.getSelectedRange();

        // Read the range address
        range.load("address");

        // Update the fill color
        range.format.fill.color = "yellow";

        await context.sync();
        console.log(`The range address was ${range.address}.`);
      });
    } catch (error) {
      console.error(error);
    }
  };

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
