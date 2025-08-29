Shader "Unlit/BuildingShaderGhost" {
	Properties
	{
		_Color("Color (white = none)", COLOR) = (1,1,1,1)
		_MainTex("Texture", 2D) = "white" {}
		_CutOff("Cut off", Range(-0.001,1)) = 0.1
	}
		SubShader
		{
			Tags{ "RenderType" = "Transparent" "Queue" = "Geometry" }
			LOD 100

			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite off

			//Blend[_SrcBlend][_DstBlend]
			//ZWrite[_ZWrite]
			//ZTest Always
			ZTest Off

			Pass
			{
				Stencil
				{
					Ref 0
					Comp Equal
					Pass IncrSat
					Fail IncrSat
				}

				CGPROGRAM
					#pragma vertex vert
					#pragma fragment frag

					#include "UnityCG.cginc"

					uniform sampler2D _MainTex;
					uniform float4 _MainTex_ST;
					float4 _Color;
					float _CutOff;

					struct appdata
					{
						float4 vertex : POSITION;
						float2 uv : TEXCOORD0;
					};

					struct v2f
					{
						float4 vertex : SV_POSITION;
						float2 uv : TEXCOORD0;
					};

					v2f vert(appdata v)
					{
						v2f o;
						o.vertex = UnityObjectToClipPos(v.vertex);
						o.uv = TRANSFORM_TEX(v.uv, _MainTex);
						return o;
					}

					fixed4 frag(v2f i) : SV_Target
					{
						float4 color = tex2D(_MainTex, i.uv);

						color.rgb *= _Color.rgb;
						color.a *= _Color.a;

						if (color.a <= _CutOff)
						{
							discard;
						}
						return color;
					}
				ENDCG
			}

			Pass
			{
				Blend SrcAlpha OneMinusSrcAlpha
				ZWrite off

				Stencil
				{
					Ref 1
					Comp Less
				}

				CGPROGRAM
					#pragma vertex vert
					#pragma fragment frag

					#include "UnityCG.cginc"

					float4 _Color;
					uniform sampler2D _MainTex;

					struct appdata
					{
						float4 vertex : POSITION;
						float uv : TEXCOORD0;
					};

					struct v2f
					{
						float4 vertex : SV_POSITION;
						float uv : TEXCOORD0;
					};

					v2f vert(appdata v)
					{
						v2f o;
						o.vertex = UnityObjectToClipPos(v.vertex);
						o.uv = v.uv;
						return o;
					}

					fixed4 frag(v2f i) : SV_Target
					{
						fixed4 color = tex2D(_MainTex, i.uv);
						color.a = 0;
						return color;
					}
				ENDCG
			}

			Pass
			{
				Blend SrcAlpha OneMinusSrcAlpha

				Stencil
				{
					Ref 2
					Comp Less
				}

				CGPROGRAM
					#pragma vertex vert
					#pragma fragment frag

					#include "UnityCG.cginc"

					uniform sampler2D _MainTex;
					float4 _Color;

					struct appdata
					{
						float4 vertex : POSITION;
						float uv : TEXCOORD0;
					};

					struct v2f
					{
						float4 vertex : SV_POSITION;
						float uv : TEXCOORD0;
					};

					v2f vert(appdata v)
					{
						v2f o;
						o.vertex = UnityObjectToClipPos(v.vertex);
						o.uv = v.uv;
						return o;
					}

					fixed4 frag(v2f i) : SV_Target
					{
						fixed4 color = tex2D(_MainTex, i.uv);
						color.a = 0;
						return color;
					}

				ENDCG
			}
		}
}