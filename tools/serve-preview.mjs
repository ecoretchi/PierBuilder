import http from "node:http";
import fs from "node:fs";
import path from "node:path";
const root=process.cwd();
const types={".html":"text/html; charset=utf-8",".css":"text/css; charset=utf-8",".js":"text/javascript; charset=utf-8",".mjs":"text/javascript; charset=utf-8",".svg":"image/svg+xml"};
http.createServer((req,res)=>{
  const file=path.join(root,decodeURIComponent(req.url.split("?")[0]));
  if(!file.startsWith(root)){res.writeHead(403);res.end("forbidden");return;}
  fs.readFile(file,(err,data)=>{
    if(err){res.writeHead(404);res.end("missing");return;}
    res.writeHead(200,{"content-type":types[path.extname(file)]||"application/octet-stream","cache-control":"no-store"});
    res.end(data);
  });
}).listen(Number(process.argv[2])||8769,()=>console.log("ready"));
