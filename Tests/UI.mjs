// The panel without the game, by topics of Tests/ui: node Tests/UI.mjs, or only some of them: node Tests/UI.mjs marina pontoon
import assert from "node:assert/strict";
import {readdirSync} from "node:fs";
import {start,sources,toldInEnglish} from "./ui/rig.mjs";

const helpers=["rig","marinakit"];
const topics=readdirSync(new URL("./ui/",import.meta.url)).map(file=>file.replace(/\.mjs$/,"")).filter(name=>!helpers.includes(name));
const only=process.argv.slice(2);
for(const name of only)assert.ok(topics.includes(name),"no topic "+name+", there are: "+topics.join(", "));
for(const name of only.length?only:topics){
 start();
 await import("./ui/"+name+".mjs");
}
const views=toldInEnglish();
if(!only.length){
 assert.ok(sources.size>=30,"pictures found "+sources.size);
 assert.ok(views>200,"views in English "+views);
}
console.log("PASS "+sources.size+" distinct UI icon paths, "+views+" views of the panel in English");
