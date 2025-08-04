Shader "Custom/Vignette"
{
    Properties
    {
        _Color("Vignette Color", Color) = (0,0,0,1)
        _Radius("Radius", Range(0,1)) = 0.75
        _Smoothness("Smoothness", Range(0.01,1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" }
        Pass
        {
            ZTest Always Cull Off ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Radius;
            float _Smoothness;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
{
    float2 uv = i.uv - 0.5;

    // Better box vignette falloff
    float2 boxUV = abs(uv);
    float dist = pow(boxUV.x, 4.0) + pow(boxUV.y, 4.0);
    dist = pow(dist, 0.25);

    float mask = 1.0 - smoothstep(_Radius, _Radius - _Smoothness, dist);
    return fixed4(_Color.rgb, mask * _Color.a);
}

            ENDCG
        }
    }
}
