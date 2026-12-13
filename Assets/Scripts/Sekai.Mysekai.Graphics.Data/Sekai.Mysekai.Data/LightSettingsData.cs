using System;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class LightSettingsData
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[キャラクター] Directional Light カラー")]
		private global::UnityEngine.Color characterDirectionalLightColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[キャラクター / Face] 1影の色")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("characterShadeSkinColor1")]
		private global::UnityEngine.Color characterShadeSkinColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("characterShadeSkinColor")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[キャラクター / Body] 1影の色")]
		private global::UnityEngine.Color characterBodyShadeColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		[global::UnityEngine.HeaderAttribute("[背景] Directional Light カラー")]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("directionalLightColor")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color phenomenaDirectionalLightColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("fixtureShadeColor")]
		[global::UnityEngine.HeaderAttribute("[背景] 1影の色")]
		private global::UnityEngine.Color phenomenaShadeColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		[global::UnityEngine.HeaderAttribute("[ライト] Directional Light ヨコの向き (0 ~ 360)")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-360f, 360f)]
		private float angleXZ;

		[global::UnityEngine.RangeAttribute(0f, 90f)]
		[global::UnityEngine.HeaderAttribute("[ライト] Directional Light タテの向き (90: 真上, 0: 水平)")]
		[global::UnityEngine.SerializeField]
		private float angleY = 55f;

		[global::UnityEngine.HeaderAttribute("[ライト] ホームサイト用\u3000ライトの向き\u3000オーバーライド")]
		[global::UnityEngine.SerializeField]
		private OverrideLightAngleData _homeSiteLightAngleData = new OverrideLightAngleData();

		[global::UnityEngine.HeaderAttribute("[落ち影] カラー")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color dropShadowColor1 = new global::UnityEngine.Color
		{
			a = 0.3f
		};

		[global::UnityEngine.HeaderAttribute("[落ち影]\u3000外側の色")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.Color dropShadowColor2 = new global::UnityEngine.Color
		{
			a = 0.3f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[落ち影]\u3000エッジの滑らかさ")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float dropShadowEdgeSmoothness = 1f;

		public global::UnityEngine.Color CharacterDirectionalLightColor => characterDirectionalLightColor;

		public global::UnityEngine.Color PhenomenaDirectionalLightColor => phenomenaDirectionalLightColor;

		public global::UnityEngine.Color CharacterSkinShadeColor => characterShadeSkinColor;

		public global::UnityEngine.Color CharacterBodyShadeColor => characterBodyShadeColor;

		public global::UnityEngine.Color PhenomenaShadeColor => phenomenaShadeColor;

		public global::UnityEngine.Color DropShadowColor1 => dropShadowColor1;

		public global::UnityEngine.Color DropShadowColor2 => dropShadowColor2;

		public float DropShadowEdgeSmoothness => dropShadowEdgeSmoothness;

		public global::UnityEngine.Vector3 GetLightDirection(bool isHomeSite)
		{
			OverrideLightAngleData homeSiteLightAngleData = _homeSiteLightAngleData;
			float num;
			float num2;
			if (homeSiteLightAngleData.IsActive && isHomeSite)
			{
				num = homeSiteLightAngleData.AngleXZ;
				num2 = homeSiteLightAngleData.AngleY;
			}
			else
			{
				num = angleXZ;
				num2 = angleY;
			}
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(num2 * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
			float sine2 = default;
			float cosine2 = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(num * ((float)3.141592653589793 / 180f), ref sine2, ref cosine2);
			return new global::UnityEngine.Vector3
			{
				x = cosine2 * cosine,
				y = sine,
				z = sine2 * cosine
			};
		}
	}
}
