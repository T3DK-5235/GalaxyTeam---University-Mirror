Shader "Custom/MajorShader"
{
    Properties
    {
        _CurrentTex ("Current Texture", 2D) = "white" {}
        _PastTex ("Past Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        // Time shift properties
        [HideInInspector] _ShiftCenter ("Timeshift Center", Vector) = (0,0,0,0)
        [HideInInspector] _ShiftRadius ("Timeshift Radius", Float) = 0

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
            Tags { "Queue"="Transparent" "RenderType"="Transparent" "LightMode" = "ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
            };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : NORMAL;
                float2 uv : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                //SHADOW_COORDS(2)
            };


            /* ---=== Varibles ===--- */ 
            // Texture
            sampler2D _CurrentTex;
            float4 _CurrentTex_ST;
            sampler2D _PastTex;
            fixed4 _Color;

            // Timeshift
            float4 _ShiftCenter;
            float _ShiftRadius;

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
                if (_withinRadius)
                {
                    if(_ObjectVisibileInPast)
                        return true;
                    else
                        return false;
                }
                else
                {
                    if(_ObjectVisibileInCurrent)
                        return true;
                    else
                        return false;
                }
            }

        
            v2f vert (appdata v)
		    {
		        v2f o;
		        o.pos = UnityObjectToClipPos(v.vertex);
		        o.worldNormal = UnityObjectToWorldNormal(v.normal);		
		        o.uv = TRANSFORM_TEX(v.uv, _CurrentTex);
		        o.viewDir = WorldSpaceViewDir(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
		        TRANSFER_SHADOW(o)
		        return o;
		    }

            float4 frag (v2f i) : SV_TARGET
            {
                /* --== Shift Calculations ==-- */

                //Distance from shift center to current fragment
                float dist = distance(i.worldPos, _ShiftCenter.xyz);

                //Sampling both textures
                float2 uv = i.worldPos.xz;
                fixed4 currTexCol = tex2D(_CurrentTex, uv);
                fixed4 pastTexCol = tex2D(_PastTex, uv);

                //Edge calculations
                float inner = smoothstep(_ShiftRadius - _ShiftEdgeWidth, _ShiftRadius, dist);
                float outer = smoothstep(_ShiftRadius, _ShiftRadius + _ShiftEdgeWidth, dist);
                float ring = inner - outer;

                //Change textures based on shift Radius
                fixed4 finalTexCol;
                float alpha = 0;
                if (ring > 0.1)
                {
                    finalTexCol = _Color;
                    alpha = determineAlpha(true) ? finalTexCol.a : 0;
                }
                else if (dist < _ShiftRadius)
                {
                    finalTexCol = pastTexCol * _Color;
                    alpha = determineAlpha(true) ? finalTexCol.a : 0;
                }
                else
                {
                    finalTexCol = currTexCol * _Color;
                    alpha = determineAlpha(false) ? finalTexCol.a : 0;
                }

                //Glow calculations
                //Edge colour
                //fixed3 shiftEdgeColour = (_ShiftingToPast == 1) ? pastTexCol.rgb : currTexCol.rgb;
                //shiftEdgeColour = lerp(pastTexCol.rgb, currTexCol.rgb, 0.5); //more visually interesting
                fixed3 shiftEdgeColour;
                if (_ShiftingToPast == 1)
                    shiftEdgeColour = _Color;
                else
                    shiftEdgeColour = _Color;

                fixed3 glow = shiftEdgeColour * ring * _ShiftEdgeGlowIntensity;

                
                /* --== Cel Shader ==-- */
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

                /* --== Output ==-- */
                return fixed4(((_AmbientColor.rgb + light.rgb) + (specular * _SpecularColor.rgb) + (rimIntensity * _RimColor.rgb)) * finalTexCol.rgb, alpha);
            }
            ENDCG
        }
        pass
        {
            Cull Front
            Zwrite On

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

                float3 worldScale = float3(
                length(float3(unity_ObjectToWorld[0].x, unity_ObjectToWorld[1].x, unity_ObjectToWorld[2].x)), // scale x axis
                length(float3(unity_ObjectToWorld[0].y, unity_ObjectToWorld[1].y, unity_ObjectToWorld[2].y)), // scale y axis
                length(float3(unity_ObjectToWorld[0].z, unity_ObjectToWorld[1].z, unity_ObjectToWorld[2].z))  // scale z axis
                );

				float3 posOffset = (norm * _OutlineWidth) / worldScale;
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