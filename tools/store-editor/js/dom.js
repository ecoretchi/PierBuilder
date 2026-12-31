// Small helpers for the page.
export const stage=document.getElementById("stage");
export const status=text=>document.getElementById("status").textContent=text;
export const ico=name=>`<span class="ico" style="mask-image:url('/tools/vendor/lucide/${name}.svg');-webkit-mask-image:url('/tools/vendor/lucide/${name}.svg')"></span>`;
export const safe=value=>String(value).replace(/[&<>"]/g,ch=>({"&":"&amp;","<":"&lt;",">":"&gt;","\"":"&quot;"}[ch]));
