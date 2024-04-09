<p align="center">
<picture width="500" align="center">
  <source
    media="(prefers-color-scheme: dark)"
    src="https://github.com/manikBS/ReX/raw/master/re-x.png"
    alt="ReX logo"
  />
  <img
    src="https://github.com/manikBS/ReX/raw/master/re-x.png"
    alt="ReX logo"
  />
</picture>
</p>

<p align="center">
  <a href="https://hub.docker.com/repository/docker/manikbs/rex/general">
    <img src="https://badgen.net/docker/pulls/manikbs/rex?icon=docker" alt="docker badge">
  </a>
  <a href="https://github.com/manikBS/ReX">
    <img src="https://badgen.net/github/forks/manikBS/ReX?icon=github" alt="github fork badge">
  </a>
</p>

⚡️ Extending the Reporting Capabilities...

## Why ReX?

Re-X is a software that specializes in generating Word, Excel, PowerPoint, and PDF reports. With our seamless solution, you can elevate your client presentations with ease and efficiency, taking your reporting to the next level.

Re-X provides:

- 🏎 Re-X seamlessly integrates with M365. Collaborate effortlessly, whether across the hall or the globe.
- 🎨 A powerful, web-based **Template Editor** for report templating—no additional software downloads needed.
- 📐 A one-stop solution for reporting. Say goodbye to juggling multiple tools for diverse reports. Simplify with Re-X.
- ⭐️ Smart automation with our REST-based approach. Streamline your reporting effortlessly by seamlessly integrating with our services.
- 🚀 A **cloud-native architecture** designed from the ground up for scale

Comparison of Reporting Tools:

| Aspect                  | QlikSense + Nprinting                                                                                                                                                                      | SmartDx                                                                 | ReX                                                                                                                                                                                                                           |
|:------------------------|:-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|:------------------------------------------------------------------------|:------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Ecosystem`             | Closed ecosystem, reliant on QlikSense for data                                                                                                                                            | Data can come from any JSON with any JSON schema                        | Data can come from any JSON with any <br/>&#8226; JSON schema,<br/>&#8226; databases,<br/>&#8226; connectors to various BI tools.<br/> &#8226; Very light weight software. easy to onboard(for simple and complex use cases). |
| `User Experience`       | &#8226; Intuitive ui to design templates(opens up the ms office applications iframed within their desktop application). <br/>&#8226; So user familiar with ms office can easily create templates. | &#8226; Web application with poor UI<br/> &#8226; Steep learning curve. | UI accessible via MS Office desktop app and M365 web version                                                                                                                                                                  |
| `Collabarative Editing`  | Desktop application so Collaborative editing not possible                                                                                                                                  | Collaborative editing not supported                                     | Collaborative editing supported                                                                                                                                                                                               |
| `Speed/Scalability`     | Slow rendering (30 sec to 10 minutes)                                                                                                                                                      | Very fast                                                               | Very fast (10 sec to generate report with 600 charts, 400 tables, 100 pages)                                                                                                                                                            |
| `Types of Reports`      | Pixel-perfect reporting                                                                                                                                                                    | Pixel-perfect reporting                                                 | All types of reports supported (PDF, XLSX, PPTX, DOCX) with future scope for pixel-perfect reporting                                                                                                                          |

```mermaid
graph TD;
    style C fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style D fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style E fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style G fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style H fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style F fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style L fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style M fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style N fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style O fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style P fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style Y fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    style Z fill:#6FB1FC,stroke:#333,stroke-width:2px,stroke-dasharray: 5 5;
    
    subgraph "Database/Messaging Layer"
        Y[Database] 
        H[Messaging Layer]
    end
    
    subgraph "Rendering Engine"
        D[Calculation Engine] --> E[Parser]
        E --> F[Report Builder
        XLSX/PPTX/PDF/DOCX]
        F --> G[File Converter]
        G --> Y
        G --> H
    end

    subgraph "Data Transform Layer"
        C[Data Transformation Engine] --> D
    end

    subgraph "Data Ingestion Layer"
        L[BI Tools] --> C
        Z[JSON] --> C
        N[Power BI] --> L
        O[Redash] --> L
        P[Superset] --> L
    end
    M[UI/Dashboard] --> C
    H --> M 
```
## ReX Ppt/Pdf generation overview
https://github.com/manikBS/ReX/assets/32429285/6b5a837b-ab3a-47dc-bed9-c8bd91cf27ee

## ReX Excel generation overview
https://github.com/manikBS/ReX/assets/32429285/aa51a37d-77cb-4c12-9a19-7b4a419a285e

## ReX TDE
<img width="261" alt="Screenshot 2024-02-13 203506" src="https://github.com/manikBS/ReX/assets/32429285/71ed512a-54eb-469a-92a2-b3351a39a9c7">

## Contributing

### Minimum Requirements
- NodeJs 12.x+
- Runs on any OS
- Microsoft Office Suite or M365

### Quick Setup: Dev environment

In order to spin up a development environment, you need to start the front end and the backend as follows:

#### Frontend quick setup

The following command will install the Javascript dependencies:

```
$ npm install
```

To build and run without watching changes:

```
$ npm run dev-server
```

#### Backend  quick setup

In order to run the backend, you'll need to build the drivers first, and then start the backend:

```
$ docker build . -t [tag] -f /path/to/Dockerfile
$ docker run -d tag
```

### Interested in contributing?
Contact us to find resources around contributing along with a detailed guide on
how to set up a development environment.
