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

            Texture2D _MainTex;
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
        
        // Dithering Pass
        Pass
        {
            CGPROGRAM
            #pragma vertex vp
            #pragma fragment fp

            float _NoiseSpread;
            int _BayerLevel;
            int _RedColorRange, _GreenColorRange, _BlueColorRange;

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

            // helper funcs to get the noise val from pixel pos
            float bayer2Value(int x, int y) {
                return (bayer2[x % 2][y % 2] * (1.0f / 4.0f) - 0.5f);
            }
            float bayer4Value(int x, int y) {
                return (bayer4[x % 4][y % 4] * (1.0f / 16.0f) - 0.5f);
            }

            float4 fp (v2f i) : SV_Target
            {
                // getting threshold map position
                uint x = i.uv.x * _MainTex_TexelSize.z; // position of pixel on screen
                uint y = i.uv.y * _MainTex_TexelSize.w;

                float noiseValues[2] = {0, 0}; // nosie to add to image
                noiseValues[0] = bayer2Value(x, y);
                noiseValues[1] = bayer4Value(x, y);

                // final color
                float4 col = _MainTex.Sample(point_clamp_sampler, i.uv);
                float4 output = col + noiseValues[_BayerLevel] * _NoiseSpread;
                
                output.r = floor(output.r * (_RedColorRange - 1) + 0.5) / (_RedColorRange - 1);
                output.g = floor(output.g * (_GreenColorRange - 1) + 0.5) / (_GreenColorRange - 1);
                output.b = floor(output.b * (_BlueColorRange - 1) + 0.5) / (_BlueColorRange - 1);

                return output;
            }

            ENDCG
        }

        // GPU Downscaling Pass
        Pass {
            CGPROGRAM
            #pragma vertex vp
            #pragma fragment fp

            fixed4 fp(v2f i) : SV_Target {
                return _MainTex.Sample(point_clamp_sampler, i.uv);
            }
            
            ENDCG
        }
    }
}
