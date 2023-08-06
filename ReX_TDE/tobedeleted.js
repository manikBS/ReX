/* eslint-disable react/display-name */
import React, { useState } from "react";
import { v4 as uuidv4 } from "uuid";
import { Tree, TreeItem, TreeItemLayout } from "@fluentui/react-components/unstable";
import { makeStyles, shorthands, tokens, ToolbarButton, Select, Field, Input } from "@fluentui/react-components";
import { ArrowForward28Regular } from "@fluentui/react-icons";

const useStyles = makeStyles({
  propsTable: {
    "& td:first-child": {
      fontWeight: tokens.fontWeightSemibold,
    },
    "& td": {
      ...shorthands.padding(0, "30px", 0, 0),
    },
  },
});
function TreeViewWithMaterialUI(props) {
  const [selected, setSelected] = useState({
    selectedNodeName: null,
    selectedNodePath: null,
    nodeType: null,
    nodeFormat: null,
  });
  const [showConditions, setShowConditions] = useState(false);

  async function addTextToSelectedCell() {
    try {
      await Excel.run(async (context) => {
        const activeCell = context.workbook.getActiveCell();
        const uuid = uuidv4();
        let hyperlink = {
          textToDisplay: `<${selected.selectedNodeName}>`,
          screenTip: "Content Control",
          address: uuid,
        };
        activeCell.hyperlink = hyperlink;
        activeCell.format.font.color = "red";
        //        const originalXml = "<Reviewers xmlns='http://schemas.contoso.com/review/1.0'><Reviewer>Juan</Reviewer><Reviewer>Hong</Reviewer><Reviewer>Sally</Reviewer></Reviewers>";
        //        const customXmlPart = context.workbook.customXmlParts.add(originalXml);
        //        customXmlPart.load("id");

        await context.sync();

        // Store the XML part's ID in a setting.
        //        const settings = context.workbook.settings;
        //        settings.add("ContosoReviewXmlPartId", customXmlPart.id);
      });
    } catch (error) {
      console.error(error);
    }
  }

  const handleSelect = (nodeId, nodeType) => {
    console.log(nodeId);
    setSelected(
      Object.assign({}, selected, {
        selectedNodeName: nodeId,
        selectedNodePath: nodeId,
        nodeType: nodeType,
      })
    );
    setShowConditions(true);
  };

  const styles = useStyles();
  const Conditions = React.memo((props) => (
    <div role="tabpanel" aria-labelledby="Conditions">
      <table className={styles.propsTable}>
        <tbody>
          <tr>
            <td>Name</td>
            <td>
              <Field size="small">
                <Input
                  value={selected.selectedNodeName}
                  onChange={(e) => setSelected(Object.assign({}, selected, { selectedNodeName: e.target.value }))}
                />
              </Field>
            </td>
          </tr>
          <tr>
            <td>Path</td>
            <td>
              <Field size="small">
                <Input disabled value={selected.selectedNodePath} />
              </Field>
            </td>
          </tr>
          <tr>
            <td>PlaceHolderType</td>
            <td>
              <Select
                defaultValue={selected.nodeType}
                id="placeholdertype"
                size="small"
                onSelect={(e) => {
                  Object.assign({}, selected, {
                    nodeType: e.target.value,
                  });
                }}
              >
                <option value="Single">Single</option>
                <option value="Column">Column</option>
              </Select>
            </td>
          </tr>
          <tr>
            <td>Format</td>
            <td>
              <Field size="small">
                <Input placeholder="Enter Format" />
              </Field>
            </td>
          </tr>
          <tr>
            <td>ToDataType</td>
            <td>
              <Select id="todatatype" size="small">
                <option>int</option>
                <option>float</option>
                <option>string</option>
              </Select>
            </td>
          </tr>
        </tbody>
      </table>
      <ToolbarButton
        onClick={() => {
          addTextToSelectedCell().then();
        }}
        vertical
        appearance="primary"
        icon={<ArrowForward28Regular />}
      />
    </div>
  ));

  const isNodeNested = (node) => {
    if (Array.isArray(node)) {
      for (let index in node) {
        if (Array.isArray(node[index]) || typeof node[index] === "object") return true;
      }
      return false;
    } else if (typeof node === "object" && node !== null) {
      for (const [key, value] of Object.entries(node)) {
        if (Array.isArray(value) || typeof value === "object") return true;
      }
      return false;
    } else return false;
  };

  const renderTree = (node, path, key) => {
    if (Array.isArray(node)) {
      return (
        <TreeItem
          itemType="branch"
          key={path}
          nodeId={path}
          label={`${key}[${node.length}]`}
          //icon={<Folder color="action" />}
          onClick={() => {
            !isNodeNested(node) ? handleSelect(path, "Column") : "";
          }}
        >
          <TreeItemLayout>{`${key}[${node.length}]`}</TreeItemLayout>
          <Tree>
            {node.map((item, index) => (
              <React.Fragment key={`${path}[${index}]`}>
                {renderTree(item, `${path}[${index}]`, `${index}`)}
              </React.Fragment>
            ))}
          </Tree>
        </TreeItem>
      );
    } else if (typeof node === "object" && node !== null) {
      return (
        <TreeItem
          itemType="branch"
          key={path}
          nodeId={path}
          label={key}
          //icon={<Folder color="action" />}
          //onClick={() => {isNodeNested(node) ? "" : handleSelect(path)}}
        >
          <TreeItemLayout>{key}</TreeItemLayout>
          <Tree>
            {Object.entries(node).map(([k, v]) => (
              <React.Fragment key={`${path}.${k}`}>{renderTree(v, `${path}.${k}`, `${k}`)}</React.Fragment>
            ))}
          </Tree>
        </TreeItem>
      );
    } else {
      return (
        <TreeItem
          itemType="leaf"
          key={path}
          nodeId={path}
          label={`${key}`}
          //icon={<Description color="action" />}
          onClick={(event) => {
            handleSelect(path, "Single");
            event.preventDefault();
          }}
        >
          <TreeItemLayout>{key}</TreeItemLayout>
        </TreeItem>
      );
    }
  };

  return (
    <div>
      {props.data ? <Tree aria-label="Tree">{renderTree(props.data, "$", "$")}</Tree> : <p>Loading...</p>}
      {showConditions && <Conditions path={selected} />}
    </div>
  );
}
