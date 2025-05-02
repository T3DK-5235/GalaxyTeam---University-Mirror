Shader "Custom/CelShader"
{
	Properties
	{
		_Color("Color", Color) = (1,1,1,1)
		_MainTex("Main Texture", 2D) = "white" {}

		[HDR] _AmbientColor("Ambient Color", Color) = (0.3,0.3,0.3,1)
		[HDR] _SpecularColor("Specular Color", Color) = (1,1,1,1)
		_Glossiness("Glossiness", Float) = 16

		[HDR] _RimColor("Rim Color", Color) = (0.5,0.5,0.5,1)
		_RimAmount("Rim Amount", Float) = 0.7
		//_RimThreshold("Rim Threshold", Range(0, 1)) = 0.1		

		_OutlineColor("Outline Color", Color) = (0,0,0,1)
		_OutlineWidth("Outline Width", Float) = 0.03
	}
	SubShader
	{
		Pass
		{
			Tags { "LightMode" = "ForwardBase" }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fwdbase
			
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "AutoLight.cginc"

			struct appdata
			{
				float4 vertex : POSITION;				
				float4 uv : TEXCOORD0;
				float3 normal : NORMAL;
			};
			struct v2f
			{
				float4 pos : SV_POSITION;
				float3 worldNormal : NORMAL;
				float2 uv : TEXCOORD0;
				float3 viewDir : TEXCOORD1;	
				SHADOW_COORDS(2)
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;

			float4 _Color;
			float4 _AmbientColor;

			float4 _SpecularColor;
			float _Glossiness;		

			float4 _RimColor;
			float _RimAmount;

			v2f vert (appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);		
				o.viewDir = WorldSpaceViewDir(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				TRANSFER_SHADOW(o)
				return o;
			}

			float4 frag (v2f i) : SV_Target
			{
				float3 normal = normalize(i.worldNormal);
				float3 viewDir = normalize(i.viewDir);
				float NdotL = dot(_WorldSpaceLightPos0, normal);
				float shadow = SHADOW_ATTENUATION(i);

				// Cel Shading
				float intensity = NdotL * shadow;
                float lighting = intensity > 0.75 ? 1.0 : intensity > 0.4 ? 0.5 : 0.2;
                float4 light = lighting * _LightColor0;

				// Hard specular
				float3 halfVector = normalize(_WorldSpaceLightPos0 + viewDir);
                float NdotH = dot(normal, halfVector);
                float specIntensity = pow(NdotH * lighting, _Glossiness);
                float specular = specIntensity > 0.5 ? 1.0 : 0.0;		

				// Rim lighting
                float rimDot = 1 - dot(viewDir, normal);
                float rimIntensity = rimDot > _RimAmount && intensity > 0.1 ? 1.0 : 0.0;

                float4 sample = tex2D(_MainTex, i.uv);

                return (_AmbientColor + light * _Color + specular * _SpecularColor + rimIntensity * _RimColor) * sample;
			}
			ENDCG
		}

		// Outline Pass
		Pass
		{
			Cull Front
			ZWrite On

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
			};

			float _OutlineWidth;
			float4 _OutlineColor;

			v2f vert (appdata v)
			{
				v2f o;
				float3 norm = normalize(UnityObjectToWorldNormal(v.normal));
				float3 posOffset = norm * _OutlineWidth;
				o.pos = UnityObjectToClipPos(v.vertex + float4(posOffset, 0)); 
				return o;
			}

			float4 frag (v2f i) : SV_Target
			{
				return _OutlineColor;
			}
			ENDCG
		}

        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
	}

	FallBack "Diffuse"
}