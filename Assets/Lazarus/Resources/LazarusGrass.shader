Shader "Lazarus/Grass"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.15, 0.28, 0.1, 1)
        _TipColor ("Tip Color", Color) = (0.45, 0.6, 0.24, 1)
        _WindStrength ("Wind Strength", Float) = 0.1
        _WindSpeed ("Wind Speed", Float) = 1.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Cull Off
        ZWrite On

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _TipColor;
                float _WindStrength;
                float _WindSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 color : TEXCOORD1;
                float fogFactor : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);

                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                float h = saturate(IN.positionOS.y);

                float wave = sin(_Time.y * _WindSpeed + positionWS.x * 0.32 + positionWS.z * 0.27);
                float gust = sin(_Time.y * _WindSpeed * 0.37 + positionWS.x * 0.06 + positionWS.z * 0.04);
                float bend = (wave * 0.65 + gust * 0.5) * _WindStrength * h * h;
                positionWS.x += bend;
                positionWS.z += bend * 0.4;

                OUT.positionCS = TransformWorldToHClip(positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.color = lerp(_BaseColor.rgb, _TipColor.rgb, saturate(h * 0.85 + 0.1));
                OUT.fogFactor = ComputeFogFactor(OUT.positionCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                Light light = GetMainLight();
                half ndl = saturate(dot(normalize(IN.normalWS), light.direction));
                half3 ambient = SampleSH(half3(0, 1, 0));
                half3 color = IN.color * (light.color * (0.25 + 0.85 * ndl) + ambient);
                color = MixFog(color, IN.fogFactor);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
