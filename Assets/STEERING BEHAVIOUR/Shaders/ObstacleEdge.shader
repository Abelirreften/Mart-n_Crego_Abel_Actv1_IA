Shader "Custom/ObstacleEdge"
{
    Properties
    {
        _BaseColor ("Interior Color", Color) = (0.14, 0.17, 0.24, 1)
        _EdgeColor ("Edge Color", Color) = (1, 1, 1, 1)
        _EdgeWidth ("Edge Width (Pixels)", Range(0.5, 6.0)) = 2.0
        _EdgeEmission ("Edge Brightness", Range(0.5, 4.0)) = 1.35
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardUnlitEdge"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _EdgeColor;
                float _EdgeWidth;
                float _EdgeEmission;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);

                OUT.positionHCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.normalWS = normInputs.normalWS;
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 1. Bordes de caras planas (cubos/muros) con grosor constante en píxeles
                float2 uvDist = min(IN.uv, 1.0 - IN.uv);
                float2 fw = max(fwidth(IN.uv), 0.0001);
                float2 edge2 = 1.0 - smoothstep(float2(0.0, 0.0), fw * _EdgeWidth, uvDist);
                float boxEdge = max(edge2.x, edge2.y);

                // 2. Silueta en superficies curvas (cilindros/columnas)
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceNormalizeViewDir(IN.positionWS));
                float isCurved = step(0.002, length(fwidth(IN.normalWS)));
                float rim = smoothstep(0.62, 0.90, 1.0 - saturate(dot(N, V))) * isCurved;

                float edgeMask = saturate(max(boxEdge, rim));

                // Sombreado suave en el interior para mantener profundidad cenital
                float lightTerm = saturate(dot(N, normalize(float3(0.25, 1.0, 0.2)))) * 0.35 + 0.65;
                half3 interior = _BaseColor.rgb * lightTerm;
                half3 edgeCol = _EdgeColor.rgb * _EdgeEmission;

                half3 finalCol = lerp(interior, edgeCol, edgeMask);
                return half4(finalCol, 1.0);
            }
            ENDHLSL
        }
    }
}
