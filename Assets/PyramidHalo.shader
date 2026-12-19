Shader "PyramidBase/GlowHalo"
{
    // Additive, soft-edged glow shell for the power balls (URP).
    // Bright in the middle, fades to nothing at the silhouette, no shadows.
    Properties
    {
        [HDR] _Color ("Color", Color) = (1, 0.85, 0.4, 1)
        _Intensity ("Intensity", Range(0, 10)) = 2
        _Power ("Falloff Power", Range(0.5, 8)) = 2.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Halo"
            Blend One One
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings   { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 viewWS : TEXCOORD1; };

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Intensity;
                half _Power;
            CBUFFER_END

            Varyings vert(Attributes i)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(i.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.viewWS = GetWorldSpaceViewDir(p.positionWS);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float f = saturate(dot(normalize(i.normalWS), normalize(i.viewWS)));
                f = pow(f, _Power);
                return half4(_Color.rgb * _Intensity * f, 1);
            }
            ENDHLSL
        }
    }
}
