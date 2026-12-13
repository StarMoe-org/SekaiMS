using System;
using System.Diagnostics.CodeAnalysis;
using CP;
using JetBrains.Annotations;
using NaughtyAttributes;
using ReSekai.Decompiler;
using Sekai.Rendering.Mysekai;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Mysekai/Graphics/MysekaiGraphicsConfig")]
	public class MysekaiGraphicsConfig : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class MaterialRenderingSettingsItem
		{
			[global::UnityEngine.SerializeField]
			private string name;

			[global::UnityEngine.SerializeField]
			private MaterialRenderingSettings settings = new MaterialRenderingSettings();

			public string Name => name;

			public global::Sekai.Rendering.Mysekai.ShaderAttribute Attribute => settings.ShaderAttribute;

			public MaterialRenderingSettings Settings => settings;
		}

		[global::System.SerializableAttribute]
		public class FixtureSettingsData
		{
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("長押しでの加算カラー")]
			private global::UnityEngine.Color _longPressAdditiveColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 0.1f
			};

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("カスタム家具のアタッチモデルのサンプル表示のディザ抜きのアルファ値")]
			private float _customFixtureAttachPreviewDitherAlpha = 0.5f;

			public global::UnityEngine.Color LongPressAdditiveColor => _longPressAdditiveColor;

			public float CustomFixtureAttachPreviewDitherAlpha => _customFixtureAttachPreviewDitherAlpha;
		}

		[global::System.SerializableAttribute]
		public class RoadSettingsData
		{
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("テクスチャ スケール")]
			public float textureScale = 1f;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("影の濃さ")]
			public float roadShadowIntensity;

			[global::UnityEngine.HeaderAttribute("影 サイズ")]
			[global::UnityEngine.SerializeField]
			public float roadShadowSize = 0.514f;

			[global::UnityEngine.HeaderAttribute("影 滑らかさ")]
			[global::UnityEngine.SerializeField]
			public float roadShadowExponent = 1f;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("カドの影 スケール")]
			public float roadCornerScale = 1f;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("カドの影 滑らかさ")]
			public float roadCornerExponent = 1f;

			[global::UnityEngine.RangeAttribute(0f, 1f)]
			[global::UnityEngine.HeaderAttribute("エッジの影 濃さ")]
			[global::UnityEngine.SerializeField]
			public float edgeShadowIntensity = 0.3f;

			[global::UnityEngine.HeaderAttribute("エッジの影 スケール")]
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			public float edgeShadowSize = 0.01f;
		}

		[global::System.SerializableAttribute]
		public class CharacterSettingsData
		{
			[field: global::UnityEngine.SerializeField]
			[field: global::UnityEngine.HeaderAttribute("平面法線 影 範囲")]
			[field: global::NaughtyAttributes.MinMaxSliderAttribute(0f, 1f)]
			public global::UnityEngine.Vector2 FacePlanarShadowEdges { get; private set; } = new global::UnityEngine.Vector2
			{
				y = 1f
			};

			public float FacePlanarShadowEdge1 => FacePlanarShadowEdges.x;

			public float FacePlanarShadowEdge2 => FacePlanarShadowEdges.y;

			[field: global::UnityEngine.SerializeField]
			[field: global::UnityEngine.HeaderAttribute("球面法線 影 エッジ")]
			[field: global::UnityEngine.RangeAttribute(-1f, 1f)]
			public float FaceSphereShadowEdge { get; private set; }

			[field: global::UnityEngine.SerializeField]
			[field: global::UnityEngine.HeaderAttribute("球面法線 影 エッジ滑らかさ")]
			[field: global::UnityEngine.RangeAttribute(0f, 1f)]
			public float FaceSphereShadowSmoothness { get; private set; } = 1f;

			[field: global::UnityEngine.SerializeField]
			[field: global::UnityEngine.HeaderAttribute("水平方向からライトを当てるか")]
			public bool UseFaceShadowHorizontalLight { get; private set; }

			[field: global::UnityEngine.SerializeField]
			[field: global::UnityEngine.HeaderAttribute("球面法線影 ウェイト")]
			[field: global::UnityEngine.RangeAttribute(0f, 1f)]
			public float FaceSphereShadowWeight { get; private set; }
		}

		[global::System.SerializableAttribute]
		public class Object3DPreviewLightSettingsData
		{
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("[背景] Directional Light カラー")]
			private global::UnityEngine.Color _lightColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("[背景] 1影の色")]
			private global::UnityEngine.Color _phenomenaShadeColor = new global::UnityEngine.Color
			{
				r = 0.75f,
				g = 0.75f,
				b = 0.75f,
				a = 1f
			};

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.RangeAttribute(-360f, 360f)]
			[global::UnityEngine.HeaderAttribute("[ライト] Directional Light ヨコの向き (0 ~ 360)")]
			private float _angleXZ;

			[global::UnityEngine.RangeAttribute(0f, 90f)]
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("[ライト] Directional Light タテの向き (90: 真上, 0: 水平)")]
			private float _angleY = 55f;

			public global::UnityEngine.Color LightColor => _lightColor;

			public global::UnityEngine.Color ShadeColor => _phenomenaShadeColor;

			public global::UnityEngine.Vector3 GetLightDirection()
			{
				float angleXZ = _angleXZ;
				float sine = default;
				float cosine = default;
				global::ReSekai.Decompiler.NativeImports.sincosf(_angleY * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
				float sine2 = default;
				float cosine2 = default;
				global::ReSekai.Decompiler.NativeImports.sincosf(angleXZ * ((float)3.141592653589793 / 180f), ref sine2, ref cosine2);
				return new global::UnityEngine.Vector3
				{
					x = cosine2 * cosine,
					y = sine,
					z = sine2 * cosine
				};
			}
		}

		[global::System.SerializableAttribute]
		public class SiteTransitionData
		{
			[global::UnityEngine.SerializeField]
			private float _crossFadeDuration = 0.25f;

			public float CrossFadeDuration => _crossFadeDuration;
		}

		public const float OUTLINE_WIDTH_RATE = 0.001f;

		public const float OUTLINE_DEPTH_OFFSET_RATE = 0.001f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("NPCキャラ : ディザがかかり始める距離のオフセット")]
		[global::UnityEngine.MinAttribute(0f)]
		private float _npcDitherStartDistanceOffset = 1f;

		[global::UnityEngine.HeaderAttribute("NPCキャラ : ディザが完全にかかるまでの空間の長さ")]
		[global::UnityEngine.MinAttribute(0.001f)]
		[global::UnityEngine.SerializeField]
		private float _npcDitherDistanceFallOff = 1f;

		[global::UnityEngine.MinAttribute(0f)]
		[global::UnityEngine.HeaderAttribute("NPCキャラ : フォトモード中のディザがかかり始める距離のオフセット")]
		[global::UnityEngine.SerializeField]
		private float _npcDitherStartDistanceOffsetInPhotoMode = 0.2f;

		[global::UnityEngine.MinAttribute(0.001f)]
		[global::UnityEngine.HeaderAttribute("NPCキャラ : フォトモード中のディザが完全にかかるまでの空間の長さ")]
		[global::UnityEngine.SerializeField]
		private float _npcDitherDistanceFallOffInPhotoMode = 0.1f;

		[global::UnityEngine.HeaderAttribute("SiteObject : これよりカメラに近づいたらディザで完全消える")]
		[global::UnityEngine.SerializeField]
		private float _siteObjectDitherMinDistance = 3.8f;

		[global::UnityEngine.HeaderAttribute("SiteObject : ディザで消え切るまでの長さ")]
		[global::UnityEngine.SerializeField]
		private float _siteObjectDitherDistanceLength = 0.5f;

		[global::UnityEngine.HeaderAttribute("SiteObject : 遠景でのディザ")]
		[global::UnityEngine.SerializeField]
		private float _siteObjectFarDitherAlpha = 0.5f;

		[global::UnityEngine.MinAttribute(0f)]
		[global::UnityEngine.HeaderAttribute("SiteObject : 円形ディザの位置補正(ワールド空間)")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _siteObjectCircleDitherPositionOffset;

		[global::UnityEngine.HeaderAttribute("SiteObject : 円形ディザの大きさ")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0.001f)]
		private float _siteObjectCircleDitherSize;

		[global::UnityEngine.HeaderAttribute("TreeFixtureView : これよりカメラに近づいたらディザで完全消える")]
		[global::UnityEngine.SerializeField]
		private float _treeFixtureViewDitherMinDistance;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("TreeFixtureView : ディザで消え切るまでの長さ")]
		private float _treeFixtureViewDitherDistanceLength;

		[global::UnityEngine.HeaderAttribute("TreeFixtureView : 遠景でのディザ")]
		[global::UnityEngine.SerializeField]
		private float _treeFixtureViewFarDitherAlpha;

		[global::UnityEngine.HeaderAttribute("家 : ディザがかかり終わる距離(これより近いと完全に透過)")]
		[global::UnityEngine.SerializeField]
		private float _houseDitherEndDistance;

		[global::UnityEngine.HeaderAttribute("家 : ディザがかかり始める距離(これより遠いと完全に不透過)")]
		[global::UnityEngine.SerializeField]
		private float _houseDitherStartDistance;

		[global::UnityEngine.HeaderAttribute("SiteObject : 天気の編集時、オブジェクトを非表示にする距離")]
		[global::UnityEngine.MinAttribute(0.001f)]
		[global::UnityEngine.SerializeField]
		private float _siteObjectHideDistanceInPhenomenaEdit;

		[global::UnityEngine.HeaderAttribute("宝箱(紙飛行機)の影")]
		[global::UnityEngine.SerializeField]
		private TreasureShadowSettingsData _treasureShadowSettingsData;

		[global::UnityEngine.HeaderAttribute("家具")]
		[global::UnityEngine.SerializeField]
		private FixtureSettingsData _fixtureSettings;

		[global::UnityEngine.HeaderAttribute("物陰に隠れた時の色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color _stencilShadowColor;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("isVisibleRenderSettingsButton")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("描画設定ボタンをUI上に出す？")]
		private bool _isShowRenderSettingsButton;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("マテリアルの描画設定 一覧")]
		private MaterialRenderingSettingsItem[] materialRenderingSettings;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("キャラクター設定データ")]
		private CharacterSettingsData _characterSettings;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("キャラクターデータ")]
		private MysekaiGraphicsConfigCharacterData _characterData;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("ドロップアイテム 陰影")]
		private MysekaiDropItemShadeSettings _dropItemShadeSettings;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("木")]
		private MysekaiGraphicsConfigTreeData _treeData;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("オブジェクト 陰影")]
		private MysekaiObjectShadeSettings _mysekaiObjectShadeSettings;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("3Dプレビュー画面 ライト設定")]
		private Object3DPreviewLightSettingsData _object3DPreviewLightSettings;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("サイト切り替え クロスフェード")]
		private SiteTransitionData _siteTransitionData;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MysekaiObjectShadeSettings MysekaiObjectShadeSettings => _mysekaiObjectShadeSettings;

		[field: global::UnityEngine.HeaderAttribute("道")]
		[field: global::UnityEngine.SerializeField]
		public RoadSettingsData Road { get; private set; }

		public bool IsShowRenderSettingsButton => _isShowRenderSettingsButton;

		public float NpcDitherDistanceFallOff => _npcDitherDistanceFallOff;

		public float NpcDitherStartDistanceOffset => _npcDitherStartDistanceOffset;

		public float NpcDitherDistanceFallOffInPhotoMode => _npcDitherDistanceFallOffInPhotoMode;

		public float NpcDitherStartDistanceOffsetInPhotoMode => _npcDitherStartDistanceOffsetInPhotoMode;

		public float SiteObjectDitherMinDistance => _siteObjectDitherMinDistance;

		public float SiteObjectDitherDistanceLength => _siteObjectDitherDistanceLength;

		public float SiteObjectFarDitherAlpha => _siteObjectFarDitherAlpha;

		public global::UnityEngine.Vector3 SiteObjectCircleDitherPositionOffset => _siteObjectCircleDitherPositionOffset;

		public float SiteObjectCircleDitherSize => _siteObjectCircleDitherSize;

		public float SiteObjectHideDistanceInPhenomenaEdit => _siteObjectHideDistanceInPhenomenaEdit;

		public float TreeFixtureViewDitherDistanceLength => _treeFixtureViewDitherDistanceLength;

		public float TreeFixtureViewDitherMinDistance => _treeFixtureViewDitherMinDistance;

		public float TreeFixtureViewFarDitherAlpha => _treeFixtureViewFarDitherAlpha;

		public TreasureShadowSettingsData TreasureShadowSettingsData => _treasureShadowSettingsData;

		public FixtureSettingsData FixtureSettings => _fixtureSettings;

		public MysekaiDropItemShadeSettings DropItemShadeSettings => _dropItemShadeSettings;

		public global::UnityEngine.Color StencilShadowColor => _stencilShadowColor;

		public MysekaiGraphicsConfigCharacterData CharacterSettings => _characterData;

		public MysekaiGraphicsConfigTreeData TreeSettings => _treeData;

		public Object3DPreviewLightSettingsData Object3DPreviewLightSettings => _object3DPreviewLightSettings;

		public SiteTransitionData SiteTransition => _siteTransitionData;

		public float HouseDitherEndDistance => _houseDitherEndDistance;

		public float HouseDitherStartDistance => _houseDitherStartDistance;

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public MaterialRenderingSettings GetMaterialRenderingSettings(global::Sekai.Rendering.Mysekai.ShaderAttribute shaderAttribute)
		{
			MaterialRenderingSettings materialRenderingSettings;
			if (shaderAttribute != global::Sekai.Rendering.Mysekai.ShaderAttribute.None)
			{
				MaterialRenderingSettingsItem[] array = this.materialRenderingSettings;
				int num = array.Length;
				if (num < 1)
				{
					goto IL_0110;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					materialRenderingSettings = array[(nint)num3].Settings;
					if (materialRenderingSettings.ShaderAttribute == shaderAttribute)
					{
						break;
					}
					if (num == num2 + 1)
					{
						goto IL_0110;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				materialRenderingSettings = null;
			}
			return materialRenderingSettings;
			IL_0110:
			global::CP.LogUtility.LogError($"指定のShaderAttributeに対応した要素が見つかりませんでした : ShaderAttribute={shaderAttribute}");
			materialRenderingSettings = null;
			return materialRenderingSettings;
		}

		public MaterialRenderingSettingsItem[] GetAllMaterialRenderingSettingsItem()
		{
			return materialRenderingSettings;
		}

		public MysekaiGraphicsConfig()
		{
			_siteObjectCircleDitherPositionOffset.x = 0f;
			_siteObjectCircleDitherPositionOffset.y = 0f;
			_siteObjectCircleDitherPositionOffset.z = 0f;
			_siteObjectCircleDitherSize = 3f;
			_treeFixtureViewDitherMinDistance = 0.5f;
			_treeFixtureViewDitherDistanceLength = 1f;
			_treeFixtureViewFarDitherAlpha = 0.5f;
			_houseDitherEndDistance = 0.25f;
			_houseDitherStartDistance = 1f;
			_siteObjectHideDistanceInPhenomenaEdit = 12f;
			_treasureShadowSettingsData = new TreasureShadowSettingsData();
			_fixtureSettings = new FixtureSettingsData();
			_stencilShadowColor = new global::UnityEngine.Color
			{
				a = 0.4f
			};
			materialRenderingSettings = new MaterialRenderingSettingsItem[0];
			_characterSettings = new CharacterSettingsData();
			_treeData = new MysekaiGraphicsConfigTreeData();
			_object3DPreviewLightSettings = new Object3DPreviewLightSettingsData();
			_siteTransitionData = new SiteTransitionData();
			Road = new RoadSettingsData();
		}
	}
}
