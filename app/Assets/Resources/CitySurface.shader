Shader "Aegean/Painted stone" {
Properties { _Color ("Tint", Color) = (1,1,1,1) }
SubShader {
 Tags {"RenderType"="Opaque"}
 Pass {
  Tags {"LightMode"="ForwardBase"}
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_fwdbase
  #include "UnityCG.cginc"
  #include "Lighting.cginc"
  #include "AutoLight.cginc"
  struct input_t {float4 vertex:POSITION;float3 normal:NORMAL;fixed4 color:COLOR;};
  struct output_t {float4 pos:SV_POSITION;float3 n:TEXCOORD0;fixed4 c:COLOR;float3 w:TEXCOORD1;SHADOW_COORDS(2)};
  fixed4 _Color;
  output_t vert(input_t v){output_t o;o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);o.c=v.color*_Color;o.w=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW(o);return o;}
  fixed4 frag(output_t i):SV_Target{
    float d=saturate(dot(normalize(i.n),normalize(_WorldSpaceLightPos0.xyz)));
    float a=SHADOW_ATTENUATION(i);
    float3 lit=float3(.48,.55,.60)+float3(.65,.56,.43)*d*lerp(.24,1,a);
    float grain=frac(sin(dot(floor(i.w.xz*25+i.w.y*9),float2(12.9898,78.233)))*43758.5)-.5;
    float meadow=step(i.c.r*.88,i.c.g)*step(i.c.b*1.14,i.c.g)*saturate(i.n.y);
    float mottle=sin(i.w.x*3.7+sin(i.w.z*2.3))*cos(i.w.z*4.1-i.w.x*.9)*.024;
    return fixed4(saturate(i.c.rgb*lit+grain*.019+meadow*mottle),1);
  }
  ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
}
Fallback "VertexLit"
}
