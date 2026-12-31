// Live editor for the Paradox Mods pictures: node tools/store-editor/server.mjs
// Opens http://127.0.0.1:8770/
// The layout is saved to docs/store/cards.json. Export writes the JPGs into docs/store.
// Only this computer can reach it, and only the editor's own page can call it.
import http from "node:http";
import fs from "node:fs";
import path from "node:path";
import {fileURLToPath} from "node:url";
const root=fileURLToPath(new URL("../../",import.meta.url)),port=Number(process.argv[2])||8770;
const store=path.join(root,"docs","store"),layout=path.join(store,"cards.json"),editor="/tools/store-editor/index.html";
const open=[path.join(root,"tools")+path.sep,store+path.sep];
const hosts=new Set(["127.0.0.1:"+port,"localhost:"+port]);
const types={".html":"text/html; charset=utf-8",".css":"text/css; charset=utf-8",".js":"text/javascript; charset=utf-8",".mjs":"text/javascript; charset=utf-8",".json":"application/json; charset=utf-8",".svg":"image/svg+xml",".jpg":"image/jpeg",".jpeg":"image/jpeg",".png":"image/png",".webp":"image/webp"};
const send=(res,code,body,type="application/json; charset=utf-8")=>{res.writeHead(code,{"content-type":type,"cache-control":"no-store"});res.end(body)};
const read=req=>new Promise((done,fail)=>{const chunks=[];req.on("data",chunk=>chunks.push(chunk));req.on("end",()=>done(Buffer.concat(chunks)));req.on("error",fail)});
const pictures=dir=>{
 const folder=path.join(store,dir);
 if(!fs.existsSync(folder))return [];
 return fs.readdirSync(folder).filter(name=>/\.(png|jpe?g|webp)$/i.test(name)).sort().map(name=>({name,url:"/docs/store/"+(dir?dir+"/":"")+name}));
};
const safeName=name=>/^\d\d-[a-z0-9-]+\.jpg$/.test(name);
const own=req=>hosts.has(req.headers.host)&&(!req.headers.origin||req.headers.origin==="http://"+req.headers.host);

function saveLayout(body){
 const cards=JSON.parse(body.toString("utf8"));
 if(!Array.isArray(cards?.cards)||!cards.cards.length)throw new Error("В раскладке нет холстов");
 fs.mkdirSync(store,{recursive:true});
 fs.writeFileSync(layout+".tmp",body);
 fs.renameSync(layout+".tmp",layout);
}
// New pictures are written in full first. Old ones go only after that.
function exportPictures(files){
 fs.mkdirSync(store,{recursive:true});
 const place=file=>path.join(store,file.name);
 try{
  for(const file of files)fs.writeFileSync(place(file)+".tmp",Buffer.from(file.data.split(",")[1],"base64"));
  for(const file of files)fs.renameSync(place(file)+".tmp",place(file));
 }finally{
  for(const file of files)fs.rmSync(place(file)+".tmp",{force:true});
 }
 const keep=new Set(files.map(file=>file.name));
 for(const name of fs.readdirSync(store))if(/\.(png|jpe?g)$/i.test(name)&&!keep.has(name))fs.unlinkSync(path.join(store,name));
}

http.createServer(async(req,res)=>{
 try{
  if(!own(req))return send(res,403,"forbidden","text/plain");
  const url=new URL(req.url,"http://127.0.0.1");
  if(url.pathname==="/"||url.pathname==="/tools/store-editor.html"){res.writeHead(302,{location:editor});return res.end()}
  if(url.pathname==="/api/library")return send(res,200,JSON.stringify({ready:pictures(""),originals:pictures("originals"),hold:pictures("hold"),previous:pictures("previous")}));
  if(url.pathname==="/api/cards"&&req.method==="GET"){
   if(!fs.existsSync(layout))return send(res,200,"null");
   const body=fs.readFileSync(layout,"utf8");
   try{JSON.parse(body)}catch(error){throw new Error("cards.json повреждён: "+error.message)}
   return send(res,200,body);
  }
  if(url.pathname==="/api/cards"&&req.method==="PUT"){
   saveLayout(await read(req));
   return send(res,200,JSON.stringify({ok:true}));
  }
  if(url.pathname==="/api/export"&&req.method==="POST"){
   const body=JSON.parse((await read(req)).toString("utf8"));
   const files=Array.isArray(body.files)?body.files:[];
   if(!files.length)return send(res,400,JSON.stringify({error:"Нет карточек для публикации"}));
   for(const file of files)if(!safeName(file.name)||typeof file.data!=="string"||!file.data.startsWith("data:image/jpeg"))return send(res,400,JSON.stringify({error:"Неверное имя или файл: "+file.name}));
   exportPictures(files);
   return send(res,200,JSON.stringify({ok:true,files:files.map(file=>file.name)}));
  }
  const file=path.join(root,decodeURIComponent(url.pathname));
  if(!open.some(folder=>file.startsWith(folder)))return send(res,403,"forbidden","text/plain");
  fs.readFile(file,(err,data)=>{
   if(err)return send(res,404,"missing","text/plain");
   send(res,200,data,types[path.extname(file)]||"application/octet-stream");
  });
 }catch(error){send(res,500,JSON.stringify({error:String(error.message||error)}))}
}).listen(port,"127.0.0.1",()=>console.log("http://127.0.0.1:"+port+"/"));
