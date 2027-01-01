// The dictionaries: every text of the sources is in them, and the panel shows none of its Russian in another language.
import assert from "node:assert/strict";
import {readFileSync,readdirSync} from "node:fs";
const at=path=>new URL("../"+path,import.meta.url),read=path=>readFileSync(at(path),"utf8");
const russian=/[А-Яа-яЁё]/;
globalThis.window??={React:{Component:class {}},"cs2/api":{bindValue:()=>1,useValue:()=>"{}"},"cs2/ui":{}};
const {language}=await import("../UI/PierBuilder.mjs");

// Pieces of the text between the values that code puts into it.
const pieces=[];
for(const path of [...readdirSync(at("src")).filter(name=>name.endsWith(".cs")&&name!=="Words.cs").map(name=>"src/"+name),"UI/PierBuilder.mjs",...readdirSync(at("UI/panel")).map(name=>"UI/panel/"+name)]){
 read(path).split(/\r?\n/).forEach((line,i)=>{
  if(/^\s*\/\//.test(line))return;
  for(const [literal] of line.matchAll(/"(?:[^"\\]|\\.)*"/g)){
   if(!russian.test(literal))continue;
   for(const part of literal.slice(1,-1).split(/\{[^}]*\}| · /))if(russian.test(part))pieces.push([part.replace(/^compact:/,"").replace(/^[^А-Яа-яЁё]*(?=[мс]м?$)|^[:\s]+|(\s*\/)?\s*$|(?<=Зонт )0$/g,""),path+":"+(i+1)]);
  }
 });
}
assert.ok(pieces.length>700,"the texts are found "+pieces.length);
for(const file of readdirSync(at("lang"))){
 const words=JSON.parse(read("lang/"+file)),keys=Object.keys(words),all=keys.join("\n").toLowerCase();
 const holes=text=>(text.match(/\{\d#?\}/g)||[]).map(hole=>hole.replace("#","")).sort().join();
 for(const key of keys){
  assert.equal(holes(words[key]),holes(key),file+": values of "+key);
  assert.ok(words[key].trim()&&!russian.test(words[key]),file+": "+key);
 }
 const lost=pieces.filter(([part])=>!all.includes(part.toLowerCase()));
 assert.deepEqual(lost,[],file+": not in the dictionary");
 language.speak(JSON.stringify({words}));
 if(file==="en.json")for(const [ru,en] of JSON.parse(read("Tests/words.json")))assert.equal(language.say(ru),en);
}
language.speak("{}");
assert.equal(language.say("Парк"),"Парк","Russian needs no dictionary");
console.log("PASS dictionaries: "+pieces.length+" pieces of text");
