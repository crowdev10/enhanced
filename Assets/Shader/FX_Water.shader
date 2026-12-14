Shader "FX/Water" {
	Properties {
		_WaveScale ("Wave scale", Range(0.02, 0.15)) = 0.063
		_ReflDistort ("Reflection distort", Range(0, 1.5)) = 0.44
		_RefrDistort ("Refraction distort", Range(0, 1.5)) = 0.4
		_RefrColor ("Refraction color", Vector) = (0.34,0.85,0.92,1)
		[NoScaleOffset] _Fresnel ("Fresnel (A) ", 2D) = "gray" {}
		[NoScaleOffset] _BumpMap ("Normalmap ", 2D) = "bump" {}
		WaveSpeed ("Wave speed (map1 x,y; map2 x,y)", Vector) = (19,9,-16,-7)
		[NoScaleOffset] _ReflectiveColor ("Reflective color (RGB) fresnel (A) ", 2D) = "" {}
		_HorizonColor ("Simple water horizon color", Vector) = (0.172,0.463,0.435,1)
		[HideInInspector] _ReflectionTex ("Internal Reflection", 2D) = "" {}
		[HideInInspector] _RefractionTex ("Internal Refraction", 2D) = "" {}
	}
	// Restoration: AssetRipper exported this as a dummy. Granny Chapter Two has no Water.cs, so the original Standard Assets
	// FX/Water ran in its default (refractive) variant with empty grey reflection/refraction textures: the water is the
	// refraction colour blended with grey by the fresnel term. This reproduces that, with the normal map scrolling on top.
	SubShader {
		Tags { "RenderType"="Opaque" }
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"
			sampler2D _BumpMap, _Fresnel;
			fixed4 _RefrColor;
			float4 WaveSpeed; float _WaveScale, _ReflDistort, _RefrDistort;
			struct appdata { float4 vertex : POSITION; };
			struct v2f { float4 pos : SV_POSITION; float2 bump0 : TEXCOORD0; float2 bump1 : TEXCOORD1; float3 viewDir : TEXCOORD2; UNITY_FOG_COORDS(3) };
			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float4 scale4 = float4(_WaveScale, _WaveScale, _WaveScale * 0.4, _WaveScale * 0.45);
				float4 offset = frac(WaveSpeed * scale4 * _Time.y / 20.0);
				float4 wpos = mul(unity_ObjectToWorld, v.vertex);
				float4 temp = wpos.xzxz * scale4 + offset;
				o.bump0 = temp.xy;
				o.bump1 = temp.wz;
				o.viewDir = normalize(WorldSpaceViewDir(v.vertex)).xzy;
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}
			fixed4 frag(v2f i) : SV_Target
			{
				half3 b1 = UnpackNormal(tex2D(_BumpMap, i.bump0)).rgb;
				half3 b2 = UnpackNormal(tex2D(_BumpMap, i.bump1)).rgb;
				half3 bump = (b1 + b2) * 0.5;
				half fres = dot(i.viewDir, bump);
				half fresnel = tex2D(_Fresnel, float2(fres, fres)).a;
				// Empty grey textures, nudged by the ripples so the surface still moves.
				half refrShade = 0.5 + bump.x * _RefrDistort * 0.35;
				half reflShade = 0.5 + bump.y * _ReflDistort * 0.35;
				half3 refr = refrShade * _RefrColor.rgb;
				half3 refl = reflShade.xxx;
				fixed4 col = fixed4(lerp(refr, refl, fresnel), 1);
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}
			ENDCG
		}
	}
}
