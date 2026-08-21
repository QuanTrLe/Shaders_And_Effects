Shader "Hidden/Dithering"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {
        CGINCLUDE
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

            sampler2D _MainTex;
            SamplerState point_clamp_sampler;
            float4 _MainTex_TexelSize;

            v2f vp (vertexData v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
        ENDCG
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vp
            #pragma fragment fp

            float _NoiseSpread;

            int n = 2; // dimensions of the threshold map
            static const int bayer2[2][2] = {
                {0, 2},
                {3, 1}
            };
            static const int bayer4[4][4] = {
                {0, 8, 2, 10},
                {12, 4, 14, 6},
                {3, 11, 1, 9},
                {15, 7, 13, 5}
            };

            float4 fp (v2f i) : SV_Target
            {
                // getting threshold map position
                uint x = i.uv.x * _MainTex_TexelSize.z; // position of pixel on screen
                uint y = i.uv.y * _MainTex_TexelSize.w;

                uint threshold_row = x % n; // position of val in map
                uint threshold_col = y % n;

                int threshold_value = bayer2[threshold_row][threshold_col];

                // noise value to add to image
                float noise = (float)threshold_value * 1 / pow(n, 2);
                noise -= 0.5f;

                // final color
                float4 col = tex2D(_MainTex, i.uv);
                return col;
            }

            ENDCG
        }

        Pass {
            CGPROGRAM
            #pragma vertex vp
            #pragma fragment fp

            fixed4 fp(v2f i) : SV_Target {
                return tex2D(_MainTex, i.uv);
            }
            
            ENDCG
        }
    }
}
