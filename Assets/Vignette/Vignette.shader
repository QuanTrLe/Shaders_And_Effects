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
            
            float _Intensity, _Roundness, _Smoothness;
            float2 _Size, _Offset;
            float4 _Color; 

            float4 fp (v2f i) : SV_Target
            {
                float2 vignette_dist = i.uv - float2(0.5f, 0.5f);
                vignette_dist *= _Size;
                vignette_dist += 0.5f;
                
                float2 vignette_effect = abs(vignette_dist - (float2(0.5f, 0.5f) + _Offset)) * _Intensity;
                vignette_effect = pow((saturate(vignette_effect)), _Roundness);

                float vignette_strength = pow(saturate(1 - dot(vignette_effect, vignette_effect)), _Smoothness);

                float4 col = tex2D(_MainTex, i.uv);
                return float4(lerp(_Color, col.rgb, vignette_strength), 1.0f);
            }

            ENDCG
        }
    }
}
