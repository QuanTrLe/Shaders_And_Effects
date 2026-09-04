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

            // tuning vars for dither effect
            float _NoiseSpread; // how much to spread the dither
            int _BayerLevel; // what dither map to use
            int _RedColorRange, _GreenColorRange, _BlueColorRange; // how many colors each channel

            // colros to swap for if were doing palette swap
            // -1 to know when we check to see which one hasnt been set when iterating
            float4 _PaletteColors[8] = {
                {-1, -1, -1, -1}, {-1, -1, -1, -1},
                {-1, -1, -1, -1}, {-1, -1, -1, -1},
                {-1, -1, -1, -1}, {-1, -1, -1, -1},
                {-1, -1, -1, -1}, {-1, -1, -1, -1}
            };

            // sharpen effect for pre/post dither
            float _SharpenAmount;

            // the threshold map for each bayer level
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
            static const int bayer8[8][8] = {
                {0, 32, 8, 40, 2, 34, 10, 42},
                {48, 16, 56, 24, 50, 18, 58, 26},
                {12, 44, 4, 36, 14, 46, 6, 38},
                {60, 28, 52, 20, 62, 30, 54, 22},
                {3, 35, 11, 43, 1, 33, 9, 41},
                {51, 19, 59, 27, 49, 17, 57, 25},
                {15, 47, 7, 39, 13, 45, 5, 37},
                {63, 31, 55, 23, 61, 29, 53, 21},
            };

            // helper funcs to get noise value given pixel screen position
            // helper funcs to get the noise val from pixel pos
            float bayer2Value(int x, int y) {
                return (bayer2[x % 2][y % 2] * (1.0f / 4.0f) - 0.5f);
            }
            float bayer4Value(int x, int y) {
                return (bayer4[x % 4][y % 4] * (1.0f / 16.0f) - 0.5f);
            }
            float bayer8Value(int x, int y) {
                return (bayer8[x % 8][y % 8] * (1.0f / 64.0f) - 0.5f);
            }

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

            float4 fp (v2f i) : SV_Target
            {
                // getting threshold map position
                uint x = i.uv.x * _MainTex_TexelSize.z; // position of pixel on screen
                uint y = i.uv.y * _MainTex_TexelSize.w;

                float noiseValues[3] = {0, 0, 0}; // nosie to add to image
                noiseValues[0] = bayer2Value(x, y);
                noiseValues[1] = bayer4Value(x, y);
                noiseValues[2] = bayer8Value(x, y);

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

        // Palette Swapping Dither Pass
        Pass {
            CGPROGRAM
            #pragma vertex vp
            #pragma fragment fp

            float luminance(float3 color) {
                // numbers are the formula for converting to greyscale, hence dot to transform value to luminence
                return dot(color, float3(0.299f, 0.587f, 0.114f));
            }

            fixed4 fp(v2f i) : SV_Target {
                // getting dither nosie val
                uint x = i.uv.x * _MainTex_TexelSize.z;
                uint y = i.uv.y * _MainTex_TexelSize.w;
                
                float noiseValues[3] = {0, 0, 0};
                noiseValues[0] = bayer2Value(x, y);
                noiseValues[1] = bayer4Value(x, y);
                noiseValues[2] = bayer8Value(x, y);

                // the color dithering itself
                float4 col = _MainTex.Sample(point_clamp_sampler, i.uv);
                col.rgb = luminance(col.rgb);
                float4 output = col + noiseValues[_BayerLevel] * _NoiseSpread;
                
                output.r = floor(output.r * (_RedColorRange - 1) + 0.5) / (_RedColorRange - 1);
                output.g = floor(output.g * (_GreenColorRange - 1) + 0.5) / (_GreenColorRange - 1);
                output.b = floor(output.b * (_BlueColorRange - 1) + 0.5) / (_BlueColorRange - 1);

                // swapping the colors out based on the greyscale
                // all the colors should have the same val so ill just be using r channel
                // using paletteColorCounter to see how many palette colors we actually have
                float paletteColorCounter = 0;
                while (paletteColorCounter < _PaletteColors.Length) {
                    if (_PaletteColors[paletteColorCounter][0] != -1) {paletteColorCounter += 1;}
                    else {break;}
                }
                float colorIncrementer = 1.0 /  paletteColorCounter;

                // technically should also check that # of colors in each channel = # palette colors, but shouldnt be of any actual harm
                int colorChosen = 0;
                while (output.r > colorIncrementer) {
                    colorChosen += 1;
                    output.r -= colorIncrementer;
                }

                // avoid cases where color is white and colorChosen is counter + 1 (lead to -1 and black color)
                colorChosen = clamp(colorChosen, 0, paletteColorCounter - 1);
                output.rgb = _PaletteColors[colorChosen].rgb;

                return output;
            }
            
            ENDCG
        }

        // Sharpen Pass
        Pass {
            CGPROGRAM
            #pragma vertex vp
            #pragma fragment fp
            
            fixed4 fp(v2f i) : SV_Target {
                float3 right = _MainTex.Sample(point_clamp_sampler, i.uv + float2(_MainTex_TexelSize.x, 0)).rgb;
                float3 left = _MainTex.Sample(point_clamp_sampler, i.uv + float2(-_MainTex_TexelSize.x, 0)).rgb;
                float3 up = _MainTex.Sample(point_clamp_sampler, i.uv + float2(0, _MainTex_TexelSize.y)).rgb;
                float3 down = _MainTex.Sample(point_clamp_sampler, i.uv + float2(0, -_MainTex_TexelSize.y)).rgb;

                float3 neighborValue = (right + left + up + down) * -_SharpenAmount / 4.0f; 

                float4 col = _MainTex.Sample(point_clamp_sampler, i.uv);
                float3 centerValue = (col.rgb * _SharpenAmount * 4);
                col.rgb = col.rgb + centerValue + neighborValue; 
                // col.rgb = 1 - col.rgb;
                return col;
            }

            ENDCG
        }

        // GPU Downscaling Pass
        // Pass {
        //     CGPROGRAM
        //     #pragma vertex vp
        //     #pragma fragment fp

        //     fixed4 fp(v2f i) : SV_Target {
        //         return _MainTex.Sample(point_clamp_sampler, i.uv);
        //     }
            
        //     ENDCG
        // }
    }
}
