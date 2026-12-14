// Rewritten for the decompile (AssetRipper only exported a placeholder): unlit vertex color, as in ProBuilder.
Shader "ProBuilder/UnlitVertexColor" {
	Properties {
	}
	SubShader {
		Tags { "RenderType" = "Opaque" }
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"
			struct appdata { float4 vertex : POSITION; float4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; UNITY_FOG_COORDS(0) };
			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.color = v.color;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}
			fixed4 frag (v2f i) : SV_Target {
				fixed4 c = i.color;
				UNITY_APPLY_FOG(i.fogCoord, c);
				return c;
			}
			ENDCG
		}
	}
}
