Shader "Custom/MajorShader"
{
    Properties
    {
        _CurrentTex ("Current Texture", 2D) = "white" {}
        _PastTex ("Past Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        _ShiftCenter ("Timeshift Center", Vector) = (0,0,0,0)
        _ShiftRadius ("Timeshift Radius", Float) = 0
        _ShiftFalloff ("Timeshift Falloff", Float) = 1.0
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
            fixed4 currTexCol = tex2D(_CurrentTex, IN.uv_PastTex);
            fixed4 pastTexCol = tex2D(_PastTex, IN.uv_PastTex);

            // Blended textures based on shift Radius
            fixed4 finalTexCol = lerp(pastTexCol, currTexCol, blend) * _Color;

            // Output
            o.Albedo = finalTexCol.rgb;
            o.Alpha = finalTexCol.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
