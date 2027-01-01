// A PNG made by hand, for a canvas of the game that cannot give one.
const crcTable=(()=>{const table=new Uint32Array(256);for(let n=0;n<256;n++){let c=n;for(let k=0;k<8;k++)c=c&1?0xedb88320^(c>>>1):c>>>1;table[n]=c;}return table;})();
const crc32=(bytes,start,end)=>{let c=0xffffffff;for(let i=start;i<end;i++)c=crcTable[(c^bytes[i])&255]^(c>>>8);return (c^0xffffffff)>>>0;};
const b64=bytes=>{
 const chars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
 let out="";
 for(let i=0;i<bytes.length;i+=3){
  const a=bytes[i],b=i+1<bytes.length?bytes[i+1]:0,c=i+2<bytes.length?bytes[i+2]:0,n=(a<<16)|(b<<8)|c;
  out+=chars[(n>>18)&63]+chars[(n>>12)&63]+(i+1<bytes.length?chars[(n>>6)&63]:"=")+(i+2<bytes.length?chars[n&63]:"=");
 }
 return out;
};
const pngChunk=(type,data)=>{
 const chunk=new Uint8Array(12+data.length);
 chunk[0]=data.length>>>24;chunk[1]=data.length>>>16&255;chunk[2]=data.length>>>8&255;chunk[3]=data.length&255;
 for(let i=0;i<4;i++)chunk[4+i]=type.charCodeAt(i);
 chunk.set(data,8);
 const crc=crc32(chunk,4,8+data.length);
 chunk[8+data.length]=crc>>>24;chunk[9+data.length]=crc>>>16&255;chunk[10+data.length]=crc>>>8&255;chunk[11+data.length]=crc&255;
 return chunk;
};
export const pngUrl=(width,height,rgba)=>{
 const raw=new Uint8Array((width*4+1)*height);
 for(let y=0;y<height;y++){raw[y*(width*4+1)]=0;raw.set(rgba.subarray(y*width*4,(y+1)*width*4),y*(width*4+1)+1);}
 const blocks=[];
 for(let offset=0;offset<raw.length;){
  const len=Math.min(65535,raw.length-offset),block=new Uint8Array(5+len);
  block[0]=offset+len>=raw.length?1:0;block[1]=len&255;block[2]=len>>8;block[3]=~len&255;block[4]=(~len>>8)&255;
  block.set(raw.subarray(offset,offset+len),5);blocks.push(block);offset+=len;
 }
 let zlen=6;for(const block of blocks)zlen+=block.length;
 const z=new Uint8Array(zlen);z[0]=0x78;z[1]=0x01;let p=2;
 for(const block of blocks){z.set(block,p);p+=block.length;}
 let a=1,b=0;for(let i=0;i<raw.length;i++){a=(a+raw[i])%65521;b=(b+a)%65521;}
 z[p++]=b>>8;z[p++]=b&255;z[p++]=a>>8;z[p]=a&255;
 const ihdr=new Uint8Array(13);
 ihdr[0]=width>>>24;ihdr[1]=width>>>16&255;ihdr[2]=width>>>8&255;ihdr[3]=width&255;
 ihdr[4]=height>>>24;ihdr[5]=height>>>16&255;ihdr[6]=height>>>8&255;ihdr[7]=height&255;
 ihdr[8]=8;ihdr[9]=6;
 const parts=[new Uint8Array([137,80,78,71,13,10,26,10]),pngChunk("IHDR",ihdr),pngChunk("IDAT",z),pngChunk("IEND",new Uint8Array())];
 let size=0;for(const part of parts)size+=part.length;
 const png=new Uint8Array(size);let at=0;for(const part of parts){png.set(part,at);at+=part.length;}
 return "data:image/png;base64,"+b64(png);
};
export const canvasUrl=(canvas,rgba,width,height)=>{
 if(typeof canvas.toDataURL==="function"){
  try{const url=canvas.toDataURL("image/png");if(url)return url;}catch{}
 }
 return rgba?pngUrl(width,height,rgba):"";
};
