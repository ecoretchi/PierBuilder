// Start of the store picture editor. Each part hangs its own handlers.
import {load} from "./files.js";
import {setZoom,draw} from "./view.js";
import {status} from "./dom.js";
import {thumbs} from "./images.js";
import {openLast} from "./cards.js";
import "./toolbar.js";
import "./headgroups.js";
import "./props.js";
import "./stage.js";
import "./clipboard.js";
import "./preview.js";
import "./cover.js";
import "./topics.js";
import "./listing.js";
import {learnStamp} from "./uilive.js";
import "./keys.js";
import {startHistory} from "./history.js";

if(await load()){openLast();startHistory();thumbs();setZoom(50);draw();document.querySelector("#cards .card.on")?.scrollIntoView({block:"nearest"});learnStamp().catch(error=>status(error.message))}
