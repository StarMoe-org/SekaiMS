// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Mysekai/UI/GaugeStep"
{
Properties {
[PerRendererData] _MainTex ("Sprite Texture (sRGB)", 2D) = "white" {}
_Color ("Tint", Color) = (1,1,1,1)
_StencilComp ("Stencil Comparison", Float) = 8
_Stencil ("Stencil ID", Float) = 0
_StencilOp ("Stencil Operation", Float) = 0
_StencilWriteMask ("Stencil Write Mask", Float) = 255
_StencilReadMask ("Stencil Read Mask", Float) = 255
_ColorMask ("Color Mask", Float) = 15
[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
[Space] [NoScaleOffset] _GaugeTex ("ゲージテクスチャ", 2D) = "white" {}
_GaugeColor ("ゲージのカラー1", Color) = (0,0,0,0)
_GaugeProgress ("ゲージ塗りつぶし 1", Range(0,1)) = 1
_GaugeColor2 ("ゲージのカラー2", Color) = (0,0,0,0)
_GaugeProgress2 ("ゲージ塗りつぶし 2", Range(0,1)) = 1
}
SubShader {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Name "Default"
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask [_ColorMask]
Cull Off
ZTest [unity_GUIZTestMode]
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
#pragma multi_compile _ UNITY_UI_ALPHACLIP
#pragma multi_compile _ UNITY_UI_CLIP_RECT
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
uniform 	mediump vec4 _Color;
uniform 	vec4 _MainTex_ST;
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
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
    u_xlat0 = in_COLOR0 * _Color;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1 = in_POSITION0;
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
uniform 	mediump vec4 _TextureSampleAdd;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
uniform 	mediump float _GaugeProgress;
uniform 	mediump vec4 _GaugeColor;
uniform 	mediump float _GaugeProgress2;
uniform 	mediump vec4 _GaugeColor2;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _GaugeTex;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
in highp vec4 vs_TEXCOORD1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in highp vec4 vs_TEXCOORD1;
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
mediump vec2 u_xlat16_0;
bvec4 u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec4 u_xlat2;
#else
mediump vec4 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump vec2 u_xlat16_2;
bvec3 u_xlatb2;
#endif
mediump vec3 u_xlat16_3;
#if defined(UNITY_UI_CLIP_RECT)
mediump vec4 u_xlat16_4;
bool u_xlatb10;
mediump float u_xlat16_18;
#else
mediump vec3 u_xlat16_5;
#endif
#else
mediump vec4 u_xlat16_0;
bvec3 u_xlatb0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_5;
#else
mediump vec3 u_xlat16_4;
#endif
#endif
void main()
{
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlatb0.zw = greaterThanEqual(_ClipRect.zzzw, vs_TEXCOORD1.xxxy).zw;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat0.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat0.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat0.xy = u_xlat0.zw * u_xlat0.xy;
    u_xlat0.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
    u_xlat2 = u_xlat1 * vs_COLOR0;
    u_xlat16_3.xyz = (-u_xlat1.xyz) * vs_COLOR0.xyz + _GaugeColor.xyz;
    u_xlat16_18 = u_xlat2.w * u_xlat0.x + -0.00100000005;
    u_xlat0.x = u_xlat0.x * u_xlat2.w;
    SV_Target0.w = u_xlat0.x;
    u_xlatb0.x = u_xlat16_18<0.0;
    if(u_xlatb0.x){discard;}
    u_xlat16_0.xy = texture(_GaugeTex, vs_TEXCOORD0.xy).xw;
    u_xlatb10 = _GaugeProgress>=u_xlat16_0.x;
    u_xlat16_4.xy = (bool(u_xlatb10)) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat16_18 = u_xlat16_0.y * u_xlat16_4.x;
    u_xlat16_18 = u_xlat16_18 * _GaugeColor.w;
    u_xlat16_3.xyz = vec3(u_xlat16_18) * u_xlat16_3.xyz + u_xlat2.xyz;
    u_xlat16_4.xzw = (-u_xlat16_3.xyz) + _GaugeColor2.xyz;
    u_xlatb0.x = _GaugeProgress2>=u_xlat16_0.x;
    u_xlat16_18 = (u_xlatb0.x) ? 1.0 : 0.0;
    u_xlat16_18 = u_xlat16_4.y + u_xlat16_18;
    u_xlat16_18 = max(u_xlat16_18, 0.0);
    u_xlat16_18 = u_xlat16_0.y * u_xlat16_18;
    u_xlat16_18 = u_xlat16_18 * _GaugeColor2.w;
    SV_Target0.xyz = vec3(u_xlat16_18) * u_xlat16_4.xzw + u_xlat16_3.xyz;
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0 + _TextureSampleAdd;
    u_xlat16_1.x = u_xlat0.w * vs_COLOR0.w + -0.00100000005;
    u_xlatb2.x = u_xlat16_1.x<0.0;
    if(u_xlatb2.x){discard;}
    u_xlat16_2.xy = texture(_GaugeTex, vs_TEXCOORD0.xy).xw;
    u_xlatb2.z = _GaugeProgress2>=u_xlat16_2.x;
    u_xlatb2.x = _GaugeProgress>=u_xlat16_2.x;
    u_xlat16_1.x = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_1.y = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_1.z = (u_xlatb2.x) ? float(-1.0) : float(-0.0);
    u_xlat16_1.x = u_xlat16_1.z + u_xlat16_1.x;
    u_xlat16_5.x = u_xlat16_2.y * u_xlat16_1.y;
    u_xlat16_5.x = u_xlat16_5.x * _GaugeColor.w;
    u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
    u_xlat16_1.x = u_xlat16_2.y * u_xlat16_1.x;
    u_xlat16_1.x = u_xlat16_1.x * _GaugeColor2.w;
    u_xlat16_3.xyz = (-u_xlat0.xyz) * vs_COLOR0.xyz + _GaugeColor.xyz;
    u_xlat0 = u_xlat0 * vs_COLOR0;
    u_xlat16_5.xyz = u_xlat16_5.xxx * u_xlat16_3.xyz + u_xlat0.xyz;
    SV_Target0.w = u_xlat0.w;
    u_xlat16_3.xyz = (-u_xlat16_5.xyz) + _GaugeColor2.xyz;
    SV_Target0.xyz = u_xlat16_1.xxx * u_xlat16_3.xyz + u_xlat16_5.xyz;
#endif
#else
    u_xlat16_0.xy = texture(_GaugeTex, vs_TEXCOORD0.xy).xw;
    u_xlatb0.z = _GaugeProgress2>=u_xlat16_0.x;
    u_xlatb0.x = _GaugeProgress>=u_xlat16_0.x;
    u_xlat16_1.x = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_1.y = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_1.z = (u_xlatb0.x) ? float(-1.0) : float(-0.0);
    u_xlat16_1.x = u_xlat16_1.z + u_xlat16_1.x;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_5.x = u_xlat16_0.y * u_xlat16_1.y;
    u_xlat16_5.x = u_xlat16_5.x * _GaugeColor.w;
#else
    u_xlat16_4.x = u_xlat16_0.y * u_xlat16_1.y;
    u_xlat16_4.x = u_xlat16_4.x * _GaugeColor.w;
#endif
    u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
    u_xlat16_1.x = u_xlat16_0.y * u_xlat16_1.x;
    u_xlat16_1.x = u_xlat16_1.x * _GaugeColor2.w;
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0 + _TextureSampleAdd;
    u_xlat16_2.xyz = (-u_xlat0.xyz) * vs_COLOR0.xyz + _GaugeColor.xyz;
    u_xlat0 = u_xlat0 * vs_COLOR0;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_5.xyz = u_xlat16_5.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = (-u_xlat16_5.xyz) + _GaugeColor2.xyz;
    SV_Target0.xyz = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat16_5.xyz;
    u_xlatb0.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.y = u_xlatb0.y ? float(1.0) : 0.0;
;
    u_xlatb3.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat3.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat3.y = u_xlatb3.y ? float(1.0) : 0.0;
;
    u_xlat0.xy = u_xlat0.xy * u_xlat3.xy;
    u_xlat0.x = u_xlat0.y * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.w;
    SV_Target0.w = u_xlat0.x;
#else
    u_xlat16_4.xyz = u_xlat16_4.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    SV_Target0.w = u_xlat0.w;
    u_xlat16_2.xyz = (-u_xlat16_4.xyz) + _GaugeColor2.xyz;
    SV_Target0.xyz = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat16_4.xyz;
#endif
#endif
    return;
}
#endif
ENDGLSL
}
}
}
