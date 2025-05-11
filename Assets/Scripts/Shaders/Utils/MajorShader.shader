Shader "Custom/MajorShader"
{
    Properties
    {
        _CurrentTex ("Current Texture", 2D) = "white" {}
        _PastTex ("Past Texture", 2D) = "white" {}
        _NormalMap ("Normal Map", 2D) = "bump" {}
        _NormalScale ("Normal Scale", Range(0, 2)) = 1
        _TransparencyTex ("Transparency Mask", 2D) = "white" {}
        _UseOcclusion ("Use AO", Float) = 0
        _OcclusionMap ("Ambient Occlusion Map", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        // Camera see through
        [HideInInspector] _CustomAlphaValue ("Custom Alpha Value", Float) = 1
        [HideInInspector] _DiscardOutline("Discard Outline", int) = 0

        // Time shift properties
        [HideInInspector] _ShiftPointCount ("Shift Point Count", Int) = 0

        [HideInInspector] _ShiftEdgeGlowIntensity ("Glow Intensity", float) = 0
        [HideInInspector] _ShiftEdgeWidth ("Edge Width", float) = 0
        [HideInInspector] _ShiftingToPast ("Shifting To Past", int) = 1

        // Object state / spawning
        _ObjectVisibileInCurrent ("Object Visibile in current", int) = 1
        _ObjectVisibileInPast ("Object Visibile in past", int) = 1

        // Cel shader properties
        [HDR] _AmbientColor ("Ambient Color", Color) = (0.3,0.3,0.3,1)
        [HDR] _SpecularLightColor ("Specular Light Color", Color) = (1,1,1,1)
        _Glossiness ("Glossiness", Float) = 16

        [HDR] _RimColor ("Rim Color", Color) = (0.5,0.5,0.5,1)
        _RimAmount ("Rim Amount", Float) = 0.7

        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineWidth ("Outline Width", Float) = 0.003
    }
    SubShader
    {
        // Initial pass for depth only, used for partial transparency placement
        pass
        {
            Name "DepthOnly"
            ZWrite On
            ColorMask 0
        }

        pass
        {
            Tags { "Queue"="Transparent" "RenderType"="Transparent" "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ColorMask RGBA

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fwdadd_fullshadows
            #pragma multi_compile_shadowcaster
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            #define MAX_SHIFT_POINTS 8 

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
            };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 worldNormal : TEXCOORD2;
                float3 worldTangent : TEXCOORD3;
                UNITY_FOG_COORDS(4)
                UNITY_SHADOW_COORDS(5)
            };


            /* ---=== Varibles ===--- */ 
            // Texture
            sampler2D _CurrentTex;
            float4 _CurrentTex_ST;
            sampler2D _PastTex;
            fixed4 _Color;
            sampler2D _TransparencyTex;
            float _UseOcclusion;
            sampler2D _OcclusionMap;

            sampler2D _NormalMap;
            float _NormalScale;

            // Custom Alpha Value
            float _CustomAlphaValue;

            // Timeshift
            int _ShiftPointCount;
            float4 _ShiftPoints[MAX_SHIFT_POINTS];

            fixed4 _ShiftEdgeColor;
            float _ShiftEdgeGlowIntensity;
            float _ShiftEdgeWidth;
            int _ShiftingToPast;

            // Object state / spawning
            float _ObjectVisibileInCurrent;
            float _ObjectVisibileInPast;

            // Cel shader properties
	        float4 _AmbientColor;

		    float4 _SpecularColor;
		    float _Glossiness;		

		    float4 _RimColor;
		    float _RimAmount;


            /* ---=== Functions ===--- */ 
            bool determineAlpha(bool _withinRadius)
            {
                return _withinRadius ? (_ObjectVisibileInPast ? true : false) : (_ObjectVisibileInCurrent ? true : false);
            }
        
            v2f vert (appdata v)
		    {
		        v2f o;
                UNITY_INITIALIZE_OUTPUT(v2f, o);

		        o.pos = UnityObjectToClipPos(v.vertex);
		        o.uv = TRANSFORM_TEX(v.uv, _CurrentTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
		        o.worldNormal = UnityObjectToWorldNormal(v.normal);		
                o.worldTangent = UnityObjectToWorldDir(v.tangent.xyz) * v.tangent.w;

		        UNITY_TRANSFER_FOG(o, o.pos);
                UNITY_TRANSFER_SHADOW(o, o.pos);
		        return o;
		    }

            float4 frag (v2f i) : SV_TARGET
            {
                UNITY_SETUP_INSTANCE_ID(i);

                /* --- MULTI-SHIFT CALCULATIONS --- */
                float sdf = 1e6;                                
                for (int j = 0; j < _ShiftPointCount; j++)
                {
                    float3 center = _ShiftPoints[j].xyz;
                    float rad = _ShiftPoints[j].w;
                    float d = distance(i.worldPos, center) - rad;
                    sdf = min(sdf, d);                          
                }
                bool withinAny = sdf < 0;                       

                float ring =                                       
                    smoothstep(-_ShiftEdgeWidth, 0, sdf) -        
                    smoothstep(0, _ShiftEdgeWidth, sdf);          
                ring = saturate(ring);                            


                // Sample textures
                float4 currTexCol = tex2D(_CurrentTex, i.uv);
                float4 pastTexCol = tex2D(_PastTex, i.uv);
                float transparency = tex2D(_TransparencyTex, i.uv).r;

                // Choose final color & alpha
                float4 finalTexCol;
                float alpha;
                if (ring > 0.1)
                {
                    finalTexCol = _Color;
                    alpha = determineAlpha(true) ? finalTexCol.a : 0;
                }
                else if (withinAny)
                {
                    finalTexCol = pastTexCol * _Color;
                    alpha = determineAlpha(true) ? pastTexCol.a : 0;
                }
                else
                {
                    finalTexCol = currTexCol * _Color;
                    alpha = determineAlpha(false) ? currTexCol.a : 0;
                }
                alpha *= transparency * _CustomAlphaValue;

                // Glow
                fixed3 edgeCol = (_ShiftingToPast == 1) ? pastTexCol.rgb : currTexCol.rgb;
                fixed3 glow = edgeCol * ring * _ShiftEdgeGlowIntensity;

                /* --- CEL SHADING --- */
                float3 bump = tex2D(_NormalMap, i.uv).xyz * 2 - 1;
                bump.xy *= _NormalScale;

                float3 bitangent = cross(i.worldNormal, i.worldTangent);

                float3x3 TBN = float3x3(
                    normalize(i.worldTangent),
                    normalize(bitangent),
                    normalize(i.worldNormal)
                );

                float3 N = normalize(mul(bump, TBN));
                float3 L = normalize(_WorldSpaceLightPos0.xyz);

                float shadow = SHADOW_ATTENUATION(i);
                float NdotL = saturate(dot(N, L)) * shadow;

                float cel = (NdotL > 0.75) ? 1 : (NdotL > 0.4) ? 0.5 : 0.2;
                float3 diff = cel * _LightColor0.rgb + _AmbientColor.rgb;

                float3 V = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 H = normalize(L + V);
                float NdotH = dot(N, H);
                float spec = (pow(NdotH * cel, _Glossiness) > 0.5) ? 1 : 0;
                float3 specCol = spec * _SpecularColor.rgb;

                float rimDot = 1 - dot(V, N);
                float rim = (rimDot > _RimAmount && NdotL > 0.1) ? 1 : 0;
                float3 rimCol = rim * _RimColor.rgb;

                // AO 
                float aoRaw = tex2D(_OcclusionMap, i.uv).r;
                float ao = lerp(1.0, aoRaw, _UseOcclusion);
                diff *= ao;

                // Final output
                float3 colRGB = (diff + specCol + rimCol + glow) * finalTexCol.rgb;
                return float4(colRGB, alpha);
            }
            ENDCG
        }
        pass
        {
            Cull Front
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            #define MAX_SHIFT_POINTS 8 

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            float _OutlineWidth;
            float4 _OutlineColor;

            // Shift variables
            int _ShiftPointCount;
            float4 _ShiftPoints[MAX_SHIFT_POINTS];
            float _ShiftEdgeWidth;

            // Object state / spawning
            float _ObjectVisibileInCurrent;
            float _ObjectVisibileInPast;

            int _DiscardOutline;

            bool determineAlpha(bool _withinRadius)
            {
                return _withinRadius ? (_ObjectVisibileInPast ? true : false) : (_ObjectVisibileInCurrent ? true : false);
            }

            v2f vert (appdata v)
			{
				v2f o;
				float3 norm = normalize(UnityObjectToWorldNormal(v.normal));

                float3 worldScale = float3(
                length(float3(unity_ObjectToWorld[0].x, unity_ObjectToWorld[1].x, unity_ObjectToWorld[2].x)), // scale x axis
                length(float3(unity_ObjectToWorld[0].y, unity_ObjectToWorld[1].y, unity_ObjectToWorld[2].y)), // scale y axis
                length(float3(unity_ObjectToWorld[0].z, unity_ObjectToWorld[1].z, unity_ObjectToWorld[2].z))  // scale z axis
                );

				float3 posOffset = (norm * _OutlineWidth) / worldScale;
				o.pos = UnityObjectToClipPos(v.vertex + float4(posOffset, 0)); 

                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				return o;
			}

			float4 frag (v2f i) : SV_Target
			{
                if(_DiscardOutline == 1)
                    discard;

                 /* --- MULTI-SHIFT CALCULATIONS --- */
                float sdf = 1e6;                                
                for (int j = 0; j < _ShiftPointCount; j++)
                {
                    float3 center = _ShiftPoints[j].xyz;
                    float rad = _ShiftPoints[j].w;
                    float d = distance(i.worldPos, center) - rad;
                    sdf = min(sdf, d);                          
                }
                bool withinAny = sdf < 0;                       

                float ring =                                       
                    smoothstep(-_ShiftEdgeWidth, 0, sdf) -        
                    smoothstep(0, _ShiftEdgeWidth, sdf);          
                ring = saturate(ring);

                bool visible = determineAlpha(withinAny);

                if (!visible)
                    discard;
                if (ring > 0.1)
                    return _OutlineColor;

                return _OutlineColor;
			}

			ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
    FallBack "Diffuse"
}