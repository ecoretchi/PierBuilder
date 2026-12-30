using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace PierBuilder
{
    internal static class PreviewMaterial
    {
        // One even color instead of the wood the material came with.
        internal static void Plain(Material mat,Color color,float smooth,float metal){
            foreach(var key in new[]{"_BaseColorMap","_MainTex","_NormalMap","_BumpMap"})if(mat.HasProperty(key))mat.SetTexture(key,null);
            mat.DisableKeyword("_NORMALMAP");mat.DisableKeyword("_NORMALMAP_TANGENT_SPACE");
            foreach(var key in new[]{"_BaseColor","_Color","_UnlitColor"})if(mat.HasProperty(key))mat.SetColor(key,color);
            if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",smooth);
            if(mat.HasProperty("_Metallic"))mat.SetFloat("_Metallic",metal);
            if(mat.shader!=null&&mat.shader.name.StartsWith("HDRP/"))HDMaterial.ValidateMaterial(mat);
        }
        internal static Material Create(Shader fallback){
            var shader=Shader.Find("HDRP/Unlit");
            var mat=new Material(shader&&shader.isSupported?shader:fallback);
            var blue=new Color(.08f,.55f,1f,.48f);
            foreach(var key in new[]{"_BaseColor","_Color","_UnlitColor"})
                if(mat.HasProperty(key))mat.SetColor(key,blue);
            if(mat.shader.name.StartsWith("HDRP/")){
                HDMaterial.SetSurfaceType(mat,true);
                if(mat.HasProperty("_TransparentZWrite"))mat.SetFloat("_TransparentZWrite",0);
                HDMaterial.ValidateMaterial(mat);
            }else{
                mat.SetFloat("_Mode",2);
                mat.SetInt("_SrcBlend",5);
                mat.SetInt("_DstBlend",10);
                mat.SetInt("_ZWrite",0);
                mat.EnableKeyword("_ALPHABLEND_ON");
            }
            mat.renderQueue=3000;
            mat.SetShaderPassEnabled("ShadowCaster",false);
            return mat;
        }
    }
}
