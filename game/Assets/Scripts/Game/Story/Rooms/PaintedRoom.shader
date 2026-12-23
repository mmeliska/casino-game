// Draws one layer of a 3D room (RoomSkin) into its picture (RoomPicture), back to front: the room,
// what's in the middle of it, what's nearest. The meshes hold where each point was painted and how
// near it is, which is all a step aside or forward needs, since the painting is itself a view in
// perspective. From where it was painted it's the painting.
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
                fixed3 c = tex2D(_MainTex, uv).rgb;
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
