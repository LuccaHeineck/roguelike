// Névoa da Troca das Sombras, em pixels do tamanho da arte. Ignora a textura do sprite
Shader "Custom/ShadowMist"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _MistColor ("Mist Color", Color) = (0.035, 0.039, 0.078, 0.94)
        _SoftColor ("Soft Edge Color", Color) = (0.063, 0.078, 0.122, 0.55)
        _RimColor ("Explosion Rim Color", Color) = (0.341, 0.447, 0.467, 1)
        _PixelsPerUnit ("Pixels Per Unit", Float) = 16
        // Preenchidos por código, um valor por objeto
        [HideInInspector] _Shape ("Shape", Float) = 0
        [HideInInspector] _Progress ("Progress", Float) = 0
        [HideInInspector] _Radius ("Radius", Float) = 2.5
        [HideInInspector] _Seed ("Seed", Float) = 0
        [HideInInspector] _Power ("Power", Float) = 0
        [HideInInspector] _MistTime ("Mist Time", Float) = 0
        [HideInInspector] _BackX ("Back X", Float) = -1
        [HideInInspector] _BackY ("Back Y", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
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

            float4 _MistColor;
            float4 _SoftColor;
            float4 _RimColor;
            float _PixelsPerUnit;
            float _Shape;     // 0 = anel da troca, 1 = explosão, 2 = pés, 3 = capa
            float _Progress;
            float _Radius;
            float _Seed;
            float _Power;
            float _MistTime;
            float _BackX;     // Capa: para onde a névoa sai, o contrário do golpe
            float _BackY;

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
                o.color = v.color;
                return o;
            }

            float Hash(float2 p)
            {
                p = frac(p * float2(0.1031, 0.1030) + _Seed);
                p += dot(p, p.yx + 33.33);
                return frac((p.x + p.y) * p.x);
            }

            // Ruído suave: manchas do tamanho de cellSize pixels
            float Noise(float2 p, float cellSize)
            {
                p /= cellSize;
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float bottom = lerp(Hash(i), Hash(i + float2(1.0, 0.0)), f.x);
                float top = lerp(Hash(i + float2(0.0, 1.0)), Hash(i + float2(1.0, 1.0)), f.x);
                return lerp(bottom, top, f.y);
            }

            float4 MistColor(float2 uv)
            {
                // Trabalha em pixels da arte, para a névoa ter o mesmo grão dos sprites
                float radiusPx = _Radius * _PixelsPerUnit;
                float2 px = floor((uv - 0.5) * 2.0 * radiusPx) + 0.5;
                float r = length(px) / radiusPx;
                if (r > 1.0) return float4(0.0, 0.0, 0.0, 0.0);

                float t = _Progress;
                float density;   // acima de 0.5 = névoa cheia; entre 0.4 e 0.5 = borda suave
                float rim = 0.0;

                if (_Shape < 1.5)
                {
                    float left = 1.0 - saturate(t / 0.3);
                    float grow = 1.0 - left * left * left;
                    float n = Noise(px + float2(200.0, 200.0 - t * 10.0), 9.0) * 0.6
                            + Noise(px + float2(240.0, 209.0 - t * 16.0), 4.0) * 0.4;

                    if (_Shape < 0.5)
                    {
                        // Troca: anel que abre e se desfaz
                        float ring = 0.3 + 0.5 * grow;
                        density = n * 0.75 + (1.0 - abs(r - ring) / 0.28) * 0.45 - saturate((t - 0.3) / 0.7) * 0.75;
                    }
                    else
                    {
                        // Explosão: nuvem cheia de borda irregular, sempre dentro da área
                        float2 dir = px / length(px);
                        float edge = grow * (0.66
                            + 0.24 * Noise(dir * 14.0 + float2(100.0, 100.0 - t * 6.0), 5.0)
                            + 0.10 * Noise(dir * 30.0 + 100.0, 5.0));
                        float fill = r < edge ? 0.75 : (r < edge + 0.07 ? 0.45 : 0.0);
                        density = fill - saturate((t - 0.3) / 0.7) * (1.1 - 0.3 * r) * (1.25 - n) * 1.1;
                        rim = (t < 0.35 && r < edge && r > edge - 1.5 / radiusPx) ? 1.0 : 0.0;
                    }
                }
                else if (_Shape > 2.5)
                {
                    // Capa: rastro que sai pelas costas, afina e se desfaz longe do corpo
                    float2 back = float2(_BackX, _BackY);
                    float along = dot(px, back);
                    float across = dot(px, float2(-back.y, back.x));
                    float2 flow = px - back * (_MistTime * 22.0) + 200.0;
                    // De frente e de costas, a capa abre para os lados em vez de esticar
                    float2 center = lerp(float2(8.0, 0.0), float2(1.0, 0.0), abs(back.y));
                    float2 size = lerp(float2(15.0, 10.0), float2(11.0, 16.0), abs(back.y));
                    float body = 1.0 - length((float2(along, across) - center) / size);
                    density = (body > -0.3) ? Noise(flow, 5.0) * 0.65 + body * 0.55 - 0.08 : 0.0;
                }
                else
                {
                    // Pés: mancha achatada que sobe devagar; _Power faz crescer no aviso
                    float2 size = float2(13.0 + 8.0 * _Power, 5.0 + 6.0 * _Power);
                    float body = 1.0 - length((px - float2(0.0, 2.0 * _Power)) / size);
                    density = (body > -0.3) ? Noise(px + float2(200.0 + _MistTime * 5.0, 200.0 - _MistTime * 9.0), 4.0) * 0.7 + body * 0.6 - 0.12 : 0.0;
                }

                if (rim > 0.5) return _RimColor;
                if (density > 0.5) return _MistColor;
                if (density > 0.4) return _SoftColor;
                return float4(0.0, 0.0, 0.0, 0.0);
            }

            float4 frag (v2f i) : SV_Target
            {
                float4 c = MistColor(i.uv);
                c.a *= i.color.a;
                return c;
            }
            ENDCG
        }
    }
}
