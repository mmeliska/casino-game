// Draws a figure made of code (InkMesh) into its own texture: flat colour from the vertices,
// nothing else. The mesh carries a depth per part, front parts nearer, so the three passes can
// go one after another over the whole figure and still overlap in order: the fills, then the
// shading, which only lands where its own part is the one showing (ZTest Equal, which is what
// clips it), then the ink, which a nearer part covers.
Shader "Starflare/Ink Figure"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Cull Off
        Lighting Off
        // The texture keeps a true alpha, so the stage can fade it and blur it for a shadow.
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        CGINCLUDE
        #include "UnityCG.cginc"

        // Scale in xy and offset in zw, from the figure's units to the texture.
        float4 _FigureMap;

        struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; };
        struct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; };

        v2f vert(appdata v)
        {
            v2f o;
            o.vertex = float4(v.vertex.xy * _FigureMap.xy + _FigureMap.zw, 0, 1);
            #if defined(UNITY_REVERSED_Z)
            o.vertex.z = v.vertex.z;
            #else
            o.vertex.z = 1 - 2 * v.vertex.z;
            #endif
            o.color = v.color;
            return o;
        }

        fixed4 frag(v2f i) : SV_Target { return i.color; }
        ENDCG

        Pass { Name "Fill" ZWrite On ZTest LEqual
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }

        Pass { Name "Shade" ZWrite Off ZTest Equal
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }

        Pass { Name "Ink" ZWrite Off ZTest LEqual
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG }
    }
}
