// Pictures pasted from the clipboard: files of their own in docs/store/pasted, which git does not take.
// The layout only points at them. A file is named after what is in it, so the same picture is kept once.
import fs from "node:fs";
import path from "node:path";
import {createHash} from "node:crypto";
import {fileURLToPath} from "node:url";

const folder=fileURLToPath(new URL("../../docs/store/pasted/",import.meta.url)),address="/docs/store/pasted/";
const kindOf=data=>data.subarray(0,4).toString("latin1")==="\x89PNG"?"png":data[0]===0xff&&data[1]===0xd8?"jpg":data.subarray(0,4).toString("latin1")==="RIFF"&&data.subarray(8,12).toString("latin1")==="WEBP"?"webp":"";
export function keepPicture(data){
  const kind=kindOf(data);
  if(!kind)throw new Error("Это не PNG, JPG или WebP");
  const name=createHash("sha256").update(data).digest("hex").slice(0,16)+"."+kind,file=path.join(folder,name);
  if(!fs.existsSync(file)){
    fs.mkdirSync(folder,{recursive:true});
    fs.writeFileSync(file+".tmp",data);fs.renameSync(file+".tmp",file);
  }
  return address+name;
}
