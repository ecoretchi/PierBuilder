import {mkdirSync,writeFileSync} from "node:fs";
import {dirname,join} from "node:path";
import {fileURLToPath} from "node:url";
const root=join(dirname(fileURLToPath(import.meta.url)),"..");
const paths={
 pier:"M2 5h20v6H2z M7 5v6m5-6v6m5-6v6M5 11v8m14-8v8M2 17q3-2 5 0t5 0t5 0t5 0M3 21h18",
 deck:"M3 4h18v16H3z M3 9h18M3 15h18M10 4v5m5 0v6m-6 0v5",
 pile:"M3 4h18v3H3zM5 7v14h3V7m8 0v14h3V7M2 16h20",
 rail:"M2 5h20M3 12h18M4 3v18m8-18v18m8-18v18",
 customBaluster:"M2 5h20M4 3v18m16-18v18M7 6v12m3-12v12m4-12v12m3-12v12",
 customDiagonal:"M2 5h20M3 12h18M4 3v18m16-18v18M7 12L12 5m2 7 5-7",
 railCross:"M4 5h16M5 12h14M6 5l6 7 6-7M6 12l6-7 6 7",
 railMid:"M4 5h16M4 12h16M6 3v18m12-18v18M19 8v8m-2-6 2-2 2 2m-4 4 2 2 2-2",
 railPrefab:"M2 5h13M3 12h11M4 3v18m8-18v18M17 7h5M17 12h5M17 17h5",
 bench:"M4 5h16v5H4zM3 13h18v3H3zM6 10v3m12-3v3M5 16v4m14-4v4",
 stool:"M5 7h14v4H5zM8 11l-2 9m10-9 2 9M7 16h10",
 snap:"M3 3v18h18M4 14h6v6M8 16L21 3M14 3h7v7",
 walk:"M11 4a2 2 0 1 0 4 0a2 2 0 1 0-4 0M5 13l3-5 5-1 3 5 4 1m-7-6-3 7 5 2 2 6M10 14l-2 5-4 2",
 tree:"M12 2L5 11h3l-5 6h18l-5-6h3zM12 17v5",
 edit:"M3 21l2-6L17 3l4 4L9 19zM14 6l4 4",
 clear:"M4 4l16 16M20 4L4 20",
 close:"M5 5l14 14M19 5L5 19",
 crosshair:"M5 5l14 14M19 5L5 19",
 randomShades:"M4 7h5l6 10h5M15 7h5M4 17h5l2-3M13 10l2-3h5M18 5l2 2-2 2M18 15l2 2-2 2",
 check:"M3 12l6 6L21 5",
 plus:"M4 12h16M12 4v16",
 nodes:"M3 3h5v5H3zM16 3h5v5h-5zM16 16h5v5h-5zM3 16h5v5H3zM8 5h8M5 8v8M19 8v8M8 19h8",
 reset:"M4 11a8 8 0 1 1 2 7M4 4v7h7",
 none:"M12 2a10 10 0 1 0 .01 0M5 5l14 14"
};

