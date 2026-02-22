Shader "Custom/TMPInkBleed"
{
    Properties
    {
        _MainTex ("Font Texture", 2D) = "white" {}
        _BleedNoise ("Bleed Noise Texture", 2D) = "white" {}
        _Color ("Font Color", Color) = (1,1,1,1)
        _BleedAmount ("Bleed Amount", Range(0,1)) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Lighting Off
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 uv       : TEXCOORD0;
            };

            sampler2D _MainTex;
            sampler2D _BleedNoise;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _BleedAmount;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Sample original text texture
                fixed4 baseCol = tex2D(_MainTex, i.uv) * i.color;

                // Create a UV offset using a noise texture to simulate bleeding.
                // Subtract 0.5 so that noise ranges from -0.5 to 0.5, then scale by bleed amount.
                float2 noise = tex2D(_BleedNoise, i.uv).rg - 0.5;
                float2 bleedUV = i.uv + noise * _BleedAmount;

                // Sample the text texture with the offset to create the bleed effect.
                fixed4 bleedCol = tex2D(_MainTex, bleedUV) * i.color;

                // Blend the original and bleed samples based on the bleed amount.
                fixed4 finalCol = lerp(baseCol, bleedCol, _BleedAmount);
                return finalCol;
            }
            ENDCG
        }
    }
}