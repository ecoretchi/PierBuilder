// The button of the mod in the corner of the game.
import {useState} from "./state.mjs";
import {ui} from "./game.mjs";
import {h} from "./words.mjs";
import {hover,row,asset,send,btn} from "./parts.mjs";
export function Launcher(){
 const t=useState();if(!t.ready)return null;
 const Button=ui.FloatingButton||ui.Button;
 return h("div",{...hover,style:row},Button?h(Button,{variant:"floating",src:asset("pier"),selected:t.active,onSelect:()=>send("toggle"),tooltipLabel:"Пирс  ·  Ctrl + Alt + P"}):btn("Пирс","toggle",t.active,"pier"))
}
