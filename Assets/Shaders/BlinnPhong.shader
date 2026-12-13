Shader "BeautyStudio/BlinnPhong"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 0.8, 0.5, 1)
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(1, 128)) = 32
        _Ambient ("Ambient", Range(0, 1)) = 0.2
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
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _SpecularColor;
                float _Shininess;
                float _Ambient;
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

                Light mainLight = GetMainLight();

                float3 L = normalize(mainLight.direction);

                float3 V = normalize(
                    GetWorldSpaceViewDir(input.positionWS));

                float3 H = normalize(L + V);

                float diffuse = max(dot(N, L), 0.0);

                float specular = pow(
                    max(dot(N, H), 0.0), _Shininess);

                specular *= step(0.0001, diffuse);

                float3 ambient = _BaseColor.rgb * _Ambient;

                float3 finalColor = ambient +
                    (_BaseColor.rgb * diffuse +
                    _SpecularColor.rgb * specular)
                    * mainLight.color;

                return half4(finalColor, 1.0);
            }

            ENDHLSL
        }
    }
}
