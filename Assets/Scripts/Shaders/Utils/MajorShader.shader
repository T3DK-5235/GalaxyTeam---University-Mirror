Shader "Custom/MajorShader"
{
    Properties
    {
        _CurrentTex ("Current Texture", 2D) = "white" {}
        _PastTex ("Past Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        _ShiftCenter ("Timeshift Center", Vector) = (0,0,0,0)
        _ShiftRadius ("Timeshift Radius", Float) = 0
        _ShiftFalloff ("Timeshift Falloff", Float) = 0.0

        _ShiftEdgeGlowIntensity ("Glow Intensity", float) = 0
        _ShiftEdgeWidth ("Edge Width", float) = 0
        _ShiftingToPast ("Shifting To Past", int) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        /* ---=== Varibles ===--- */ 
        // Texture
        sampler2D _CurrentTex;
        sampler2D _PastTex;
        fixed4 _Color;

        // Timeshift
        float4 _ShiftCenter;
        float _ShiftRadius;
        float _ShiftFalloff;

        fixed4 _ShiftEdgeColor;
        float _ShiftEdgeGlowIntensity;
        float _ShiftEdgeWidth;
        int _ShiftingToPast;


        /* ---=== Input ===--- */
        struct Input
        {
            float2 uv_PastTex;
            float3 worldPos;
        };


        /* ---=== Surface Shader ===--- */
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Distance from shift center to current fragment
            float dist = distance(IN.worldPos, _ShiftCenter.xyz);

            // Smooth blend value based on radius and Falloff
            float blend = saturate((dist - _ShiftRadius + _ShiftFalloff) / _ShiftFalloff);

            // Sampling both textures
            float2 uv = IN.worldPos.xz;
            fixed4 currTexCol = tex2D(_CurrentTex, uv);
            fixed4 pastTexCol = tex2D(_PastTex, uv);

            // Blended textures based on shift Radius
            fixed4 finalTexCol = lerp(pastTexCol, currTexCol, blend) * _Color;

            /* --== Edge ==-- */
            // Glow calculations
            float inner = smoothstep(_ShiftRadius - _ShiftEdgeWidth, _ShiftRadius, dist);
            float outer = smoothstep(_ShiftRadius, _ShiftRadius + _ShiftEdgeWidth, dist);
            float ring = inner - outer;
            float diff = length(pastTexCol.rgb - currTexCol.rgb); // Difference in texture to increase effect
            float boost = saturate(pow(diff * 6.0, 1.5)); // Tweak multiplier for increased effect

            // Edge colour
            fixed3 shiftEdgeColour;
            if (_ShiftingToPast == 1)
                shiftEdgeColour = pastTexCol.rgb;
            else
                shiftEdgeColour = currTexCol.rgb;

            fixed3 glow = shiftEdgeColour * ring * _ShiftEdgeGlowIntensity * boost;

            // Pulse to outside edge
            glow *= 0.8 + (0.25 * sin(_Time.y * 3.0));

            /* --== Output ==-- */
            o.Albedo = finalTexCol.rgb;
            o.Alpha = finalTexCol.a;
            o.Emission = glow;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
