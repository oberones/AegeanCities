Shader "Aegean/Character portrait" {
    SubShader {
        Tags { "RenderType"="Opaque" }
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Vertex { float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR; };
            struct Pixel { float4 pos:SV_POSITION; float3 normal:TEXCOORD0; fixed4 color:COLOR; };
            Pixel vert(Vertex v) {
                Pixel p;
                p.pos=UnityObjectToClipPos(v.vertex);
                p.normal=mul((float3x3)UNITY_MATRIX_V,UnityObjectToWorldNormal(v.normal));
                p.color=v.color;
                return p;
            }
            fixed4 frag(Pixel p):SV_Target {
                float3 n=normalize(p.normal);
                float key=saturate(dot(n,normalize(float3(-.55,.78,.75))));
                float fill=saturate(dot(n,normalize(float3(.8,.18,.4))));
                return fixed4(p.color.rgb*(float3(.62,.65,.68)+key*float3(.48,.43,.35)+fill*.14),1);
            }
            ENDCG
        }
    }
}
