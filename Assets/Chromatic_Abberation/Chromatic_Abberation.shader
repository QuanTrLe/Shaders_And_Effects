Shader "Hidden/Chromatic_Abberation"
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
            float4 _MainTex_TexelSize;

            float _Intensity, _Hardness;
            float2 _FocalOffset, _Radius;
            float3 _ColorOffset;

            float4 fp (v2f i) : SV_Target
            {
                // see how far the pixel is from center of screen
                float2 position = i.uv - 0.5f; // effect gets stronger at the edges
                position -= _FocalOffset; // focal length affects the effect
                position *= _Radius;
                position += 0.5f;

                float2 d = position - 0.5f;
                float intensity = saturate(pow(abs(length(position - 0.5f)), _Hardness)) * _Intensity;

                // based on the offset, make new uv for each color channel
                // use texelsize so that when you adjust the color offset it changes at a reasonable rate
                float2 red_uv, green_uv, blue_uv;
                red_uv = i.uv + (d * _ColorOffset.r * _MainTex_TexelSize.xy) * intensity;
                green_uv = i.uv + (d * _ColorOffset.g * _MainTex_TexelSize.xy) * intensity;
                blue_uv = i.uv + (d * _ColorOffset.b * _MainTex_TexelSize.xy) * intensity;

                // get new color from each colors uv mask
                float4 col = 1.0f;
                col.r = tex2D(_MainTex, red_uv).r;
                col.g = tex2D(_MainTex, green_uv).g;
                col.b = tex2D(_MainTex, blue_uv).b;

                return col;
            }

            ENDCG
        }
    }
}
