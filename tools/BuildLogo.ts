// Node 24+ : node tools/BuildLogo.ts [radiusPercent] [cornerHex] [seaHex]
// Example: node tools/BuildLogo.ts 28 00edbc 001f31
import { writeFileSync } from "node:fs";

const [radiusArg = "32", corner = "00edbc", sea = "001f31"] = process.argv.slice(2);
const radius = Number(radiusArg);
if (!(radius > 0 && radius <= 150) || ![corner, sea].every(c => /^[a-f0-9]{6}$/i.test(c)))
    throw Error("Expected radius (0, 150] and two six-digit hex colors without #");

// Sample a smooth falloff so the outer edge blends into the sea.
function gradient(start: string, end: string, radius: number) {
    const channels = (hex: string) => [0,2,4].map(i => parseInt(hex.slice(i,i+2),16));
    const a = channels(start), b = channels(end);
    const stops = Array.from({length: 21}, (_, i) => {
        const t = i / 20;
        const weight = (1-t)**2 * (1+0.6*t);
        const color = b.map((v,j) => Math.round(v+(a[j]-v)*weight).toString(16).padStart(2,"0")).join("");
        return `    <stop offset="${i*5}%" stop-color="#${color}"/>`;
    });
    return `<radialGradient id="sea" cx="100%" cy="100%" r="${radius}%">
${stops.join("\n")}
  </radialGradient>`;
}

const wave = "M-200 0 C-165 0 -143 -30 -100 -30 S-39 -10 0 -10 S57 -30 100 -30 S165 0 200 0 C162 18 140 -9 100 -9 S39 12 0 12 S-60 -9 -100 -9 S-162 18 -200 0Z";
const pier = `<g fill="#fff" transform="translate(500 190)">
  <path d="M-122 104V12Q-122 0 -110 0H-88Q-76 0 -76 12V48Z M122 104V12Q122 0 110 0H88Q76 0 76 12V48Z"/>
  <path d="M-68 57H68L82 74H-82Z M-90 84H90L111 110H-111Z M-119 120H119L145 156H-145Z M-152 168H152L174 207H-174Z"/>
  <path d="M-239 351V181C-239 159 -174 159 -174 181Q-174 190 -186 194V241L-174 220H174L186 241V194Q174 190 174 181C174 159 239 159 239 181V351C239 366 186 366 186 351V264H-186V351C-186 366 -239 366 -239 351Z"/>
  <path transform="translate(0 340) scale(.83 1)" d="${wave}"/>
  <path transform="translate(0 393)" d="${wave}"/>
</g>`;

// Custom lettering. Each glyph pairs its advance with the outline.
const glyphs: Record<string,[number,string]> = {
 P:[90,"M0 0H43C97 0 97 76 43 76H29V110H0Z M29 25V51H41C58 51 58 25 41 25Z"],
 i:[39,"M0 32H27V110H0Z M-1 9a14.5 14.5 0 1 0 29 0a14.5 14.5 0 1 0 -29 0"],
 e:[90,"M81 79H27Q33 99 57 86L76 98C50 128 0 110 0 71C0 15 88 14 81 79Z M27 62H55C52 45 31 45 27 62Z"],
 r:[60,"M0 32H26V44Q34 29 54 30V57Q27 54 27 77V110H0Z"],
 B:[98,"M0 0H50C89 0 97 39 74 52C103 63 96 110 53 110H0Z M29 23V43H46C61 43 61 23 46 23Z M29 65V87H49C66 87 66 65 49 65Z"],
 u:[91,"M0 32H27V76C27 93 52 92 52 74V32H79V110H53V102C36 121 0 113 0 80Z"],
 l:[39,"M0 -4H27V110H0Z"],
 d:[98,"M59 -4H86V110H60V102C38 125 0 107 0 71C0 35 37 17 59 39Z M27 71C27 94 60 94 60 71C60 48 27 48 27 71Z"]
};
let x = 0;
const letters = [..."PierBuilder"].map(c => {
    const [advance,d] = glyphs[c];
    const path = `  <path transform="translate(${x})" d="${d}"/>`;
    x += advance;
    return path;
});
const word = `<g fill="white" fill-rule="evenodd" transform="translate(80 655) scale(${840/(x-6)} 1.04)">
${letters.join("\n")}
</g>`;
const bg = `<defs>
  ${gradient(corner, sea, radius)}
</defs>
<rect width="1000" height="1000" fill="url(#sea)"/>`;
function save(name: string, content: string, viewBox = "0 0 1000 1000") {
    writeFileSync(new URL(`../images/PierBuilder-${name}.svg`, import.meta.url),
        `<svg xmlns="http://www.w3.org/2000/svg" viewBox="${viewBox}">
<title>PierBuilder</title>
${content}
</svg>\n`);
}
save("logo", [bg,pier,word].join("\n"));
save("bg", bg);
save("mark", pier, "250 145 500 500");
