import * as React from "react";

export interface ProgressProps {
  title: string;
}

export default class Progress extends React.Component<ProgressProps> {
  render() {
    const { title } = this.props;

    return (
      <section className="ms-welcome__progress ms-u-fadeIn500">
        <img width="90" height="90" src='logo-16.png' alt={title} title={title} />
        <h1 className="ms-fontSize-su ms-fontWeight-light ms-fontColor-neutralPrimary">{title}</h1>
      </section>
    );
  }
}
