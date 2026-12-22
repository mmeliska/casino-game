// Draws a figure that's a painting on a relief mesh (KasiaSkin): the mesh is bent by bones and
// turned, seen in perspective, and lit only for how far it has turned from how it was painted, so
// at rest it's the painting exactly. Her eyelids, brows and lips move by sampling the painting
// from a little further along; the inside of an open mouth is the one thing not in it.
//
// Passes: 0 what's solid, 1 its soft edges, 2 puts the result (or two, part way through a change of
// painting) into the texture the stage shows, with a straight alpha.
Shader "Starflare/Skinned Figure"
{
    Properties { _MainTex ("Painting", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Cull Off
        Lighting Off

        CGINCLUDE
        #include "UnityCG.cginc"

        sampler2D _MainTex;
        float4 _MainTex_TexelSize;

        // Scale in xy and offset in zw, from the page to the texture.
        float4 _FigureMap;
        // The point she's seen from: across, down, and how far in front.
        float4 _Eye;
        // Hips, chest, head, sleeves, then each forearm and hand.
        float4x4 _Bones[9];
        // The body's turn in radians, the share of it the head makes, the axis across, and how much nearer this mesh is.
        float4 _Turn;
        // How far the braid and the towel swing, and each shoulder's shrug.
        float4 _Loose;
        // Towards the light, and how strongly turning to it shows.
        float4 _LightFrom;

        // Each eye: the middle of the line between its corners, half its length, and its slope.
        float4 _EyeL, _EyeR;
        // How far the lashes are above that line and the lower lid below it, left then right.
        float4 _Lids;
        // How far each eye's shut, and each brow's raised.
        float4 _Shut;
        float4 _Brows;
        // The line between the lips, as an eye's; then its sag, how far open, how wide, and the jaw's drop.
        float4 _Lips, _Talk;

        struct appdata
        {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float2 uv : TEXCOORD0;
            float4 body : TEXCOORD1;   // hips, chest, head, left sleeve
            float4 loose : TEXCOORD2;  // right sleeve, braid, towel
            float4 arms : TEXCOORD3;   // left forearm and hand, right forearm and hand
        };

        struct v2f
        {
            float4 vertex : SV_POSITION;
            float2 at : TEXCOORD0;
            float lit : TEXCOORD1;
        };

        void bend(inout float3 p, inout float3 n, float3 p0, float3 n0, float4x4 bone, float weight)
        {
            p = lerp(p, mul(bone, float4(p0, 1)).xyz, weight);
            n = lerp(n, mul((float3x3)bone, n0), weight);
        }

        float ramp(float from, float to, float v) { return saturate((v - from) / (to - from)); }

        v2f vert(appdata v)
        {
            float3 p0 = v.vertex.xyz, n0 = v.normal, p = p0, n = n0;

            // The jaw comes down with the lower lip.
            float2 chin = (p0.xy - _Lips.xy - float2(0, 22)) / float2(20, 13);
            p0.y += _Talk.w * exp(-dot(chin, chin)) * v.body.z;

            bend(p, n, p0, n0, _Bones[0], v.body.x);
            bend(p, n, p0, n0, _Bones[1], v.body.y);
            bend(p, n, p0, n0, _Bones[2], v.body.z);
            bend(p, n, p0, n0, _Bones[3], v.body.w);
            bend(p, n, p0, n0, _Bones[4], v.loose.x);
            bend(p, n, p0, n0, _Bones[5], v.arms.x);
            bend(p, n, p0, n0, _Bones[6], v.arms.y);
            bend(p, n, p0, n0, _Bones[7], v.arms.z);
            bend(p, n, p0, n0, _Bones[8], v.arms.w);

            float shoulder = (p0.x < 212 ? _Loose.z * ramp(190, 130, p0.x) : _Loose.w * ramp(240, 300, p0.x)) * (1 - ramp(180, 290, p0.y));
            p.y -= shoulder * (1 - max(v.body.w, v.loose.x)) * v.body.y;
            p.x += _Loose.x * v.loose.y + _Loose.y * v.loose.z;

            // The turn: her boots stay planted and the head keeps some of its own way.
            float turn = _Turn.x * lerp(1, _Turn.y, v.body.z) * (1 - smoothstep(400, 800, p0.y));
            float s, c;
            sincos(turn, s, c);
            float across = p.x - _Turn.z;
            p.x = _Turn.z + across * c + p.z * s;
            p.z = p.z * c - across * s;
            n = normalize(float3(n.x * c + n.z * s, n.y, n.z * c - n.x * s));

            p.xy = _Eye.xy + (p.xy - _Eye.xy) * _Eye.z / (_Eye.z - p.z);

            v2f o;
            float near = saturate(0.3 + p.z * 0.001 + _Turn.w);
            o.vertex = float4(p.xy * _FigureMap.xy + _FigureMap.zw, 0, 1);
            #if defined(UNITY_REVERSED_Z)
            o.vertex.z = near;
            #else
            o.vertex.z = 1 - 2 * near;
            #endif
            o.at = v.uv;
            o.lit = clamp(1 + _LightFrom.w * (dot(n, _LightFrom.xyz) - dot(n0, _LightFrom.xyz)), 0.55, 1.5);
            return o;
        }

        float2 along(float2 v, float turn)
        {
            float s, c;
            sincos(turn, s, c);
            return float2(v.x * c + v.y * s, v.y * c - v.x * s);
        }

        // The skin between the crease and the lashes stretches down over the eye, lashes and all.
        // Gives back how much of the lid is here, soft at its edge.
        float lid(inout float2 p, float4 eye, float up, float down, float shut)
        {
            if (shut <= 0 || eye.z <= 0) return 0;
            float2 q = along(p - eye.xy, eye.w);
            float round = 1 - pow(q.x / eye.z, 2);
            if (round <= 0) return 0;
            float top = -up * round, edge = lerp(top, down * round, shut), crease = top - 5;
            if (q.y <= crease || q.y >= edge + 0.6) return 0;
            float here = saturate((edge + 0.6 - q.y) / 1.2);
            q.y = crease + (min(q.y, edge) - crease) * (top - crease) / (edge - crease);
            p = eye.xy + along(q, -eye.w);
            return here;
        }

        fixed4 painted(float2 p) { return tex2Dlod(_MainTex, float4(p.x * _MainTex_TexelSize.x, 1 - p.y * _MainTex_TexelSize.y, 0, 0)); }

        fixed4 paint(float2 p)
        {
            p.y += _Shut.z * exp(-dot((p - _Brows.xy) / float2(14, 5), (p - _Brows.xy) / float2(14, 5)));
            p.y += _Shut.w * exp(-dot((p - _Brows.zw) / float2(14, 5), (p - _Brows.zw) / float2(14, 5)));
            float2 onLid = p;
            float lids = lid(onLid, _EyeL, _Lids.x, _Lids.y, _Shut.x);
            lids += lid(onLid, _EyeR, _Lids.z, _Lids.w, _Shut.y);

            float inside = 0, tooth = 0;
            if (_Lips.z > 0)
            {
                float2 q = along(p - _Lips.xy, _Lips.w);
                float close = exp(-pow(q.x / _Lips.z, 4) - pow(q.y / 12, 2));
                q.x /= lerp(1, _Talk.z, close);
                float u = q.x / _Lips.z, round = saturate(1 - u * u);
                float lips = _Talk.x * round, open = _Talk.y * pow(saturate(1 - u * u / 0.72), 0.7);
                float upper = lips - open * 0.18, lower = lips + open * 0.82;
                if (open > 0.05)
                {
                    float soft = 0.45;
                    inside = smoothstep(upper - soft, upper + soft, q.y) * (1 - smoothstep(lower - soft, lower + soft, q.y)) * saturate(open);
                    float teeth = min(open * 0.42, 4);
                    tooth = saturate((q.y - upper - 0.6) / 0.6) * saturate((upper + teeth - q.y) / 0.7) * saturate((0.68 - abs(u)) / 0.12) * saturate((open - 2.2) / 1.5);
                    if (q.y < lips - open * 0.18) q.y += open * 0.18 * saturate(1 - (upper - q.y) / 7);
                    else if (q.y > lower) q.y -= open * 0.82 * pow(saturate(1 - (q.y - lower) / 26), 1.3);
                    else q.y = lips;
                }
                p = _Lips.xy + along(q, -_Lips.w);
            }
            fixed4 c = painted(p);
            if (lids > 0) c = lerp(c, painted(onLid), saturate(lids));
            fixed3 mouth = lerp(fixed3(0.17, 0.06, 0.05), fixed3(0.8, 0.7, 0.61), tooth);
            c.rgb = lerp(c.rgb, mouth, inside);
            return c;
        }

        fixed4 shade(v2f i)
        {
            fixed4 c = paint(i.at);
            c.rgb = saturate(c.rgb * i.lit);
            return c;
        }

        fixed4 fragSolid(v2f i) : SV_Target
        {
            fixed4 c = shade(i);
            clip(c.a - 0.6);
            return c;
        }

        fixed4 fragSoft(v2f i) : SV_Target
        {
            fixed4 c = shade(i);
            clip(0.6 - c.a);
            return c;
        }

        sampler2D _First, _Second;
        float _Change;

        struct page { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };

        page vertPage(uint id : SV_VertexID)
        {
            page o;
            float2 corner = float2((id << 1) & 2, id & 2);
            o.vertex = float4(corner * 2 - 1, 0.5, 1);
            o.uv = corner;
            #if UNITY_UV_STARTS_AT_TOP
            o.uv.y = 1 - o.uv.y;
            #endif
            return o;
        }

        // Both were drawn onto nothing, which leaves their colours already multiplied by their alpha.
        fixed4 fragPage(page i) : SV_Target
        {
            fixed4 c = tex2D(_First, i.uv);
            if (_Change > 0)
            {
                // The new comes in over the old, which goes once the new is all there, so she never thins.
                fixed4 over = tex2D(_Second, i.uv) * saturate(_Change / 0.7);
                c = over + c * (1 - smoothstep(0.7, 1, _Change)) * (1 - over.a);
            }
            c.rgb /= max(c.a, 0.004);
            return c;
        }
        ENDCG

        Pass { Name "Solid" ZWrite On ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragSolid
            #pragma target 3.0
            ENDCG }

        Pass { Name "Soft" ZWrite Off ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragSoft
            #pragma target 3.0
            ENDCG }

        Pass { Name "Page" ZWrite Off ZTest Always Blend Off
            CGPROGRAM
            #pragma vertex vertPage
            #pragma fragment fragPage
            #pragma target 3.5
            ENDCG }
    }
}
