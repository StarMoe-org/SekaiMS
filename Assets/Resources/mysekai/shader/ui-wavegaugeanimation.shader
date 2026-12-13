// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Mysekai/UI/UI_WaveGaugeAnimation"
{
Properties {
_ColorBottom_WaveBack ("Color Bottom Wave Back", Color) = (1,1,1,1)
_ColorTop_WaveBack ("Color Top Wave Back", Color) = (0,0,0,1)
_Frequency_WaveBack ("Frequency Wave Back", Range(0.1,10)) = 1
_Speed_WaveBack ("Speed Wave Back", Range(0,10)) = 1
_Amplitude_WaveBack ("Amplitude Wave Back", Range(0,1)) = 0.5
_Height_WaveBack ("Height Wave Back", Range(0,1)) = 1
_WaveUOffset_WaveBack ("Wave U Offset Wave Back", Range(0,1)) = 0
_ColorBottom_WaveFront ("Color Bottom Wave Front", Color) = (1,1,1,1)
_ColorTop_WaveFront ("Color Top Wave Front", Color) = (0,0,0,1)
_Frequency_WaveFront ("Frequency Wave Front", Range(0.1,10)) = 1
_Speed_WaveFront ("Speed Wave Front", Range(0,10)) = 1
_Amplitude_WaveFront ("Amplitude Wave Front", Range(0,1)) = 0.5
_Height_WaveFront ("Height Wave Front", Range(0,1)) = 1
_WaveUOffset_WaveFront ("Wave U Offset Wave Front", Range(0,1)) = 0
_Color ("Color", Color) = (1,1,1,1)
_Alpha ("Alpha", Range(0,1)) = 1
_MainTex ("MainTex", 2D) = "white" {}
_Stencil ("Stencil Value", Float) = 0
_StencilComp ("Stencil Comparison", Float) = 8
_StencilOp ("Stencil Operation", Float) = 0
_StencilReadMask ("Stencil Read Mask", Float) = 255
_StencilWriteMask ("Stencil Write Mask", Float) = 255
_ColorMask ("Color Mask", Float) = 15
}
SubShader {
Tags { "QUEUE"="Overlay" "RenderType"="Transparent" }
LOD 100
Pass {
Name "Wave"
Tags { "QUEUE"="Overlay" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask [_ColorMask]
Cull Off
ZTest LEqual
ZWrite Off
ZClip True
AlphaToMask Off
Offset 0, 0
Stencil {
Ref [_Stencil]
ReadMask [_StencilReadMask]
WriteMask [_StencilWriteMask]
Comp [_StencilComp]
Pass [_StencilOp]
}
GLSLPROGRAM
#ifdef VERTEX
#version 300 es
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	float _WaveUOffset_WaveBack;
uniform 	float _WaveUOffset_WaveFront;
uniform 	mediump vec4 _Color;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
highp  vec4 phase0_Output0_1;
out highp vec2 vs_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD2;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    phase0_Output0_1.z = in_TEXCOORD0.x + _WaveUOffset_WaveBack;
    phase0_Output0_1.xyw = in_TEXCOORD0.xyy;
    vs_COLOR0 = in_COLOR0 * _Color;
    vs_TEXCOORD2.x = in_TEXCOORD0.x + _WaveUOffset_WaveFront;
    vs_TEXCOORD2.y = in_TEXCOORD0.y;
vs_TEXCOORD0 = phase0_Output0_1.xy;
vs_TEXCOORD1 = phase0_Output0_1.zw;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	mediump vec4 _ColorBottom_WaveBack;
uniform 	mediump vec4 _ColorTop_WaveBack;
uniform 	float _Frequency_WaveBack;
uniform 	float _Speed_WaveBack;
uniform 	float _Amplitude_WaveBack;
uniform 	float _Height_WaveBack;
uniform 	mediump vec4 _ColorBottom_WaveFront;
uniform 	mediump vec4 _ColorTop_WaveFront;
uniform 	float _Frequency_WaveFront;
uniform 	float _Speed_WaveFront;
uniform 	float _Amplitude_WaveFront;
uniform 	float _Height_WaveFront;
uniform 	mediump float _Alpha;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp vec2 vs_TEXCOORD0;
in highp vec2 vs_TEXCOORD1;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
int u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec4 u_xlat3;
float u_xlat4;
int u_xlati4;
float u_xlat8;
int u_xlati8;
int op_not(int value) { return -value - 1; }
ivec2 op_not(ivec2 a) { a.x = op_not(a.x); a.y = op_not(a.y); return a; }
ivec3 op_not(ivec3 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); return a; }
ivec4 op_not(ivec4 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); a.w = op_not(a.w); return a; }
void main()
{
    u_xlat0.x = sin(_Time.y);
    u_xlat0.x = u_xlat0.x * 0.100000001 + 0.899999976;
    u_xlat0.x = u_xlat0.x * _Amplitude_WaveBack;
    u_xlat4 = _Time.y + 3.14159012;
    u_xlat4 = sin(u_xlat4);
    u_xlat4 = u_xlat4 * 0.100000001 + 0.899999976;
    u_xlat0.y = u_xlat4 * _Amplitude_WaveFront;
    u_xlat8 = _Time.y * _Speed_WaveBack + vs_TEXCOORD1.x;
    u_xlat0.z = u_xlat8 * _Frequency_WaveBack;
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.5, 0.5, 6.28318024);
    u_xlat8 = sin(u_xlat0.z);
    u_xlat8 = u_xlat8 + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat8 + _Height_WaveBack;
    u_xlat8 = _Time.y * _Speed_WaveFront + vs_TEXCOORD2.x;
    u_xlat8 = u_xlat8 * _Frequency_WaveFront;
    u_xlat8 = u_xlat8 * 6.28318024;
    u_xlat8 = sin(u_xlat8);
    u_xlat8 = u_xlat8 + 1.0;
    u_xlat4 = u_xlat0.y * u_xlat8 + _Height_WaveFront;
    u_xlati4 = int((u_xlat4>=vs_TEXCOORD0.y) ? 0xFFFFFFFFu : uint(0));
    u_xlati8 = op_not(u_xlati4);
    u_xlatb0 = u_xlat0.x<vs_TEXCOORD0.y;
    u_xlati0 = u_xlatb0 ? u_xlati8 : int(0);
    if((u_xlati0)!=0){discard;}
    u_xlat1 = (-_ColorBottom_WaveBack) + _ColorTop_WaveBack;
    u_xlat1 = vs_TEXCOORD0.yyyy * u_xlat1 + _ColorBottom_WaveBack;
    u_xlat16_2 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat1 * u_xlat16_2;
    u_xlat1 = u_xlat1 * vec4(_Alpha);
    u_xlat3 = (-_ColorBottom_WaveFront) + _ColorTop_WaveFront;
    u_xlat3 = vs_TEXCOORD0.yyyy * u_xlat3 + _ColorBottom_WaveFront;
    u_xlat2 = u_xlat16_2 * u_xlat3;
    u_xlat2 = u_xlat2 * vec4(_Alpha);
    u_xlat16_2 = u_xlat2 * vs_COLOR0;
    u_xlat16_1 = u_xlat1 * vs_COLOR0;
    SV_Target0 = (int(u_xlati4) != 0) ? u_xlat16_2 : u_xlat16_1;
    return;
}
#endif
ENDGLSL
}
}
Fallback "UI/Default"
}
