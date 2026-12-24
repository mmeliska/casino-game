// Draws one layer of a 3D room (RoomSkin) into its picture (RoomPicture), back to front: the room,
// what's in the middle of it, what's nearest. The meshes hold where each point was painted and how
// near it is, which is all a step aside or forward needs, since the painting is itself a view in
// perspective. From where it was painted it's the painting. A place in layers (RoomWindow)
// is one flat sheet, see-through at the glass, with the view and the weather behind it.
Shader "Starflare/Painted Room"
{
    Properties { _MainTex ("Plate", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha, One One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            #define MAX_LIGHTS 16

            sampler2D _MainTex, _Behind, _Layers;
            // The painting's size, and which way up the picture is.
            float4 _RoomSize;
            float4 _Vanish;
            // Across, down, in, and the nearness that stays put.
            float4 _Stand;
            int _Layer, _LightCount;
            float4 _Lights[MAX_LIGHTS];
            float _Brighter[MAX_LIGHTS];
            // A room in layers: what's outside, and where on the plate it goes (no width: no window).
            sampler2D _View;
            float4 _Window;
            // Where the far, the middle and the near of the weather show, over the same place.
            sampler2D _Open;
            // How the light differs from the room's own (a quarter is no change), and what's only there in the wet and where.
            sampler2D _Light, _Wet;
            float4 _WetWhere;
            // Whether there's a light, and how large the rain and snow look.
            float4 _Extras;
            // What's falling (1 rain, 2 snow), how much, how strongly it shows, its lean; then how many
            // cells the far, middle and near have come down, and where the flakes' sway is.
            float4 _Fall, _Fallen;

            float hash(float2 p)
            {
                float3 q = frac(p.xyx * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            // One depth of rain, 0 to 1: a thin streak in some of the cells of a grid that slides down.
            float rain(float2 at, float2 cell, float fallen, float width)
            {
                float across = (at.x + at.y * _Fall.w) / cell.x, column = floor(across);
                float down = at.y / cell.y - fallen + hash(float2(column, 7)) * 8;
                float row = floor(down) - 256 * floor(down / 256);
                float2 drop = float2(column, row);
                float x = abs(frac(across) - 0.2 - 0.6 * hash(drop + 31)) * cell.x, y = frac(down);
                float size = 0.35 + 0.45 * hash(drop + 57);
                return step(hash(drop), _Fall.y) * saturate(width + 0.5 - x) * smoothstep(0, 0.25, y) * (1 - smoothstep(size - 0.06, size, y));
            }

            // One depth of snow, the same way: a flake that sways as it comes.
            float snow(float2 at, float cell, float fallen, float radius)
            {
                float across = (at.x + at.y * _Fall.w) / cell, column = floor(across);
                float down = at.y / cell - fallen + hash(float2(column, 11)) * 8;
                float row = floor(down) - 256 * floor(down / 256);
                float2 flake = float2(column, row);
                float2 middle = 0.3 + 0.4 * float2(hash(flake + 31), hash(flake + 57));
                middle.x += 0.14 * sin(_Fallen.w + hash(flake + 83) * 6.2832);
                float r = radius * (0.6 + 0.6 * hash(flake + 19));
                return step(hash(flake), _Fall.y) * saturate(r + 0.5 - length(float2(frac(across), frac(down)) - middle) * cell);
            }

            fixed3 outside(float2 at)
            {
                float2 uv = (at - _Window.xy) / _Window.zw;
                uv.y = 1 - uv.y;
                fixed3 c = tex2D(_View, uv).rgb;
                fixed3 open = tex2D(_Open, uv).rgb;
                at /= _Extras.y;
                if (_Fall.x > 1.5)
                {
                    float flakes = max(snow(at, 9, _Fallen.x, 0.7) * 0.6 * open.r, max(snow(at + 400, 16, _Fallen.y, 1.2) * 0.85 * open.g, snow(at + 900, 27, _Fallen.z, 2) * open.b));
                    c = lerp(c, fixed3(0.95, 0.97, 1), flakes * _Fall.z);
                }
                else if (_Fall.x > 0.5)
                {
                    float drops = max(rain(at, float2(7, 44), _Fallen.x, 0.35) * 0.5 * open.r, max(rain(at + 400, float2(13, 72), _Fallen.y, 0.5) * 0.75 * open.g, rain(at + 900, float2(27, 120), _Fallen.z, 0.8) * open.b));
                    c = lerp(c, fixed3(0.78, 0.86, 0.95), drops * _Fall.z);
                }
                return c;
            }

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float lit : TEXCOORD1;
            };

            v2f vert(float4 v : POSITION)
            {
                float2 at = (v.xy - _Vanish.xy - _Stand.xy * (v.z - _Stand.w)) / (1 - _Stand.z * v.z) + _Vanish.xy;
                v2f o;
                float2 page = at / _RoomSize.xy * 2 - 1;
                o.vertex = float4(page.x, page.y * _RoomSize.z, 0.5, 1);
                o.uv = v.xy / _RoomSize.xy;
                o.lit = 1;
                for (int i = 0; i < _LightCount; i++)
                {
                    float2 away = (v.xy - _Lights[i].xy) / _Lights[i].z;
                    o.lit += _Brighter[i] * exp(-dot(away, away) * 1.5);
                }
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Past the painting's edge, its reflection: only ever a sliver.
                float2 uv = 1 - abs(1 - abs(i.uv));
                uv.y = 1 - uv.y;
                fixed4 layers = tex2D(_Layers, uv);
                fixed4 plate = tex2D(_MainTex, uv);
                fixed3 c = plate.rgb;
                float2 wet = (i.uv * _RoomSize.xy - _WetWhere.xy) / max(_WetWhere.zw, 1);
                if (_WetWhere.z > 0 && all(wet > 0) && all(wet < 1))
                {
                    fixed4 there = tex2D(_Wet, float2(wet.x, 1 - wet.y));
                    c = lerp(c, there.rgb, there.a);
                }
                if (_Extras.x > 0) c = saturate(c + tex2D(_Light, uv).rgb - 64.0 / 255);
                if (_Window.z > 0 && plate.a < 0.996) c = lerp(outside(i.uv * _RoomSize.xy), c, plate.a);
                fixed there = 1;
                if (_Layer == 0) c = lerp(c, tex2D(_Behind, uv).rgb, layers.b);
                else if (_Layer == 1)
                {
                    c = lerp(c, tex2D(_Behind, uv).rgb, layers.a);
                    there = layers.g;
                }
                else there = layers.r;
                return fixed4(saturate(c * i.lit), there);
            }
            ENDCG
        }
    }
}
