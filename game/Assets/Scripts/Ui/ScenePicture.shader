// The UI shader behind PictureGrade: a uGUI image drawn with a brightness, saturation,
// contrast, light colour, a small blur and a vignette, all set per material. Used for a
// scene's plate (dimmed and softened behind a conversation), the figures (the room's light)
// and their shadows (blurred, in the image's own black). The art itself is never changed.
Shader "Starflare/Scene Picture"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Brightness ("Brightness", Float) = 1
        _Saturation ("Saturation", Float) = 1
        _Contrast ("Contrast", Float) = 1
        _Blur ("Blur (uv)", Vector) = (0,0,0,0)
        _Light ("Light (rgb, strength in a)", Color) = (1,1,1,0)
        _Vignette ("Vignette (centre uv, radius, strength)", Vector) = (0.5,0.5,1,0)
        _Shape ("Shape (aspect, feather)", Vector) = (1,1,0,0)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _Brightness, _Saturation, _Contrast;
            float4 _Blur, _Light, _Vignette, _Shape;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.uv);

                // A 3x3 tent around the pixel, only while there's a blur to draw: nine taps,
                // never more, so a full-screen plate stays cheap on a phone.
                if (_Blur.x > 0 || _Blur.y > 0)
                {
                    float2 d = _Blur.xy;
                    float2 e = d * 0.7071;
                    c = c * 0.2
                        + (tex2D(_MainTex, i.uv + float2(d.x, 0)) + tex2D(_MainTex, i.uv - float2(d.x, 0))
                         + tex2D(_MainTex, i.uv + float2(0, d.y)) + tex2D(_MainTex, i.uv - float2(0, d.y))) * 0.12
                        + (tex2D(_MainTex, i.uv + e) + tex2D(_MainTex, i.uv - e)
                         + tex2D(_MainTex, i.uv + float2(e.x, -e.y)) + tex2D(_MainTex, i.uv + float2(-e.x, e.y))) * 0.08;
                }

                float3 rgb = c.rgb;
                float grey = dot(rgb, float3(0.299, 0.587, 0.114));
                rgb = lerp(grey.xxx, rgb, _Saturation);
                rgb = (rgb - 0.5) * _Contrast + 0.5;
                rgb *= _Brightness;
                rgb *= lerp(float3(1, 1, 1), _Light.rgb, _Light.a);

                if (_Vignette.w > 0)
                {
                    float2 delta = (i.uv - _Vignette.xy) * float2(_Shape.x, 1);
                    float r = length(delta) / max(_Vignette.z, 0.001);
                    rgb *= 1 - _Vignette.w * smoothstep(1 - _Shape.y, 1, r);
                }

                return fixed4(saturate(rgb) * i.color.rgb, c.a * i.color.a);
            }
            ENDCG
        }
    }
}
