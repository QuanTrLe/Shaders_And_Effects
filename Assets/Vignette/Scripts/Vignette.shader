Shader "Hidden/Vignette"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {

        Pass
        {
            CGPROGRAM
            #pragma vertex vp
            #pragma fragment fp

            #include "UnityCG.cginc"

            struct vertexData
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vp (vertexData v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;
            
            float _VignetteIntensity, _VignetteRoundness, _VignetteSmoothness;
            float2 _VignetteSize, _VignetteOffset;
            float4 _VignetteColor; 

            float4 fp (v2f i) : SV_Target
            {
                float2 vignette_dist = i.uv - float2(0.5, 0.5);
                vignette_dist *= _VignetteSize;

                vignette_dist += 0.5f;
                float2 vignette_effect = abs(vignette_dist - (float2(0.5f, 0.5f) + _VignetteOffset)) * _VignetteIntensity;
                // float2 vignette_effect = abs(vignette_dist - _VignetteOffset) * _VignetteIntensity;
                
                float3 vignette_strength = (1 - dot(vignette_effect, vignette_effect));
                vignette_strength = pow((saturate(vignette_strength)), _VignetteRoundness);

                float4 col = tex2D(_MainTex, i.uv);
                col.rgb = col.rgb * vignette_strength;

                return float4(lerp(_VignetteColor, col.rgb, vignette_strength), 1.0f);
            }

            ENDCG
        }
    }
}
