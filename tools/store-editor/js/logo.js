// The logo as SVG: the pier, the name, the version and the light behind them. The editor, the cover and the cards all use it. No DOM here.
import {glowOf,fitGlow,glowSvg} from "./glow.js";

// number: the colour of the version, null takes that of the light.
export const defaultLogo=()=>({sea:"#001f31",ink:"#ffffff",number:null,version:true,glow:glowOf()});
export function fitLogo(raw){
  const base=defaultLogo(),color=(value,other)=>/^#[0-9a-f]{6}$/i.test(value)?value.toLowerCase():other;
  return {sea:color(raw?.sea,base.sea),ink:color(raw?.ink,base.ink),number:color(raw?.number,null),version:raw?.version!==false,glow:fitGlow(raw?.glow)};
}
// Every logo layer has colours and a version of its own in entry.logo. base is the logo of logo.json: the background and the light of the cover,
// and the look of a layer from the time when all of them shared one. On the cover a logo without a background stands in the light of the cover.
export function lookOf(entry,base,onCover){
  const own=entry.logo||base;
  return onCover&&entry.plate===false?{...own,sea:base.sea,glow:base.glow}:own;
}
const wave="M-200 0 C-165 0 -143 -30 -100 -30 S-39 -10 0 -10 S57 -30 100 -30 S165 0 200 0 C162 18 140 -9 100 -9 S39 12 0 12 S-60 -9 -100 -9 S-162 18 -200 0Z";
const pier=color=>`<g fill="${color}" transform="translate(500 190)">
  <path d="M-122 104V12Q-122 0 -110 0H-88Q-76 0 -76 12V48Z M122 104V12Q122 0 110 0H88Q76 0 76 12V48Z"/>
  <path d="M-68 57H68L82 74H-82Z M-90 84H90L111 110H-111Z M-119 120H119L145 156H-145Z M-152 168H152L174 207H-174Z"/>
  <path d="M-239 351V181C-239 159 -174 159 -174 181Q-174 190 -186 194V241L-174 220H174L186 241V194Q174 190 174 181C174 159 239 159 239 181V351C239 366 186 366 186 351V264H-186V351C-186 366 -239 366 -239 351Z"/>
  <path transform="translate(0 340) scale(.83 1)" d="${wave}"/>
  <path transform="translate(0 393)" d="${wave}"/>
</g>`;

// Custom lettering. Each glyph pairs its advance with the outline.
const glyphs={
 P:[90,"M0 0H43C97 0 97 76 43 76H29V110H0Z M29 25V51H41C58 51 58 25 41 25Z"],
 i:[39,"M0 32H27V110H0Z M-1 9a14.5 14.5 0 1 0 29 0a14.5 14.5 0 1 0 -29 0"],
 e:[90,"M81 79H27Q33 99 57 86L76 98C50 128 0 110 0 71C0 15 88 14 81 79Z M27 62H55C52 45 31 45 27 62Z"],
 r:[60,"M0 32H26V44Q34 29 54 30V57Q27 54 27 77V110H0Z"],
 B:[98,"M0 0H50C89 0 97 39 74 52C103 63 96 110 53 110H0Z M29 23V43H46C61 43 61 23 46 23Z M29 65V87H49C66 87 66 65 49 65Z"],
 u:[91,"M0 32H27V76C27 93 52 92 52 74V32H79V110H53V102C36 121 0 113 0 80Z"],
 l:[39,"M0 -4H27V110H0Z"],
 d:[98,"M59 -4H86V110H60V102C38 125 0 107 0 71C0 35 37 17 59 39Z M27 71C27 94 60 94 60 71C60 48 27 48 27 71Z"]
};
function lettering(text,color){
  let x=0;
  const letters=[];
  for(const c of text){
    if(c===" "){x+=40;continue}
    const [advance,d]=glyphs[c];
    letters.push(`  <path transform="translate(${x})" d="${d}"/>`);
    x+=advance;
  }
  const wide=840/(x-6);
  return `<g fill="${color}" fill-rule="evenodd" transform="translate(80 655) scale(${wide} ${wide*.98})">
${letters.join("\n")}
</g>`;
}

// Digits are drawn as strokes 24 wide, on the same height as the letters.
const round=(x,y,r) => `M${x-r} ${y}a${r} ${r} 0 1 0 ${2*r} 0a${r} ${r} 0 1 0 ${-2*r} 0Z`;
const digits={
 0:[90,"M12 55C12 -2 70 -2 70 55S12 112 12 55Z"],
 1:[58,"M4 34L30 15V110"],
 2:[86,"M12 40C12 4 66 2 66 38C66 60 38 76 18 98H74"],
 3:[86,"M12 24C30 4 64 10 64 33C64 48 50 53 32 53C52 53 68 60 68 77C68 102 28 106 9 85"],
 4:[92,"M58 110V17L16 78H82"],
 5:[88,"M68 12H24L20 54C38 42 70 46 70 72C70 102 28 106 10 86"],
 6:[90,"M55 6L18.5 50.7"+round(41,69,29)],
 7:[82,"M6 12H62L28 110"],
 8:[88,round(41,32,20)+round(41,75,23)],
 9:[90,"M27 104L63.5 59.3"+round(41,41,29)]
};
function versionLine(text,color){
  let x=0;
  const marks=[];
  for(const c of text){
    if(c==="."){marks.push(`  <circle cx="${x+13}" cy="96" r="14" fill="${color}" stroke="none"/>`);x+=36;continue}
    const [advance,d]=digits[c];
    marks.push(`  <path transform="translate(${x})" d="${d}"/>`);
    x+=advance;
  }
  const size=.58;
  return `<g fill="none" stroke="${color}" stroke-width="24" stroke-linejoin="round" transform="translate(${500-(x-8)*size/2} 820) scale(${size})">
${marks.join("\n")}
</g>`;
}
// plate: with its own background. Without it only the drawing is left, to lie on a picture.
export function logoSvg(logo,version,plate=true){
  if(logo.version&&!/^\d+(\.\d+)*$/.test(version))throw new Error(`The logo has only digits and dots, the version is "${version}"`);
  const back=plate?`<rect width="1000" height="1000" fill="${logo.sea}"/>
${logo.glow.on?`<defs>
  ${glowSvg(logo.glow,"light")}
</defs>
<rect width="1000" height="1000" fill="url(#light)"/>
`:""}`:"";
  return `<svg xmlns="http://www.w3.org/2000/svg" width="1024" height="1024" viewBox="0 0 1000 1000">
<title>Pier Builder${logo.version?" "+version:""}</title>
${back}<g transform="translate(0 ${logo.version?-32:0})">
${pier(logo.ink)}
${lettering("Pier Builder",logo.ink)}
${logo.version?versionLine(version,logo.number||logo.glow.color)+"\n":""}</g>
</svg>
`;
}
