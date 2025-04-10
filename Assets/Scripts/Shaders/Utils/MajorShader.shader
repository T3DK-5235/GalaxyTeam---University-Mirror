Shader "Custom/MajorShader"
{
    Properties
    {
        _CurrentTex ("Current Texture", 2D) = "white" {}
        _PastTex ("Past Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        [HideInInspector] _ShiftCenter ("Timeshift Center", Vector) = (0,0,0,0)
        [HideInInspector] _ShiftRadius ("Timeshift Radius", Float) = 0

        [HideInInspector] _ShiftEdgeGlowIntensity ("Glow Intensity", float) = 0
        [HideInInspector] _ShiftEdgeWidth ("Edge Width", float) = 0
        [HideInInspector] _ShiftingToPast ("Shifting To Past", int) = 1

        [HideInInspector] _ObjectVisibileInCurrent ("Object Visibile in current", int) = 1
        [HideInInspector] _ObjectVisibileInPast ("Object Visibile in past", int) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }

        pass
        {
            Name "DepthOnly"
            ZWrite On
            ColorMask 0
        }           

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows alpha:fade
        #pragma target 3.0

        /* ---=== Varibles ===--- */ 
        // Texture
        sampler2D _CurrentTex;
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


        /* ---=== Input ===--- */
        struct Input
        {
            float2 uv_PastTex;
            float3 worldPos;
        };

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

        /* ---=== Surface Shader ===--- */
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            //Distance from shift center to current fragment
            float dist = distance(IN.worldPos, _ShiftCenter.xyz);

            //Sampling both textures
            float2 uv = IN.worldPos.xz;
            fixed4 currTexCol = tex2D(_CurrentTex, uv);
            fixed4 pastTexCol = tex2D(_PastTex, uv);

            //Edge calculations
            float inner = smoothstep(_ShiftRadius - _ShiftEdgeWidth, _ShiftRadius, dist);
            float outer = smoothstep(_ShiftRadius, _ShiftRadius + _ShiftEdgeWidth, dist);
            float ring = inner - outer;

            //Change textures based on shift Radius
            fixed4 finalTexCol;
            if (ring > 0.1)
            {
                finalTexCol = _Color;
                o.Alpha = determineAlpha(true) ? finalTexCol.a : 0;
            }
            else if (dist < _ShiftRadius)
            {
                finalTexCol = pastTexCol * _Color;
                o.Alpha = determineAlpha(true) ? finalTexCol.a : 0;
            }
            else
            {
                finalTexCol = currTexCol * _Color;
                o.Alpha = determineAlpha(false) ? finalTexCol.a : 0;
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

            /* --== Output ==-- */
            o.Albedo = finalTexCol.rgb;
            o.Emission = glow;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
