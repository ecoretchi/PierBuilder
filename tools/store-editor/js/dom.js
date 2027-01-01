// Small helpers for the page.
export const stage=document.getElementById("stage");
// A long text is cut after two lines, the whole of it is in the hint.
export const status=text=>{const line=document.getElementById("status");line.textContent=line.title=text};
export const ico=name=>`<span class="ico" style="mask-image:url('/tools/vendor/lucide/${name}.svg');-webkit-mask-image:url('/tools/vendor/lucide/${name}.svg')"></span>`;
export const safe=value=>String(value).replace(/[&<>"]/g,ch=>({"&":"&amp;","<":"&lt;",">":"&gt;","\"":"&quot;"}[ch]));
