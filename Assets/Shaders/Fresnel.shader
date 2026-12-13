Shader "BeautyStudio/Fresnel"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.8, 0.6, 0.3, 1)
        _RimColor ("Rim Color", Color) = (1, 0.9, 0.7, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _RimColor;
                float _RimPower;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionCS =
                    TransformObjectToHClip(input.positionOS.xyz);

                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.normalWS =
                    TransformObjectToWorldNormal(input.normalOS);

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);

                float3 V = normalize(
                    GetWorldSpaceViewDir(input.positionWS));

                float fresnel = pow(
                    1.0 - saturate(dot(N, V)), _RimPower);

                float3 finalColor = lerp(
                    _BaseColor.rgb, _RimColor.rgb, fresnel);

                return half4(finalColor, 1.0);
            }

            ENDHLSL
        }
    }
}
