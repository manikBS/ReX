import React, { useState, useEffect } from 'react';
import { makeStyles } from '@mui/styles';
import TreeView from '@mui/lab/TreeView';
import TreeItem from '@mui/lab/TreeItem';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import { Folder, Description } from "@mui/icons-material";
import { v4 as uuidv4 } from 'uuid';

const useStyles = makeStyles({
    root: {
        flexGrow: 1,
        maxWidth: 400,
    },
});

function TreeViewWithMaterialUI(props) {
    const classes = useStyles();
    const [selected, setSelected] = useState([]);

    async function addTextToSelectedCell(text) {
        try {
            await Excel.run(async (context) => {
                const activeCell = context.workbook.getActiveCell();
                const uuid = uuidv4();
                let hyperlink = {
                    textToDisplay: text,
                    screenTip: "Content Control",
                    address: uuid
                }
                activeCell.hyperlink = hyperlink;
                activeCell.format.font.color = "red";
//        const originalXml = "<Reviewers xmlns='http://schemas.contoso.com/review/1.0'><Reviewer>Juan</Reviewer><Reviewer>Hong</Reviewer><Reviewer>Sally</Reviewer></Reviewers>";
//        const customXmlPart = context.workbook.customXmlParts.add(originalXml);
//        customXmlPart.load("id");

                await context.sync();

                // Store the XML part's ID in a setting.
//        const settings = context.workbook.settings;
//        settings.add("ContosoReviewXmlPartId", customXmlPart.id);
                console.log("Link added to selected cell successfully.");
            });
        } catch (error) {
            console.error(error);
        }
    }

    const handleSelect = (nodeId) => {
        console.log(nodeId);
        addTextToSelectedCell(`<${nodeId}>`);
        setSelected(nodeId);
    };

    const isNodeNested = (node) => {
        if (Array.isArray(node)) {
            for (let index in node) {
                if(Array.isArray(node[index]) || typeof node[index] === "object")
                    return true;
            };
            return false;
        }else if (typeof node === "object" && node !== null) {
            for (const [key, value] of Object.entries(node)) {
                if(Array.isArray(value) || typeof value === "object")
                    return true;
            };
            return false;
        }else
            return false;
    };

    const renderTree = (node, path, key) => {
        if (Array.isArray(node)) {
            return (
                <TreeItem
                    key={path}
                    nodeId={path}
                    label={`${key}[${node.length}]`}
                    icon={<Folder color="action" />}
                    onClick={() => {isNodeNested(node) ? "" : handleSelect(path)}}
                >
                    {node.map((item, index) => (
                        <React.Fragment key={`${path}[${index}]`}>
                            {renderTree(item, `${path}[${index}]`, `${index}`)}
                        </React.Fragment>
                    ))}
                </TreeItem>
            );
        } else if (typeof node === "object" && node !== null) {
            return (
                <TreeItem
                    key={path}
                    nodeId={path}
                    label={key}
                    icon={<Folder color="action" />}
                    onClick={() => {isNodeNested(node) ? "" : handleSelect(path)}}
                >
                    {Object.entries(node).map(([k, v]) => (
                        <React.Fragment key={`${path}.${k}`}>
                            {renderTree(v, `${path}.${k}`, `${k}`)}
                        </React.Fragment>
                    ))}
                </TreeItem>
            );
        } else {
            return (
                <TreeItem
                    key={path}
                    nodeId={path}
                    label={`${key}`}
                    icon={<Description color="action" />}
                    onClick={() => handleSelect(path)}
                />
            );
        }
    };

    return (
        <div className={classes.root}>
            {props.data ? (
                <TreeView
                    defaultCollapseIcon={<ExpandMoreIcon />}
                    defaultExpandIcon={<ChevronRightIcon />}
                    selected={selected}
                >
                    {renderTree(props.data, 'root', 'root')}
                </TreeView>
            ) : (
                <p>Loading...</p>
            )}
        </div>
    );
}

export default TreeViewWithMaterialUI;