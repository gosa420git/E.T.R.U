// A mirror. PlanarMirror draws the room seen in it into _ReflectionTex for the mirror nearest to the player, and
// this shader shows that picture where the mirror is on the screen. The other mirrors show a soft grey glass.
Shader "ETRU/Mirror"
{
    Properties
    {
        _Tint("Tint", Color) = (0.93, 0.96, 0.96, 1)
        _Fallback("Glass Far Away", Color) = (0.56, 0.61, 0.63, 1)
        [NoScaleOffset] _ReflectionTex("Reflection", 2D) = "black" {}
        _MirrorOn("Reflection On", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            half4 _Fallback;
            float _MirrorOn;
        CBUFFER_END

        TEXTURE2D(_ReflectionTex);
        SAMPLER(sampler_ReflectionTex);
        ENDHLSL

        Pass
        {
            Name "Mirror"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screen : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.screen = ComputeScreenPos(output.positionCS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.screen.xy / input.screen.w;
                // The camera of the mirror sees the room the right way round, so the picture is turned left to right.
                uv.x = 1.0 - uv.x;
                half3 reflection = SAMPLE_TEXTURE2D(_ReflectionTex, sampler_ReflectionTex, uv).rgb * _Tint.rgb;
                return half4(lerp(_Fallback.rgb, reflection, saturate(_MirrorOn)), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS.xyz);
            }

            half Frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }
    }
}
