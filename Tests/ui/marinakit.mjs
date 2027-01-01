// What the topics about boats share: the states of the samples, and looking and pressing in them.
import assert from "node:assert/strict";
import {readFileSync} from "node:fs";
import {game,slots,resetPanel,buttons,openFold} from "./rig.mjs";

export const samples=JSON.parse(readFileSync(new URL("../marina-states.json",import.meta.url),"utf8"));
export const pier={ready:true,active:true,editing:true,count:4,style:{posts:true,rail:true}};
export const flat=node=>node==null||node===false?"":typeof node!=="object"?String(node):(node.children||[]).map(flat).join(" ");
export const seek=(node,want)=>!node||typeof node!=="object"?[]:[...(want(node)?[node]:[]),...(node.children||[]).flatMap(child=>seek(child,want))];
export const show=(marina,compact)=>{
 game.state={...pier,...(marina===undefined?{}:{marina})};resetPanel();
 if(compact)buttons(slots.Game()).find(b=>b.props.title==="Компактно").props.onClick();else openFold("Марина");
 return slots.Game();
};
export const press=(tree,title)=>{const b=buttons(tree).find(x=>String(x.props.title||"").startsWith(title));assert.ok(b,title);const n=game.events.length;b.props.onClick();return game.events.slice(n)};
