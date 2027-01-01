// The small pieces everything else is built of.
import {api,R} from "./game.mjs";
import {h} from "./words.mjs";
export function send(key){api.trigger("PierBuilder","action",key)}
export const hover={onMouseEnter:()=>send("over"),onMouseLeave:()=>send("out")};
export const asset=id=>"coui://ui-mods/images/pierbuilder/"+id+".svg";
export function icon(id,size=16){if(id==="railPostStep")id="railStep";return h("img",{src:asset(id),style:{width:size+"rem",height:size+"rem",marginRight:"6rem",flexShrink:0}})}
export function closeMark(){return h("img",{src:asset("close"),style:{width:"14rem",height:"14rem",margin:0,flexShrink:0}})}
export function caption(id,label){return h("div",{style:row},icon(id,16),text(label))}
export const row={display:"flex",flexDirection:"row",alignItems:"center"};
const split={...row,justifyContent:"space-between"};
export const line=(...items)=>h("div",{style:{...split,minHeight:"28rem"}},...items);
export const text=(str,color="#d4e5ee")=>h("div",{style:{fontSize:"14rem",color}},str);
export function btn(label,action,selected=false,id,count){
 return h("button",{className:"pb5-button"+(selected?" pb5-active":""),onClick:()=>typeof action==="function"?action():send(action)},id?icon(id):null,label,count!=null&&div("pb-entrycount",String(count)))
}
export const div=(className,...children)=>h("div",{className},...children.flat());
const group=(title,...children)=>div("pb-block",div("pb-heading",title),...children);
export const setting=(...items)=>div("pb-setting",...items);
// A failure inside shuts only the panel, not the interface of the game.
class Guard extends R.Component{
 constructor(props){super(props);this.state={failed:false}}
 static getDerivedStateFromError(){return {failed:true}}
 componentDidCatch(error){console.error("[PierBuilder] Panel disabled",error);try{send("out")}catch{}}
 render(){return this.state.failed?null:this.props.children}
}
export const protectedView=View=>function PierBoundary(){return h(Guard,null,h(View,null))};