Object.assign(paths,{
 braces:"M2 4h20v3H2zM4 7v14m16-14v14M4 14l7-7m2 0 7 7",
 edge:"M4 6h5v5H4zM15 14h5v5h-5zM9 8h8v6M5 15v4h6",
 road:"M5 3v18M19 3v18M12 3v4m0 3v4m0 3v4M2 12h6m-3-3 3 3-3 3",
 objectSide:"M3 19h18M5 17V7l7-4 7 4v10M9 17v-6h6v6",
 zone:"M3 3h18v18H3zM9 3v18m6-18v18M3 9h18M3 15h18M9 9l6 6M9 15l6-6",
 length:"M2 8h20v8H2zM6 8v4m4-4v2m4-2v4m4-4v2",
 rim:"M2 5h20v4H2zM9 9v12h4V9M2 15h6m-3-3-3 3 3 3M16 15h6m-3-3 3 3-3 3",
 width:"M3 4v16M21 4v16M3 12h18m-14-4-4 4 4 4m10-8 4 4-4 4",
 gap:"M2 4h5v16H2zM17 4h5v16h-5zM12 4v3m0 4v2m0 4v3",
 thickness:"M2 8h12v8H2zM19 3v18m-3-15 3-3 3 3m-6 12 3 3 3-3",
 tone:"M12 7a5 5 0 1 0 .01 0M12 2v2m0 16v2M2 12h2m16 0h2M5 5l1 1m12 12 1 1M5 19l1-1M18 6l1-1",
 posts:paths.pile,railHeight:"M4 5h9M4 12h9M5 3v18m7-18v18M19 3v18m-3-15 3-3 3 3m-6 12 3 3 3-3",
 spacing:"M3 4h3v16H3zM18 4h3v16h-3zM8 12h8m-6-2-2 2 2 2m4-4 2 2-2 2",
 diameter:"M12 3a9 9 0 1 0 .01 0M3 21L21 3",
 seatSpacing:"M2 6h6v4H2zM16 6h6v4h-6zM4 10v5m16-5v5M5 19h14m-11-3-3 3 3 3m8-6 3 3-3 3",
 skipChance:"M4 7h6v4H4zM14 13h6v4h-6zM4 17h6M16 7h4M7 4v3m0 10v3",
 openEntry:"M3 21V5h6v16M15 21V5h6v16M12 20V9m-3 3 3-3 3 3",
 entryWidth:"M2 5h4v15H2zM18 5h4v15h-4zM6 12h12m-9-3-3 3 3 3m6-6 3 3-3 3",
 chevronUp:"M4 16l8-8 8 8",chevronDown:"M4 8l8 8 8-8",
 stairs:"M2 21h4.500v-4H11v-4h4.500V9H22M4.200 21v-8L17.800 2.500H21M11 7.750V13M17.800 2.500V9",
 ramp:"M2 20.500h3L17 14h5M2 12.500h3L17 6h5M5 12.500v8M11 9.250v8M17 6v8",
 ladder:"M2 11h7M3.500 11v7.500M7.500 11v7.500M13 19V4.500q0-2-2-2M20.500 19V4.500q0-2-2-2M13 7h7.500M13 11h7.500M13 15h7.500M2 21.500q2.500-1.800 5 0t5 0 5 0 5 0",
 auto:"M4 20L14 10M11.500 7.500l5 5M17 3v4M15 5h4M20 11v3M18.500 12.500h3M8 3v3M6.500 4.500h3",
 right:"M4 3v17h17M4 13h7v7",grid:"M3 3h18v18H3zM9 3v18m6-18v18M3 9h18M3 15h18",
 magnet:"M4 4h5v10a3 3 0 0 0 6 0V4h5v10a8 8 0 0 1-16 0zM4 9h5m6 0h5",
 guides:"M2 12h4m3 0h6m3 0h4M12 2v4m0 3v6m0 3v4M12 5a7 7 0 1 0 .01 0",
 angle45:"M4 20h16M4 20V8M4 20L16 8M12 20a8 8 0 0 0-2.4-5.7",
 wood:"M3 4h18v16H3zM3 9c7-5 9 5 18 0M3 15c6-5 10 5 18 0",
 variation:"M4 4h6v16H4zM10 14l6-10 5 3-7 12H9M6 17h2",
 boardLength:"M2 4h20v7H2zM2 17h20M5 14l-3 3 3 3M19 14l3 3-3 3",
 boardEnds:"M1 8h7v8H1zM16 8h7v8h-7zM12 2v3M12 8v2M12 14v2M12 19v3",
 boardShort:"M2 3h15v4H2zM2 10h9v4H2zM2 17h12v4H2zM21 3v3M21 10.500v3M21 18v3",
 boardChance:"M2 3h20v5H2zM7 12h10v10H7zM10 15h.01M14 19h.01",
 boardMix:"M2 4h12v6H2zM17 4h5v6h-5zM2 14h5v6H2zM10 14h12v6H10z",
 boardTurn:"M3 4h11v6H3zM3 7.5h11M12 4v6M9 14h12v6H9zM9 17.5h12M13 14v6M18 8l3 3-3 3",
 seatSwap:"M3 3v18M21 3v18M7 8h10M14 5l3 3-3 3M17 16H7M10 13l-3 3 3 3",
 textureTurn:"M4 5h13v14H4zM7 8v8M10 8v8M13 8v8M18 4l3 3-3 3",
 textureGrain:"M4 5c4-2 7 2 16 0M4 9c5-2 6 2 16 0M4 13c4-2 8 2 16 0M4 17c5-2 6 2 16 0",
 textureKnots:"M8 8a3.2 4.2 0 1 0 .01 0M16.5 15a2.6 3.4 0 1 0 .01 0M6.2 8h3.6M14.4 15h4.2",
 textureKnotSize:"M12 12a6.2 7.4 0 1 0 .01 0M12 4.2v15.6M5.2 12h13.6",
 parasol1:"M3 11q9-13 18 0zM12 4v17M8 21h8",
 parasol2:"M4 11L12 5l8 6zM12 3v18M8 21h8",
 parasol3:"M2 10q10-12 20 0q-2.500 3-5 0q-2.500 3-5 0q-2.500 3-5 0q-2.500 3-5 0zM12 11v10M8 21h8",
 loungerTurn:"M9.500 8h5v9h-5zM9.500 14h5M4.500 15a8.500 8.500 0 1 1 15 0M19.500 11v4h-4",
 loungerRows:"M3 4h4v5H3zM10 4h4v5h-4zM17 4h4v5h-4zM3 15h4v5H3zM10 15h4v5h-4zM17 15h4v5h-4z",
 turnBoards:"M3 21V9L9 3h12v7h-8l-3 3v8zM3 17h7M3 13h7M5.500 6.500L11.500 11.500M14 3v7M18 3v7",
 loungerShift:"M9.500 8h5v8h-5zM2 12h4M4 10l-2 2 2 2M22 12h-4M20 10l2 2-2 2M12 2v3M12 19v3",
 loungerGap:"M4 3h4v4H4zM10 3h4v4h-4zM16 3h4v4h-4zM4 17h4v4H4zM10 17h4v4h-4zM16 17h4v4h-4zM12 9.500v5M10 11l2-2 2 2M10 13l2 2 2-2",
 textureNoise:"M5 6l1.4 1.4M11 5l1.4 1.4M17 7l1.4 1.4M7 12l1.4 1.4M14 11l1.4 1.4M19 13l1.4 1.4M6 17l1.4 1.4M12 16l1.4 1.4M18 18l1.4 1.4",
 textureWave:"M3 12c2.2-6 4.2-6 6.4 0s4.2 6 6.4 0 4.2-6 6.2 0",
 textureSharp:"M3 16c2.2-7 4.4-7 6.6 0M14 18V8h3v10h3V6",
 textureScale:"M4 18V6h6v12H4zM14 18V10h6v8h-6zM4 21h16",
 textureMapIn:"M4 9V4h5M15 4h5v5M20 15v5h-5M9 20H4v-5",
 textureMapOut:"M9 4v5H4M20 9h-5V4M15 20v-5h5M4 15h5v5",
 walkway:"M4 8h16M4 16h16",
 gear:"M10.11 4.95L10.44 2.12L13.56 2.12L13.89 4.95L15.65 5.68L17.88 3.91L20.09 6.12L18.32 8.35L19.05 10.11L21.88 10.44L21.88 13.56L19.05 13.89L18.32 15.65L20.09 17.88L17.88 20.09L15.65 18.32L13.89 19.05L13.56 21.88L10.44 21.88L10.11 19.05L8.35 18.32L6.12 20.09L3.91 17.88L5.68 15.65L4.95 13.89L2.12 13.56L2.12 10.44L4.95 10.11L5.68 8.35L3.91 6.12L6.12 3.91L8.35 5.68zM15 12a3 3 0 1 1-6 0a3 3 0 1 1 6 0",
 presets:"M8 3h13v12H8zM5 7H3v14h14v-3M8 11h13M12 7h5",
 boat:"M3 14h18l-3 5H6zM11 14V3l7 8h-7M11 6l-5 5h5",
 pontoon:"M2 5h20v4H2zM5 9v5h5V9m4 0v5h5V9M2 19q2.500-3 5 0t5 0 5 0 5 0",
 boatSmall:"M3 14h18l-3 5H7zM9 14l2-5h5",
 boatLarge:"M2 14h20l-3 6H5zM6 14v-4h11v4M9 10V6h5v4M11.5 6V3",
 moorLeft:"M16 3v18M19 3v18M12 7H6L3 9l3 2h6z",
 moorRight:"M5 3v18M8 3v18M12 7h6l3 2-3 2h-6z",
 moorBoth:"M10.5 3v18M13.5 3v18M8 7H4L2 9l2 2h4zM16 7h4l2 2-2 2h-4z",
 lieEnd:"M3 4h18M3 7h18M7 11h4v7l-2 3-2-3zM14 11h4v7l-2 3-2-3z",
 lieAlong:"M3 5h18M3 8h18M4 13h12l4 2.5-4 2.5H4z",
 berthGap:"M3 6h4v12H3zM17 6h4v12h-4zM9 12h6m-4-2-2 2 2 2m2-4 2 2-2 2",
 berthFill:"M3 5h5v14H3zM10 5h5v14h-5zM17 5h4v14h-4zM3 12h5M10 9h5",
 level:"M3 18h8M13 9h8M11 18V9h2M6 14V5m-2.500 2.500L6 5l2.500 2.500",
 up:"M3 20h18M12 16V3M6 9l6-6 6 6",down:"M3 20h18M12 3v13m-6-6 6 6 6-6",
 back:"M9 5l-6 6 6 6M3 11h11a6 6 0 0 1 6 6v2",
 area:"M3 3h18v18H3zM3 10l7-7M3 17 17 3M8 21 21 8m-7 13 7-7",
 info:"M12 2a10 10 0 1 0 .01 0M12 11v6m0-10v1",
 viewDetail:"M3 6h18M3 12h18M3 18h18M8 4v4M15 10v4M11 16v4",
 viewCompact:"M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM13 13h7v7h-7z",
 attraction:"M12 3l2.4 5.4L20 9.2l-4.2 3.8L17 19l-5-2.8L7 19l1.2-6L4 9.2l5.6-.8z",
 leisure:"M4 16h16M7 16v-5h10v5M9 11V8h6v3M8 16v4m8-4v4",
 wellbeing:"M12 20s-7-4.4-7-9.2A3.8 3.8 0 0 1 12 8a3.8 3.8 0 0 1 7 2.8C19 15.6 12 20 12 20z",
 coverage:"M12 12m-2 0a2 2 0 1 0 4 0a2 2 0 1 0-4 0M12 12m-6 0a6 6 0 1 0 12 0a6 6 0 1 0-12 0M12 3v2m0 14v2M3 12h2m14 0h2",
 capacity:"M8 8a2.2 2.2 0 1 0 .01 0M16 8a2.2 2.2 0 1 0 .01 0M4 19c.4-3 2.2-5 4-5s3.6 2 4 5M12 19c.4-3 2.2-5 4-5s3.6 2 4 5"
});
const dir=join(root,"images/pierbuilder")+"/";
mkdirSync(dir,{recursive:true});
for(const [id,d] of Object.entries(paths)){
 // The ways of an entrance have more lines than the rest, thinner ones keep them apart.
 const line=["stairs","ramp","ladder"].includes(id)?1.6:1.8;
 for(const [suffix,color] of [["","#ffffff"],["-accent","#67dcff"]]){
  writeFileSync(dir+id+suffix+".svg",'<svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 24 24"><path fill="none" stroke="'+color+'" stroke-width="'+line+'" stroke-linecap="round" stroke-linejoin="round" d="'+d+'"/></svg>');
 }
}
// Pictures of the card of a built pier: a filled marker, a green park badge, a dark pencil for the bright button.
const card={
 cardFocus:'<path fill="#62a8c4" fill-rule="evenodd" d="M12 2.500c4.100 0 7.300 2.900 7.300 7.100 0 5-7.300 11.900-7.300 11.900S4.700 14.600 4.700 9.600C4.700 5.400 7.900 2.500 12 2.500zM12 6.200a3.500 3.500 0 1 0 .01 0z"/>',
 cardPark:'<circle cx="12" cy="12" r="11" fill="#e9f7ec"/><circle cx="12" cy="12" r="9.500" fill="#2f9a5b"/><path fill="none" stroke="#ffffff" stroke-width="1.600" stroke-linecap="round" d="M7 9h10M7 12.500h10M8.500 12.500V16M15.500 12.500V16"/>',
 checkDark:'<path fill="none" stroke="#141b22" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" d="'+paths.check+'"/>',
 editDark:'<path fill="none" stroke="#141b22" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" d="'+paths.edit+'"/>'
};
for(const [id,body] of Object.entries(card))writeFileSync(dir+id+".svg",'<svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 24 24">'+body+'</svg>');
console.log(Object.keys(paths).length+" glyphs");
// Pictures of the entrances, drawn like the blueprint of a contour. Square, because the game stretches a picture to its box.
// The trash button covers the upper right quarter and the number the lowest third, so the drawing stays between them.
const steps=[0,1,2,3,4].map(i=>[12+i*8,64-i*4.4]);
const doors={
 doorStairs:'<path d="M8 65h80M12 65'+steps.map(([x,y])=>"V"+(y-4.4).toFixed(1)+"H"+(x+8)).join("")+'H84v4H54L24 65M76 47v18M81 47v18"/><path class="thin" d="'+[16,28,40,52,64,74,83].map((x,i)=>"M"+x+" "+[60.6,51.8,47.4,43,43,43,43][i]+"v-14").join("")+'M16 46.600L52 29H84"/>',
 doorRamp:'<path d="M8 65h80M12 64L66 47H86v4H66L24 64.500M46 58v7M50 57v8M76 51v14M81 51v14"/><path class="thin" d="M12 64V50M30 58.300V44.500M48 52.700V38.800M66 47V33M85 47V33M12 50L66 33H85M12 57L66 40H85"/>',
 doorLadder:'<path d="M5 37h21v5H5zM11 42v21M17 42v21M31 64V20q0-4-4-4M46 64V20q0-4-4-4M31 29h15M31 37h15M31 45h15M31 53h15"/><path class="thin" d="M8 61q5-4 10 0t10 0 10 0 10 0 10 0 10 0 10 0 10 0"/>',
 doorFlat:'<path d="M8 65h80M8 50h80v5H8zM20 55v10M25 55v10M71 55v10M76 55v10"/><path class="thin" d="M10 50V34M24 50V34M10 34h14M72 50V34M86 50V34M72 34h14M34 43h26M54 38l6 5-6 5"/>',
 doorNone:'<path d="M8 65h80M8 47h44v5H8zM18 52v13M23 52v13M41 52v13M46 52v13"/><path class="thin" d="M10 47V32M26 47V32M42 47V32M10 32h32"/><path stroke="#ff8a7d" d="M64 50l14 13M78 50L64 63"/>'
};
const grid=[12,24,36,48,60,72,84].map(v=>"M"+v+" 0v96M0 "+v+"h96").join("");
for(const [id,body] of Object.entries(doors))writeFileSync(dir+id+".svg",'<svg xmlns="http://www.w3.org/2000/svg" width="96" height="96" viewBox="0 0 96 96"><rect width="96" height="96" fill="#0d2a44"/><path d="'+grid+'" fill="none" stroke="#1d5273" stroke-width="1"/><g fill="none" stroke="#ffffff" stroke-width="2.6" stroke-linejoin="round" stroke-linecap="round">'+body.replaceAll('class="thin"','stroke="#b9e6fa" stroke-width="1.8"')+'</g></svg>');
