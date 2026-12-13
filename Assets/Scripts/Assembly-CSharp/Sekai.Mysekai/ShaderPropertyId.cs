using Sekai.Mysekai.Rendering;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class ShaderPropertyId
	{
		public static class Tree
		{
			public static readonly int RareOverlayTexture = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RareOverlayTexture");

			public static readonly int TreeRarityType = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_TreeRarityType");

			public static readonly int HeightFadePosition = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadePosition");

			public static readonly int HeightFadeLength = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadeLength");

			public static readonly int HeightFadeRcpLength = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadeRcpLength");

			public static readonly int HeightFadeStartTimeRcpLength = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadeStartTimeRcpLength");
		}

		public static class Ground
		{
			public static readonly int HeightFadePosition = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadePosition");

			public static readonly int HeightFadeLength = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadeLength");

			public static readonly int HeightFadeRcpLength = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadeRcpLength");

			public static readonly int HeightFadeStartTimeRcpLength = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_HeightFadeStartTimeRcpLength");

			public static readonly int BaseOpacity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_BaseOpacity");
		}

		public static class Character
		{
			public static readonly int MainTex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTex");

			public static readonly int OutlineColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterOutlineColor");

			public static readonly int OutlineDepthOffset = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterOutlineDepthOffset");

			public static readonly int OutlineWidth = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterOutlineWidth");

			public static readonly int OutlineWidthMinRate = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterOutlineWidthMinRate");

			public static readonly int OutlineWidthMaxRate = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterOutlineWidthMaxRate");

			public static readonly int StencilShadowColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterStencilShadowColor");

			public static readonly int HeadPosition = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterHeadPosition");

			public static readonly int Brightness = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Brightness");

			public static readonly int BodyMaskTex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_BodyMaskTex");

			public static readonly int EyebrowTex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EyebrowTex");

			public static readonly int EyebrowClip = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EyebrowClip");

			public static readonly int EyebrowAlpha = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EyebrowAlpha");

			public static readonly int CharacterShaderUsage = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_CharacterShaderUsage");

			public static readonly int FaceSphereShadowEdge = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FaceSphereShadowEdge");

			public static readonly int FaceSphereShadowSmoothness = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FaceSphereShadowSmoothness");

			public static readonly int EyebrowStencil = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EyebrowStencil");
		}

		public static class DropItem
		{
			public static readonly int PhenomenaLightIntensity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDropItemPhenomenaLightIntensity");

			public static readonly int NormalShadingEdgeSmoothness = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDropItemShadingEdgeSmoothness");

			public static readonly int NormalShadingEdgeThreshold = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDropItemShadingEdgeThreshold");

			public static readonly int NormalShadingIntensity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDropItemNormalShadingIntensity");
		}

		public static class Fixture
		{
			public static readonly int OutlineColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiItemOutlineColor");

			public static readonly int OutlineDepthOffset = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiItemOutlineDepthOffset");

			public static readonly int OutlineWidth = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiItemOutlineWidth");

			public static readonly int OutlineWidthMinRate = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiItemOutlineWidthMinRate");

			public static readonly int OutlineWidthMaxRate = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiItemOutlineWidthMaxRate");
		}

		public static class EffectUberUnlit
		{
			public static readonly int PhenomenaLightEnabled = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_PhenomenaLightEnabled");

			public static readonly int PhenomenaLightingEnabled = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_PhenomenaLightingEnabled");
		}

		public static class Grid
		{
			public static readonly int HighlightColor = global::UnityEngine.Shader.PropertyToID("_HighlightColor");

			public static readonly int FixtureExistColor = global::UnityEngine.Shader.PropertyToID("_FixtureExistColor");

			public static readonly int HidedFixtureColor = global::UnityEngine.Shader.PropertyToID("_HidedFixtureColor");

			public static readonly int HidedFixtureColor2 = global::UnityEngine.Shader.PropertyToID("_HidedFixtureColor2");

			public static readonly int MotionAreaColor = global::UnityEngine.Shader.PropertyToID("_MotionAreaColor");

			public static readonly int MotionAreaColor2 = global::UnityEngine.Shader.PropertyToID("_MotionAreaColor2");

			public static readonly int MotionDisableAreaColor = global::UnityEngine.Shader.PropertyToID("_MotionDisableAreaColor");

			public static readonly int MotionDisableAreaColor2 = global::UnityEngine.Shader.PropertyToID("_MotionDisableAreaColor2");

			public static readonly int MotionConflictArea = global::UnityEngine.Shader.PropertyToID("_MotionConflictArea");

			public static readonly int MotionConflictArea2 = global::UnityEngine.Shader.PropertyToID("_MotionConflictArea2");
		}

		public static class ObjectShader
		{
			public static readonly int ObjectShaderUsage = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ObjectShaderUsage");

			public static readonly int GroundObjectBlendMode = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_GroundObjectBlendMode");

			public static readonly int FixtureObjectBlendMode = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FixtureObjectBlendMode");

			public static readonly int FieldObjectBlendMode = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FieldObjectBlendMode");

			public static readonly int UseAlphaClip = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseAlphaClip");

			public static readonly int BaseOpacity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_BaseOpacity");

			public static readonly int ShowBaseOpacity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Show_BaseOpacity");

			public static readonly int AdditiveColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_AdditiveColor");

			public static readonly int DisableDither = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_DisableDither");

			public static readonly int MysekaiShaderDebugMode = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiShaderDebugMode");

			public static readonly int OverrideShadingParameter = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_OverrideShadingParameter");

			public static readonly int LocalShadingIntensity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_LocalShadingIntensity");

			public static readonly int LocalEdgeThreshold = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_LocalEdgeThreshold");

			public static readonly int LocalEdgeSmoothness = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_LocalEdgeSmoothness");

			public static readonly int ShadeIntensity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ShadeIntensity");

			public static readonly int AlphaClip = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_AlphaClip");

			public static readonly int UsePhenomenaLighting = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UsePhenomenaLighting");

			public static readonly int UseVertexColorBlend = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseVertexColorBlend");

			public static readonly int UseVertexAlphaOpacity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseVertexAlphaOpacity");

			public static readonly int ShowVertexAlphaOpacity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Show_VertexAlphaOpacity");

			public static readonly int ShowAlphaClip = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Show_AlphaClip");

			public static readonly int ShowCulling = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Show_Culling");

			public static readonly int MainTextureUVSelectionMode = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTextureUVSelectionMode");

			public static readonly int MainTextureUVSelection_UVs = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTextureUVSelection_UVs");

			public static readonly int MainTextureUV = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_BaseTextureMappingMode");

			public static readonly int UVSelection = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UVSelection");

			public static readonly int AlphaTilingOffset = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_AlphaTilingOffset");

			public static readonly int MainTextureLocalMapping = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTextureLocalMapping");

			public static readonly int MysekaiCharacterFaceShadowMinAttenuation = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterFaceShadowMinAttenuation");

			public static readonly int EnableManualEmission = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EnableManualEmission");

			public static readonly int MainTextureUVScrollX = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTex_UVScrollX");

			public static readonly int UseReflection = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseReflection");

			public static readonly int ReflectionCubeMap = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ReflectionCubeMap");

			public static readonly int ReflectionFresnelPower = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ReflectionFresnelPower");

			public static readonly int ReflectionIntensity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ReflectionIntensity");

			public static readonly int RoadTextureScale = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadTextureScale");

			public static readonly int RoadShadowSize = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadShadowSize");

			public static readonly int RoadShadowIntensity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadShadowIntensity");

			public static readonly int RoadShadowExponent = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadShadowExponent");

			public static readonly int RoadCornerScale = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadCornerScale");

			public static readonly int RoadCornerExponent = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadCornerExponent");

			public static readonly int RoadEdgeShadowIntensity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadEdgeShadowIntensity");

			public static readonly int RoadEdgeShadowSize = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadEdgeShadowSize");

			public static readonly int RoadConnectXPlus = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadConnectXPlus");

			public static readonly int RoadConnectXMinus = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadConnectXMinus");

			public static readonly int RoadConnectYPlus = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadConnectYPlus");

			public static readonly int RoadConnectYMinus = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RoadConnectYMinus");

			public static readonly int InstanceStartIndex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_InstanceStartIndex");

			public static readonly int EdgeThreshold = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_GlobalEdgeThreshold");

			public static readonly int EdgeSmoothness = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_GlobalEdgeSmoothness");

			public static readonly int ShadowMaskEdge1 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ShadowMaskEdge1");

			public static readonly int ShadowMaskEdge2 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ShadowMaskEdge2");

			public static readonly int DebugShadowMask = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_DebugShadowMask");

			public static readonly int EmissionMaskTex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EmissionMaskTex");

			public static readonly int EmissionUVSelection = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EmissionUVSelection");

			public static readonly int BrightPhenomenaEmission = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_BrightPhenomenaEmission");

			public static readonly int DarkPhenomenaEmission = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_DarkPhenomenaEmission");

			public static readonly int PhenomenaEmissionOverrideMode = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_PhenomenaEmissionOverrideMode");

			public static readonly int UseFresnel = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseFresnel");

			public static readonly int FresnelPower = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FresnelPower");

			public static readonly int FresnelColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FresnelColor");

			public static readonly int LayerTex1 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_LayerTex1");

			public static readonly int LayerTex2 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_LayerTex2");

			public static readonly int LayerTex3 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_LayerTex3");
		}

		public static class SiteExtension
		{
			public static readonly int SiteExtensionRadius = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionRadius");

			public static readonly int SiteExtensionInnerRadius = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionInnerRadius");

			public static readonly int SiteExtensionCenter = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionCenter");

			public static readonly int SiteExtensionSmoothness = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionSmoothness");

			public static readonly int SiteExtensionEdgeColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionEdgeColor");

			public static readonly int SiteExtensionFadeColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionFadeColor");

			public static readonly int SiteFadeMinRadius = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionFadeMinRadius");

			public static readonly int SiteFadeMaxRadius = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionFadeMaxRadius");

			public static readonly int SiteExtensionLimitLineWidth = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SiteExtensionLimitLineWidth");
		}

		public static readonly int EnvironmentAmbientLightColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiEnvironmentAmbientLightColor");

		public static readonly int CharacterAmbientLightColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiCharacterAmbientLightColor");

		public static readonly int DirectionalLightVector = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDirectionalLightVector");

		public static readonly int DirectionalLightColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDirectionalLightColor");

		public static readonly int CharacterShade1SkinColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_CharacterShade1SkinColor");

		public static readonly int FixtureShadeColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiFixtureShadeColor");

		public static readonly int DropShadowColor1 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDropShadowColor1");

		public static readonly int DropShadowColor2 = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDropShadowColor2");

		public static readonly int DropShadowEdgeSize = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiDropShadowEdgeSize");

		public static readonly int WindSpeed = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_WindSpeed");

		public static readonly int WindColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_WindColor");

		public static readonly int VertexWaveAnimationAmount = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_VertexWaveAnimationAmount");

		public static readonly int VertexWaveExponent = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_VertexWaveExponent");

		public static readonly int VertexRandomAnimationAmount = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_VertexRandomAnimationAmount");

		public static readonly int VertexRandomAnimationSpeed = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_VertexRandomAnimationSpeed");

		public static readonly int WindWaveDistortionAmount = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_WindWaveDistortionAmount");

		public static readonly int WindWaveDistortionFrequency = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_WindWaveDistortionFrequency");

		public static readonly int WindNoiseTexture = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_WindNoiseTexture");

		public static readonly int CloudShadowTexture = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_CloudShadowTexture");

		public static readonly int CloudShadowTextureScale = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_CloudShadowTextureScale");

		public static readonly int CloudShadowParameter = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_CloudShadowParameter");

		public static readonly int CloudShadowOpacity = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_CloudShadowOpacity");

		public static readonly int CloudScrollSpeed = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_CloudScrollSpeed");

		public static readonly int EyebrowTexture = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_EyebrowTex");

		public static readonly int SrcBlend = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SrcBlend");

		public static readonly int DstBlend = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_DstBlend");

		public static readonly int ZTest = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ZTest");

		public static readonly int ZWrite = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ZWrite");

		public static readonly int Stencil = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Stencil");

		public static readonly int StencilComp = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_StencilComp");

		public static readonly int StencilOp = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_StencilOp");

		public static readonly int StencilFail = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_StencilFail");

		public static readonly int StencilZFail = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_StencilZFail");

		public static readonly int ColorMask = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ColorMask");

		public static readonly int BaseMap = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_BaseMap");

		public static readonly int MainTex = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MainTex");

		public static readonly int Cull = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Cull");

		public static readonly int OverlayColorMap = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_OverlayColorMap");

		public static readonly int ScreenParams = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ScreenParams");

		public static readonly int MysekaiScreenParams = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiScreenParams");

		public static readonly int UseRare = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseRare");

		public static readonly int SkipPhenomenaLighting = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_SkipPhenomenaLighting");

		public static readonly int UseObject3DPreviewLight = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseObject3DPreviewLight");

		public static readonly int FixtureShaderUsage = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_FixtureShaderUsage");

		public static readonly int UseDither = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseDither");

		public static readonly int DisableDither = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_DisableDither");

		public static readonly int UseCameraDither = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_UseCameraDither");

		public static readonly int ReceiveShadowsOff = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_ReceiveShadow");

		public static readonly int BlendMode = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_BlendMode");

		public static readonly int RenderPriority = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_RenderPriority");

		public static readonly int ShowRenderPriority = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_Show_RenderPriority");

		public static readonly int PhenomenaEmissionType = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiPhenomenaEmissionType");

		public static readonly int SkyBottomColor = global::Sekai.Mysekai.Rendering.MysekaiShaderProperty.CreateProperty("_MysekaiSkyBottomColor");
	}
}
