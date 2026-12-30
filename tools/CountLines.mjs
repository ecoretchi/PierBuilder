// Counts the lines of every source file and writes the report.
// node tools/CountLines.mjs [report file], docs/code-lines.md by default.
import {readdirSync,readFileSync,writeFileSync,mkdirSync} from "node:fs";
import {join,dirname,extname,relative,resolve} from "node:path";
import {fileURLToPath} from "node:url";
const root=join(dirname(fileURLToPath(import.meta.url)),"..");
const folders=["src","UI","Tests","tools"];
// Builds and libraries of others are not our code.
const skipped=new Set(["bin","obj","vendor","node_modules"]);
const slashes={line:"//",open:"/*",close:"*/"};
const marks={".cs":slashes,".mjs":slashes,".js":slashes,".ts":slashes,".css":{open:"/*",close:"*/"},".html":{open:"<!--",close:"-->"},".ps1":{line:"#",open:"<#",close:"#>"}};

const find=dir=>readdirSync(dir,{withFileTypes:true}).flatMap(item=>
  item.isDirectory()?(skipped.has(item.name)?[]:find(join(dir,item.name))):marks[extname(item.name)]?[join(dir,item.name)]:[]);

// A line with code and a comment is a line of code.
function count(file){
  const mark=marks[extname(file)],lines=readFileSync(file,"utf8").replace(/^\uFEFF/,"").split(/\r?\n/);
  if(lines.at(-1)==="")lines.pop();
  const sum={total:lines.length,code:0,comment:0,blank:0};
  let inside=false;
  for(const line of lines){
    let rest=line.trim();
    if(!rest){sum.blank++;continue;}
    while(rest){
      if(inside){
        const end=rest.indexOf(mark.close);
        if(end<0){rest="";break;}
        inside=false;rest=rest.slice(end+mark.close.length).trim();
      }else if(rest.startsWith(mark.open)){inside=true;rest=rest.slice(mark.open.length);}
      else break;
    }
    if(!rest||mark.line&&rest.startsWith(mark.line))sum.comment++;else sum.code++;
  }
  return sum;
}
const add=list=>list.reduce((a,b)=>({total:a.total+b.total,code:a.code+b.code,comment:a.comment+b.comment,blank:a.blank+b.blank}),{total:0,code:0,comment:0,blank:0});
const cells=s=>`${s.code} | ${s.comment} | ${s.blank} | ${s.total}`;
const head=name=>`| ${name} | Код | Комментарии | Пустые | Всего |\n|---|---:|---:|---:|---:|\n`;

const groups=folders.map(folder=>({folder,files:find(join(root,folder))
  .map(file=>({name:relative(root,file).replaceAll("\\","/"),...count(file)}))
  .sort((a,b)=>b.code-a.code||a.name.localeCompare(b.name))}));
const all=groups.flatMap(g=>g.files),now=new Date(),two=n=>String(n).padStart(2,"0");
let text=`# Строки исходного кода\n\n${two(now.getDate())}.${two(now.getMonth()+1)}.${now.getFullYear()}, файлов: ${all.length}. Обновить: \`node tools/CountLines.mjs\`\n\n`;
text+=head("Папка")+groups.map(g=>`| ${g.folder} (${g.files.length}) | ${cells(add(g.files))} |\n`).join("")+`| **Итого** | ${cells(add(all))} |\n`;
for(const g of groups)text+=`\n## ${g.folder}\n\n`+head("Файл")+g.files.map(f=>`| ${f.name} | ${cells(f)} |\n`).join("");

const report=resolve(process.argv[2]??join(root,"docs/code-lines.md"));
mkdirSync(dirname(report),{recursive:true});
writeFileSync(report,text);
console.log(`${all.length} files, ${add(all).code} lines of code: ${report}`);
