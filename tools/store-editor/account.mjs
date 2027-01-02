// The Paradox account the publisher would use. ModPublisher has no login of its own here: it takes the one the game has saved.
// Only the mark "signed in" is read. The keys beside it never leave the file.
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import {execFile,spawn} from "node:child_process";
import {fileURLToPath} from "node:url";

const root=fileURLToPath(new URL("../../",import.meta.url));
const saved=path.join(os.homedir(),"AppData","LocalLow","Colossal Order","Cities Skylines II",".pdxsdk");
// true, false, or null when the file is missing or reads differently: then nobody knows, and nothing is claimed.
export function signedIn(folder=saved){
  try{
    const user=fs.readFileSync(path.join(folder,"LastUserId.txt"),"utf8").trim();
    if(!/^[\w-]+$/.test(user))return null;
    const mark=JSON.parse(fs.readFileSync(path.join(folder,user,"database.json"),"utf8").replace(/^\uFEFF/,"")).LoggedIn;
    return typeof mark==="boolean"?mark:null;
  }catch{return null}
}
export const gameRuns=()=>new Promise(done=>execFile("tasklist",["/FI","IMAGENAME eq Cities2.exe","/FO","CSV","/NH"],{windowsHide:true},(error,out)=>done(!error&&/Cities2\.exe/i.test(out))));
export const gameFile=()=>{
  const managed=/<Managed>([^<]+)<\/Managed>/.exec(fs.readFileSync(path.join(root,"PierBuilder.csproj"),"utf8"))?.[1]?.trim();
  return managed?path.resolve(managed,"..","..","Cities2.exe"):"";
};
export const account=async()=>({signed:signedIn(),game:await gameRuns()});
export async function openGame(){
  if(await gameRuns())throw new Error("Игра уже запущена. Войдите в Paradox в её главном меню");
  const file=gameFile();
  if(!file||!fs.existsSync(file))throw new Error("Не нашёл Cities2.exe. Запустите игру сами и войдите в Paradox в главном меню");
  await new Promise((done,fail)=>{
    const game=spawn(file,[],{cwd:path.dirname(file),detached:true,stdio:"ignore"});
    game.once("error",fail);game.once("spawn",()=>{game.unref();done()});
  });
}
