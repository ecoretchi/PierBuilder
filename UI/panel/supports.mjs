// The piles and the braces.
import {div} from "./parts.mjs";
export function supportsPart(p){
 const {floats,section,compact,flag,mute,s,number,textureBlock,postTextureTurn}=p;
 const supports=floats?null:section(1,compact?"":"Опоры и подкосы","pile",null,"pb-supports",
     div("pb-frame",flag("posts","Сваи"),mute(!s.posts,flag("braces","Подкосы"))),
     mute(!s.posts,compact?div("pb-compactrow pb-widerow",number("spacing","Шаг свай",2,12,.5),number("diameter","Диаметр",.15,.8,.01,100,"см"),s.braces&&number("braceHeight","Высота подкосов",.5,4.5,.1)):[number("spacing","Шаг свай",2,12,.5),number("diameter","Диаметр",.15,.8,.01,100,"см")]),
     !compact&&mute(!s.posts||!s.braces,number("braceHeight","Высота подкосов",.5,4.5,.1)),
     mute(!s.posts,textureBlock("post",s.postTextureSlot??0,postTextureTurn)));
 return {supports};
}
