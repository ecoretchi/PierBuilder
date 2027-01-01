// Numbers and the mouse of a slider.
import assert from "node:assert/strict";
import {game,mod,slots,resetPanel,still,listen} from "./rig.mjs";

for(const [min,max,step] of [[.01,.10,.01],[.2,1.5,.01],[-50,50,1],[2,12,.5]]){
 assert.equal(mod.sliderValue(-30,20,300,min,max,step),min);
 assert.equal(mod.sliderValue(350,20,300,min,max,step),max);
}
assert.equal(mod.sliderValue(170,20,300,-50,50,1),0);
assert.equal(mod.sliderValue(120,20,300,.01,.1,.01),.04);
assert.deepEqual(mod.tileSteps,[0,1,2,4,5,10,15,20,25,50,100,125,150,175,200,250,300]);
assert.equal(mod.sliderStep(20,20,300,mod.tileSteps),0);
assert.equal(mod.sliderStep(320,20,300,mod.tileSteps),300);
assert.equal(mod.sliderStep(170,20,300,mod.tileSteps),25);
assert.equal(mod.nearestStep(mod.tileSteps,50),50);
assert.equal(mod.nearestStep(mod.tileSteps,30),25);
console.log("PASS slider limits, steps, neutral tone");
resetPanel();game.state={ready:true,active:true,style:{gap:.01}};
const findSlider=n=>n?.props?.field==="gap"?n:n?.children?.map(findSlider).find(Boolean);
const slider=findSlider(slots.Game());
const listeners=listen();
still();
const track=slider.tag(slider.props).children[0];
track.props.onMouseDown({button:0,clientX:20,preventDefault(){},stopPropagation(){},currentTarget:{getBoundingClientRect:()=>({left:20,width:300})}});
listeners.mousemove({clientX:120});listeners.mouseup({clientX:330,type:"mouseup"});
assert.deepEqual(game.events.slice(-3),["gap:0.01","gap:0.04","gap:0.1"]);
assert.equal(Object.keys(listeners).length,0);
console.log("PASS click, drag, release and cleanup");
