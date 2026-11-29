Shader "Aegean/City sprite" {
Properties { _MainTex ("Frames",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) [Enum(UnityEngine.Rendering.CompareFunction)] _DepthTest("Depth test",Float)=4 }
SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest [_DepthTest] Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _MainTex_ST;fixed4 _Color;
 struct A {float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
 struct B {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
 B vert(A a){B b;b.pos=UnityObjectToClipPos(a.vertex);b.uv=TRANSFORM_TEX(a.uv,_MainTex);b.color=a.color*_Color;return b;}
 fixed4 frag(B b):SV_Target{return tex2D(_MainTex,b.uv)*b.color;}
 ENDCG
 }
}
}
