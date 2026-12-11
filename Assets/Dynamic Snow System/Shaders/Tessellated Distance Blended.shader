Shader "Environment/SnowDeformation"
{
    Properties
    {
        _MainTex ("Snow Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (0.9,0.9,1,1)
        _HeightMap ("Height Map", 2D) = "white" {}
        _NormalMap ("Normal Map", 2D) = "bump" {}
        _Displacement ("Displacement", Range(0,0.5)) = 0.2
        _Tessellation ("Tessellation", Range(1,64)) = 16
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGINCLUDE
        #include "Tessellation.cginc"

        struct appdata
        {
            float4 vertex : POSITION;
            float3 normal : NORMAL;
            float4 tangent : TANGENT;
            float2 uv : TEXCOORD0;
        };

        struct v2f
        {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 worldPos : TEXCOORD1;
            float3 normal : TEXCOORD2;
        };

        sampler2D _HeightMap;
        float _Displacement;
        float _Tessellation;
        ENDCG

        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma hull hull
            #pragma domain domain
            #pragma target 4.6

            sampler2D _MainTex;
            sampler2D _NormalMap;
            float4 _BaseColor;

            v2f vert (appdata v)
            {
                v2f o;
                o.uv = v.uv;
                
                // 从高度图读取凹陷数据
                float height = tex2Dlod(_HeightMap, float4(v.uv,0,0)).r;
                
                // 应用顶点位移（反向凹陷）
                v.vertex.xyz -= v.normal * height * _Displacement;
                
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            // 曲面细分设置
            UnityTessellationFactors hsconst (InputPatch<appdata,3> v)
            {
                UnityTessellationFactors o;
                float4 ts = UnityEdgeLengthBasedTess(v[0].vertex, v[1].vertex, v[2].vertex, _Tessellation);
                o.edge[0] = ts.x;
                o.edge[1] = ts.y;
                o.edge[2] = ts.z;
                o.inside = ts.w;
                return o;
            }

            [UNITY_domain("tri")]
            v2f domain (UnityTessellationFactors tf, OutputPatch<appdata,3> vi, float3 bary : SV_DomainLocation)
            {
                appdata v;
                v.vertex = vi[0].vertex*bary.x + vi[1].vertex*bary.y + vi[2].vertex*bary.z;
                v.normal = vi[0].normal*bary.x + vi[1].normal*bary.y + vi[2].normal*bary.z;
                v.tangent = vi[0].tangent*bary.x + vi[1].tangent*bary.y + vi[2].tangent*bary.z;
                v.uv = vi[0].uv*bary.x + vi[1].uv*bary.y + vi[2].uv*bary.z;
                return vert(v);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 基础颜色
                fixed4 col = tex2D(_MainTex, i.uv) * _BaseColor;
                
                // 法线贴图
                float3 normal = UnpackNormal(tex2D(_NormalMap, i.uv));
                
                // 光照计算
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float diff = max(dot(normalize(i.normal), lightDir), 0);
                col.rgb *= diff * _LightColor0.rgb;
                
                return col;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}