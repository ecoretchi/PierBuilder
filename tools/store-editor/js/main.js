// Start of the store picture editor. Each part hangs its own handlers.
import {load} from "./files.js";
import {setZoom,draw} from "./view.js";
import {thumbs} from "./images.js";
import "./cards.js";
import "./toolbar.js";
import "./props.js";
import "./stage.js";
import "./clipboard.js";
import "./preview.js";
import "./keys.js";

if(await load()){thumbs();setZoom(50);draw()}
