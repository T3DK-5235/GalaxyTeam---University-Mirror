Shader "Custom/MajorShader"
{
    Properties
    {
        _CurrentTex ("Current Texture", 2D) = "white" {}
        _PastTex ("Past Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        _ShiftCenter ("Timeshift Center", Vector) = (0,0,0,0)
        _ShiftRadius ("Timeshift Radius", Float) = 0

        _ShiftEdgeGlowIntensity ("Glow Intensity", float) = 0
        _ShiftEdgeWidth ("Edge Width", float) = 0
        _ShiftingToPast ("Shifting To Past", int) = 1

        _ShiftObjectVisibility ("% Of Object Visible in world", Range(0, 1)) = 1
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
        float _ShiftObjectVisibility;


        /* ---=== Input ===--- */
        struct Input
        {
            float2 uv_PastTex;
            float3 worldPos;
        };


        /* ---=== Surface Shader ===--- */
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // if object visibility == 0 don't run math calculations
            if (_ShiftObjectVisibility > 0)
            {
                // Distance from shift center to current fragment
                float dist = distance(IN.worldPos, _ShiftCenter.xyz);

                // Sampling both textures
                float2 uv = IN.worldPos.xz;
                fixed4 currTexCol = tex2D(_CurrentTex, uv);
                fixed4 pastTexCol = tex2D(_PastTex, uv);

                // Edge calculations
                float inner = smoothstep(_ShiftRadius - _ShiftEdgeWidth, _ShiftRadius, dist);
                float outer = smoothstep(_ShiftRadius, _ShiftRadius + _ShiftEdgeWidth, dist);
                float ring = inner - outer;

                // Change textures based on shift Radius
                fixed4 finalTexCol;
                if (ring > 0.1)
                    finalTexCol = _Color;
                else if (dist < _ShiftRadius)
                    finalTexCol = pastTexCol * _Color;
                else
                    finalTexCol = currTexCol * _Color;

                // Glow calculations

                // Edge colour
                //fixed3 shiftEdgeColour = (_ShiftingToPast == 1) ? pastTexCol.rgb : currTexCol.rgb;
                //shiftEdgeColour = lerp(pastTexCol.rgb, currTexCol.rgb, 0.5); // more visually interesting
                fixed3 shiftEdgeColour;
                if (_ShiftingToPast == 1)
                    shiftEdgeColour = _Color;
                else
                    shiftEdgeColour = _Color;

                fixed3 glow = shiftEdgeColour * ring * _ShiftEdgeGlowIntensity;

                /* --== Output ==-- */
                o.Albedo = finalTexCol.rgb;
                o.Alpha = finalTexCol.a;
                o.Emission = glow;
            }
            else
            {
                o.Albedo = (1,1,1);
                o.Alpha = 0;
            }
        }
        ENDCG
    }
    FallBack "Diffuse"
}
