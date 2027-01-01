// Puts the panel together: UI/PierBuilder.mjs with everything it takes from UI/panel becomes one file, bin/ui/PierBuilder.mjs.
// The other files of the panel are laid beside it, so bin/ui is what the game gets.
// The game registers every .mjs in the folder of a mod as a module of the interface, so it gets one file, not thirty.
// node tools/BuildPanel.mjs [folder]
import {readFileSync,writeFileSync,mkdirSync,copyFileSync} from "node:fs";
import {spawnSync} from "node:child_process";
import path from "node:path";
import {fileURLToPath,pathToFileURL} from "node:url";

const ui=fileURLToPath(new URL("../UI/",import.meta.url)),entry=path.join(ui,"PierBuilder.mjs");
// Installed beside the panel as a file of its own, so its import stays.
const apart="PierBuilderKnotGrain.mjs";
export function buildPanel(folder=fileURLToPath(new URL("../bin/ui/",import.meta.url))){
 const done=new Map(),order=[],kept=new Set(),owner=new Map();
 const take=(file,trail)=>{
  const name=path.relative(ui,file).replaceAll("\\","/");
  if(trail.includes(name))throw new Error("Files import each other: "+[...trail,name].join(" > "));
  if(done.has(name))return;
  done.set(name,true);
  const body=[];
  for(const line of readFileSync(file,"utf8").replaceAll("\r\n","\n").split("\n")){
   const ask=/^(import|export) \{([^}]*)\} from "(\.[^"]+)";$/.exec(line);
   if(!ask){
    if(/^\s*import\b|^export (?!const |let |function |class |default function )/.test(line))throw new Error(name+": the builder does not know this line: "+line);
    const made=/^(?:export )?(?:default )?(?:const|let|function|class) ([\w$]+)/.exec(line)?.[1];
    if(made&&owner.has(made))throw new Error(`"${made}" is in ${owner.get(made)} and in ${name}. In one file the names must differ.`);
    if(made)owner.set(made,name);
    body.push(file===entry?line:line.replace(/^export /,""));
    continue;
   }
   if(/\bas\b/.test(ask[2]))throw new Error(name+": import under another name: "+line);
   if(ask[3].endsWith("/"+apart)){kept.add(`import {${ask[2]}} from "./${apart}";`);continue}
   take(path.resolve(path.dirname(file),ask[3]),[...trail,name]);
   if(ask[1]==="export")body.push(`export {${ask[2]}};`);
  }
  order.push({name,text:body.join("\n").trim()});
 };
 take(entry,[]);
 // The game reads the name and the version of the module from the comment at the very top.
 const last=order.pop(),head=/^\/\*![^]*?\*\//.exec(last.text)?.[0];
 if(!head)throw new Error("UI/PierBuilder.mjs has lost its heading");
 const whole=[head,...kept,...order.map(part=>`// --- ${part.name}\n${part.text}`),last.text.slice(head.length).trim()].join("\n")+"\n",out=path.join(folder,"PierBuilder.mjs");
 mkdirSync(folder,{recursive:true});
 writeFileSync(out,whole);
 for(const file of [apart,"PierBuilder.css"])copyFileSync(path.join(ui,file),path.join(folder,file));
 const check=spawnSync(process.execPath,["--check",out],{encoding:"utf8"});
 if(check.status!==0)throw new Error("The built panel has an error:\n"+check.stderr);
 return out;
}
if(process.argv[1]&&import.meta.url===pathToFileURL(process.argv[1]).href)console.log(buildPanel(process.argv[2]));
