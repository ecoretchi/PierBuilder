/*!
 * Cities: Skylines II UI Module
 * Id: PierBuilder
 * Author: PierBuilder
 * Version: 0.9.12
 * Dependencies:
 */
// The panel of the mod. Its parts are in UI/panel; tools/BuildPanel.mjs puts them into the one file that the game gets.
import {protectedView} from "./panel/parts.mjs";
import {Launcher} from "./panel/launcher.mjs";
import {Panel} from "./panel/panel.mjs";
// For the tests.
export {language} from "./panel/words.mjs";
export {sliderValue,tileSteps,nearestStep,sliderStep} from "./panel/slider.mjs";
export const hasCSS=true;
export default function register(registry){
 try{
  registry.append("GameTopLeft",protectedView(Launcher));
  registry.append("Game",protectedView(Panel));
 }catch(error){console.error("[PierBuilder] UI register",error);}
}
