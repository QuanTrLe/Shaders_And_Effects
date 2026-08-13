Shader "Hidden/Dithering"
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
            int _ScreenWidth, _ScreenHeight;
            float _NoiseSpread;

            int n = 4; // dimensions of the threshold map
            static const int bayer4[4 * 4] = {
                0, 8, 2, 10,
                12, 4, 14, 6,
                3, 11, 1, 9,
                15, 7, 13, 5
            };

            float4 fp (v2f i) : SV_Target
            {
                // getting threshold map position
                float x = i.uv.x * _ScreenWidth; // position of pixel on screen
                float y = i.uv.y * _ScreenHeight;

                uint threshold_row = x % n; // position of val in map
                uint threshold_col = y % n;

                int threshold_value = bayer4[threshold_row * 4 + threshold_col];

                // noise value to add to image
                float noise = threshold_value / pow(n, 2);
                noise -= 0.5f;

                // final color
                float4 col = tex2D(_MainTex, i.uv);
                // col.rgb += noise * _NoiseSpread;
                col.r = i.uv.x;
                col.g = i.uv.y;
                col.b = 0;
                return col;
            }

            ENDCG
        }
    }
}
