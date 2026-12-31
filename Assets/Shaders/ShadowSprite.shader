// Escurece o sprite mantendo os detalhes, a lâmina e os olhos. Baseado no HitFlash
Shader "Custom/ShadowSprite"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _DarkColor ("Dark Color", Color) = (0.0196, 0.0235, 0.0353, 1)
        _DetailColor ("Detail Color", Color) = (0.2745, 0.349, 0.3725, 1)
        _BladeColor ("Blade Color", Color) = (0.2745, 0.349, 0.3725, 1)
        _WhiteColor ("White Color", Color) = (0.9216, 0.9294, 0.9137, 1)
        _DetailPower ("Detail Power", Range(0.5, 4)) = 1.5
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _DarkColor;
            float4 _DetailColor;
            float4 _BladeColor;
            float4 _WhiteColor;
            float _DetailPower;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color; // cor do SpriteRenderer, usada para sumir aos poucos
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);

                if (c.a < 0.01) discard;

                // Luminância em espaço Linear, como o projeto
                float lum = dot(c.rgb, float3(0.2126, 0.7152, 0.0722));
                float3 rgb = lerp(_DarkColor.rgb, _DetailColor.rgb, pow(saturate(lum / 0.47), _DetailPower));

                // Vermelho bem acima do verde e do azul: a katana
                if (c.r > 1.5 * max(c.g, c.b))
                    rgb = _BladeColor.rgb;

                // Bem claro: os olhos
                if (lum > 0.7)
                    rgb = _WhiteColor.rgb;

                return fixed4(rgb, c.a * i.color.a);
            }
            ENDCG
        }
    }
}
