Shader "UI/GradientImageWithAngle"
{
    Properties
    {
        _ColorA("Color A", Color) = (1,1,1,1)
        _ColorB("Color B", Color) = (0,0,0,1)
        _MainTex("Texture", 2D) = "white" {}
        _Angle("Gradient Angle", Range(0, 360)) = 90
    }

    SubShader
    {
        Tags {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanvasUI" = "True"
        }
        LOD 100

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _ColorA;
            fixed4 _ColorB;
            float _Angle;

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 texColor = tex2D(_MainTex, i.uv);

                // 将角度转换为弧度
                float rad = radians(_Angle);

                // 计算方向向量（归一化的）
                float2 dir = float2(cos(rad), sin(rad));

                // 将uv (0~1) 映射到 (-0.5 ~ 0.5)
                float2 centeredUV = i.uv - 0.5;

                // 根据方向做点积，得到渐变插值
                float t = dot(centeredUV, dir) + 0.5; // +0.5使范围落在0~1

                // Clamp，防止超出范围
                t = saturate(t);

                fixed4 gradient = lerp(_ColorA, _ColorB, t);
                return texColor * gradient;
            }

            ENDCG
        }
    }
}
