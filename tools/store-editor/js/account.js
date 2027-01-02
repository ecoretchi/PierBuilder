// The line about the Paradox account in the window of Paradox Mods. The sign-in itself happens in the game.
import {answerOf} from "./files.js";

const box=document.getElementById("listing"),line=document.getElementById("listingAccount");
const text=document.getElementById("accountText"),key=document.getElementById("accountKey");
let asked=false,trouble="",turn=0;
function paint(now){
  line.hidden=false;
  line.classList.toggle("bad",now.signed===false);
  key.hidden=now.signed===true||now.game;
  text.textContent=trouble||(now.signed?"Вход в Paradox есть."
    :now.game?"Войдите в Paradox в главном меню игры. Здесь это появится само."
    :asked?"Игра запускается…"
    :now.signed===false?"Игра не вошла в Paradox, отправка не пройдёт.":"Не удалось узнать, есть ли вход в Paradox.");
}
// Asks again while the window is open: the player signs in elsewhere.
export async function watchAccount(){
  const mine=++turn;
  trouble="";asked=false;line.hidden=true;
  while(mine===turn&&!box.hidden){
    try{const now=await answerOf(fetch("/api/account"));if(mine!==turn)return;if(now.game)asked=false;paint(now)}catch{line.hidden=true}
    await new Promise(done=>setTimeout(done,3000));
  }
}
key.onclick=async()=>{
  trouble="";asked=true;key.hidden=true;text.textContent="Игра запускается…";
  try{await answerOf(fetch("/api/account",{method:"POST"}))}catch(error){asked=false;trouble=error.message;text.textContent=trouble;key.hidden=false}
};
