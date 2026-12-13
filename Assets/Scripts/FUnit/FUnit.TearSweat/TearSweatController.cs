using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.TearSweat
{
	[global::UnityEngine.ExecuteInEditMode]
	public class TearSweatController : global::UnityEngine.MonoBehaviour
	{
		public static class TextureIDs
		{
			public static readonly int _Tear_Drop_Tex = global::UnityEngine.Shader.PropertyToID("_Tear_Drop_Tex");

			public static readonly int _Tear_CustomCoord = global::UnityEngine.Shader.PropertyToID("_Tear_CustomCoord");

			public static readonly int _Emissive_Tear_Mask = global::UnityEngine.Shader.PropertyToID("_Emissive_Tear_Mask");
		}

		public enum TearSweatMode
		{
			[global::UnityEngine.TooltipAttribute("涙と汗の表示をオフに")]
			None,
			[global::UnityEngine.TooltipAttribute("汗")]
			Sweat,
			[global::UnityEngine.TooltipAttribute("涙")]
			Tear,
			[global::UnityEngine.TooltipAttribute("手動")]
			Custom
		}

		private static class PropertyIDs
		{
			public static readonly int _Tear_GlobalWeight = global::UnityEngine.Shader.PropertyToID("_Tear_GlobalWeight");

			public static readonly int _Teary_Weight = global::UnityEngine.Shader.PropertyToID("_Teary_Weight");

			public static readonly int _Tear1_End = global::UnityEngine.Shader.PropertyToID("_Tear1_End");

			public static readonly int _Tear1_Between = global::UnityEngine.Shader.PropertyToID("_Tear1_Between");

			public static readonly int _Tear2_End = global::UnityEngine.Shader.PropertyToID("_Tear2_End");

			public static readonly int _Tear2_Between = global::UnityEngine.Shader.PropertyToID("_Tear2_Between");

			public static readonly int _Tear3_End = global::UnityEngine.Shader.PropertyToID("_Tear3_End");

			public static readonly int _Tear3_Between = global::UnityEngine.Shader.PropertyToID("_Tear3_Between");

			public static readonly int _Tear1_ScaleX = global::UnityEngine.Shader.PropertyToID("_Tear1_ScaleX");

			public static readonly int _Tear1_ScaleY = global::UnityEngine.Shader.PropertyToID("_Tear1_ScaleY");

			public static readonly int _Tear1_OffsetX = global::UnityEngine.Shader.PropertyToID("_Tear1_OffsetX");

			public static readonly int _Tear1_OffsetY = global::UnityEngine.Shader.PropertyToID("_Tear1_OffsetY");

			public static readonly int _Tear2_ScaleX = global::UnityEngine.Shader.PropertyToID("_Tear2_ScaleX");

			public static readonly int _Tear2_ScaleY = global::UnityEngine.Shader.PropertyToID("_Tear2_ScaleY");

			public static readonly int _Tear2_OffsetX = global::UnityEngine.Shader.PropertyToID("_Tear2_OffsetX");

			public static readonly int _Tear2_OffsetY = global::UnityEngine.Shader.PropertyToID("_Tear2_OffsetY");

			public static readonly int _Tear3_ScaleX = global::UnityEngine.Shader.PropertyToID("_Tear3_ScaleX");

			public static readonly int _Tear3_ScaleY = global::UnityEngine.Shader.PropertyToID("_Tear3_ScaleY");

			public static readonly int _Tear3_OffsetX = global::UnityEngine.Shader.PropertyToID("_Tear3_OffsetX");

			public static readonly int _Tear3_OffsetY = global::UnityEngine.Shader.PropertyToID("_Tear3_OffsetY");

			public static readonly int _Teary_ScaleX = global::UnityEngine.Shader.PropertyToID("_Teary_ScaleX");

			public static readonly int _Teary_ScaleY = global::UnityEngine.Shader.PropertyToID("_Teary_ScaleY");

			public static readonly int _Teary_OffsetX = global::UnityEngine.Shader.PropertyToID("_Teary_OffsetX");

			public static readonly int _Teary_OffsetY = global::UnityEngine.Shader.PropertyToID("_Teary_OffsetY");

			public static readonly int _Teary_Interval = global::UnityEngine.Shader.PropertyToID("_Teary_Interval");

			public static readonly int _Emissive_Tear_Contrast = global::UnityEngine.Shader.PropertyToID("_Emissive_Tear_Contrast");

			public static readonly int _Emissive_Tear_Offset = global::UnityEngine.Shader.PropertyToID("_Emissive_Tear_Offset");

			public static readonly int _Emissive_Teary_Contrast = global::UnityEngine.Shader.PropertyToID("_Emissive_Teary_Contrast");

			public static readonly int _Emissive_Teary_Offset = global::UnityEngine.Shader.PropertyToID("_Emissive_Teary_Offset");

			public static readonly int _Tear_Mask_Top_Contrast = global::UnityEngine.Shader.PropertyToID("_Tear_Mask_Top_Contrast");

			public static readonly int _Tear_Mask_Top_Offset = global::UnityEngine.Shader.PropertyToID("_Tear_Mask_Top_Offset");

			public static readonly int _Tear_Mask_Side_Contrast = global::UnityEngine.Shader.PropertyToID("_Tear_Mask_Side_Contrast");

			public static readonly int _Tear_Mask_Side_Offset = global::UnityEngine.Shader.PropertyToID("_Tear_Mask_Side_Offset");

			public static readonly int _Tear_Mask_Edge_Contrast = global::UnityEngine.Shader.PropertyToID("_Tear_Mask_Edge_Contrast");

			public static readonly int _Tear_Mask_Edge_Offset = global::UnityEngine.Shader.PropertyToID("_Tear_Mask_Edge_Offset");

			public static readonly int _Tear_Debug = global::UnityEngine.Shader.PropertyToID("_Tear_Debug");
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("涙と汗が描画されるレンダラーとそのマテリアル番号")]
		private global::FUnit.RendererMaterialSwitcher[] materialSwitchers;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("カスタム座標用テクスチャ。普段は汗と涙の2種類があります。")]
		private global::UnityEngine.Texture[] customCoordTextures;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("手動・汗・涙のモード")]
		private TearSweatMode tearSweatMode;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("カスタム座標用テクスチャ番号。tearSweatModeがCustomの場合適用されます。-1の場合はテクスチャは上書きされず、最後に設定されたテクスチャになります。")]
		private int manualCustomCoordTextureIndex = -1;

		[global::UnityEngine.HeaderAttribute("Textures")]
		public global::UnityEngine.Texture _Tear_Drop_Tex;

		public global::UnityEngine.Texture _Emissive_Tear_Mask;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		private int defaultSweatCustomCoordIndex;

		private int defaultTearCustomCoordIndex;

		private int activeCustomCoordTextureIndex;

		private bool werePropertiesAppliedFromMaterial;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("Tears and Sweat")]
		[global::UnityEngine.HeaderAttribute("Float Properties")]
		public float _Tear_GlobalWeight = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float _Teary_Weight = 1f;

		public float _Tear1_End;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float _Tear1_Between;

		public float _Tear2_End;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float _Tear2_Between;

		public float _Tear3_End;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float _Tear3_Between;

		[global::UnityEngine.HeaderAttribute("Tear1 Transform")]
		public float _Tear1_ScaleX = 1f;

		public float _Tear1_ScaleY = 1f;

		public float _Tear1_OffsetX;

		public float _Tear1_OffsetY;

		[global::UnityEngine.HeaderAttribute("Tear2 Transform")]
		public float _Tear2_ScaleX = 1f;

		public float _Tear2_ScaleY = 1f;

		public float _Tear2_OffsetX;

		public float _Tear2_OffsetY;

		[global::UnityEngine.HeaderAttribute("Tear3 Transform")]
		public float _Tear3_ScaleX = 1f;

		public float _Tear3_ScaleY = 1f;

		public float _Tear3_OffsetX;

		public float _Tear3_OffsetY;

		[global::UnityEngine.HeaderAttribute("Teary Transform")]
		public float _Teary_ScaleX = 3.4f;

		public float _Teary_ScaleY = 4.06f;

		public float _Teary_OffsetX;

		public float _Teary_OffsetY;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float _Teary_Interval = 0.1942483f;

		public float _Emissive_Tear_Contrast = 16.44f;

		public float _Emissive_Tear_Offset = -5.6f;

		public float _Emissive_Teary_Contrast = 1f;

		public float _Emissive_Teary_Offset;

		[global::UnityEngine.HeaderAttribute("Tear Mask Setting")]
		public float _Tear_Mask_Top_Contrast = 1f;

		public float _Tear_Mask_Top_Offset;

		public float _Tear_Mask_Side_Contrast = 1f;

		public float _Tear_Mask_Side_Offset;

		public float _Tear_Mask_Edge_Contrast = 1f;

		public float _Tear_Mask_Edge_Offset;

		[global::UnityEngine.HeaderAttribute("Tear Debug")]
		[global::UnityEngine.RangeAttribute(0f, 6f)]
		public float _Tear_Debug = 3f;

		public global::FUnit.RendererMaterialSwitcher[] MaterialSwitchers => materialSwitchers;

		public global::UnityEngine.Texture[] CustomCoordTextures => customCoordTextures;

		public TearSweatMode Mode
		{
			get
			{
				return tearSweatMode;
			}
			set
			{
				tearSweatMode = value;
			}
		}

		public int ManualCustomCoordTextureIndex
		{
			get
			{
				return manualCustomCoordTextureIndex;
			}
			set
			{
				manualCustomCoordTextureIndex = value;
			}
		}

		public static TearSweatController BuildController(global::UnityEngine.GameObject gameObject, global::FUnit.RendererMaterialSwitcher[] switchers, global::UnityEngine.Texture[] customCoordTextures)
		{
			TearSweatController tearSweatController;
			TearSweatController tearSweatController2;
			if (gameObject.TryGetComponent<TearSweatController>(out var component))
			{
				tearSweatController = component;
				tearSweatController2 = component;
			}
			else
			{
				tearSweatController = gameObject.AddComponent<TearSweatController>();
				tearSweatController2 = tearSweatController;
			}
			tearSweatController.SetMaterialSwitchers(switchers);
			tearSweatController2.AssignPropertiesFromSourceMaterial();
			tearSweatController2.customCoordTextures = ((customCoordTextures == null) ? global::System.Array.Empty<global::UnityEngine.Texture>() : customCoordTextures);
			return tearSweatController2;
		}

		public void SetCustomCoordTextures(global::UnityEngine.Texture[] newCustomCoordTextures)
		{
			customCoordTextures = ((newCustomCoordTextures != null) ? newCustomCoordTextures : global::System.Array.Empty<global::UnityEngine.Texture>());
			CacheDefaultCustomCoordIndices();
		}

		public void SetMaterialSwitchers(global::FUnit.RendererMaterialSwitcher[] switchers)
		{
			RestoreMaterials();
			materialSwitchers = switchers;
			Start();
		}

		public void AssignMaterialProperties(global::UnityEngine.Material propertyMaterial)
		{
			if (!(propertyMaterial == null))
			{
				AssignPropertiesFromMaterial(propertyMaterial);
				_Tear_Drop_Tex = propertyMaterial.GetTexture(TextureIDs._Tear_Drop_Tex);
				_Emissive_Tear_Mask = propertyMaterial.GetTexture(TextureIDs._Emissive_Tear_Mask);
				werePropertiesAppliedFromMaterial = true;
			}
		}

		[global::UnityEngine.ContextMenu("マテリアルからプロパティの値を取得")]
		public void AssignPropertiesFromSourceMaterial()
		{
			global::UnityEngine.Material material = FindPropertyMaterial(materialSwitchers);
			if (material == null)
			{
				global::UnityEngine.Debug.LogWarning($"<b>{this}</b> : プロパティのマテリアルが見つかりません", gameObject);
				return;
			}
			AssignMaterialProperties(material);
			werePropertiesAppliedFromMaterial = true;
			static global::UnityEngine.Material FindPropertyMaterial(global::FUnit.RendererMaterialSwitcher[] switchers)
			{
				global::UnityEngine.Material material2;
				if (switchers != null)
				{
					if (switchers.Length < 1)
					{
						material2 = null;
					}
					else
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							global::UnityEngine.Material[] newMaterials = switchers[(nint)num].NewMaterials;
							if (newMaterials.Length >= 1)
							{
								long num3 = 0L;
								while (true)
								{
									material2 = newMaterials[(nint)num3];
									if (material2 != null)
									{
										break;
									}
									if (num3 + 1L < newMaterials.Length)
									{
										num3++;
										continue;
									}
									goto IL_013d;
								}
								break;
							}
							IL_013d:
							if (num2 + 1 >= switchers.Length)
							{
								material2 = null;
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
				else
				{
					material2 = null;
				}
				return material2;
			}
		}

		public void Apply()
		{
			if (materialSwitchers == null)
			{
				return;
			}
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			TearSweatMode tearSweatMode = this.tearSweatMode;
			int index;
			if ((uint)tearSweatMode > 3u)
			{
				index = manualCustomCoordTextureIndex;
			}
			else
			{
				switch (tearSweatMode)
				{
				case TearSweatMode.Tear:
					break;
				case TearSweatMode.Sweat:
					index = defaultSweatCustomCoordIndex;
					goto IL_00ff;
				default:
					goto IL_00df;
				case TearSweatMode.Custom:
					index = manualCustomCoordTextureIndex;
					goto IL_00ff;
				}
				index = defaultTearCustomCoordIndex;
			}
			IL_00ff:
			global::UnityEngine.Texture[] textures = customCoordTextures;
			activeCustomCoordTextureIndex = index;
			bool flag = TryGetTexture(textures, index, out var texture);
			global::FUnit.RendererMaterialSwitcher[] array = materialSwitchers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::FUnit.RendererMaterialSwitcher rendererMaterialSwitcher = array[(nint)num];
				int[] materialIndices = rendererMaterialSwitcher.MaterialIndices;
				int num3 = materialIndices.Length;
				if (num3 >= 1)
				{
					global::UnityEngine.Renderer renderer = rendererMaterialSwitcher.Renderer;
					long num4 = 0L;
					uint num5 = (uint)num3;
					while (true)
					{
						if ((uint)num4 >= num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (renderer is null)
						{
							throw new global::System.NullReferenceException();
						}
						int materialIndex = materialIndices[(nint)num4];
						renderer.GetPropertyBlock(propertyBlock, materialIndex);
						AssignFloatsToPropertyBlock(propertyBlock);
						propertyBlock.SetTexture(TextureIDs._Tear_Drop_Tex, _Tear_Drop_Tex);
						propertyBlock.SetTexture(TextureIDs._Emissive_Tear_Mask, _Emissive_Tear_Mask);
						if (flag)
						{
							propertyBlock.SetTexture(TextureIDs._Tear_CustomCoord, texture);
						}
						TearSweatMode tearSweatMode2 = this.tearSweatMode;
						global::UnityEngine.MaterialPropertyBlock materialPropertyBlock;
						int nameID;
						if (tearSweatMode2 != TearSweatMode.Sweat)
						{
							if (tearSweatMode2 != TearSweatMode.None)
							{
								goto IL_0381;
							}
							materialPropertyBlock = propertyBlock;
							nameID = PropertyIDs._Tear_GlobalWeight;
						}
						else
						{
							materialPropertyBlock = propertyBlock;
							nameID = PropertyIDs._Teary_Weight;
						}
						materialPropertyBlock.SetFloat(nameID, 0f);
						IL_0381:
						renderer.SetPropertyBlock(propertyBlock, materialIndex);
						int num6 = materialIndices.Length;
						if (num4 + 1L >= num6)
						{
							break;
						}
						num4++;
						num5 = (uint)num6;
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
			return;
			IL_00df:
			index = activeCustomCoordTextureIndex;
			goto IL_00ff;
			static bool TryGetTexture(global::UnityEngine.Texture[] array2, int num7, out global::UnityEngine.Texture reference)
			{
				if (array2 != null)
				{
					if ((uint)num7 >> 31 << 31 != 0)
					{
						reference = null;
						return false;
					}
					if (array2.Length <= num7)
					{
						reference = null;
						return false;
					}
					if (array2[num7] == null)
					{
						reference = null;
						return false;
					}
					reference = array2[num7];
					return true;
				}
				reference = null;
				return false;
			}
		}

		private void ApplyNewMaterials()
		{
			global::FUnit.RendererMaterialSwitcher[] array = materialSwitchers;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::FUnit.RendererMaterialSwitcher rendererMaterialSwitcher = array[(nint)num];
				rendererMaterialSwitcher.ApplyMaterials(rendererMaterialSwitcher.NewMaterials, allowWhenNotPlaying: true);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void RestoreMaterials()
		{
			global::FUnit.RendererMaterialSwitcher[] array = materialSwitchers;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::FUnit.RendererMaterialSwitcher rendererMaterialSwitcher = array[(nint)num];
				rendererMaterialSwitcher.ApplyMaterials(rendererMaterialSwitcher.OriginalMaterials, allowWhenNotPlaying: true);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void CacheDefaultCustomCoordIndices()
		{
			global::UnityEngine.Texture[] array = customCoordTextures;
			int num;
			if (array != null)
			{
				defaultSweatCustomCoordIndex = global::System.Array.FindIndex(array, (global::UnityEngine.Texture texture) => NameContains(texture, "Sweat"));
				num = global::System.Array.FindIndex(customCoordTextures, (global::UnityEngine.Texture texture) => NameContains(texture, "Tear"));
			}
			else
			{
				defaultSweatCustomCoordIndex = -1;
				num = -1;
			}
			defaultTearCustomCoordIndex = num;
			static bool NameContains(UnityEngine.Object unityObject, string token)
			{
				if (unityObject != null)
				{
					return unityObject.name.Contains(token, global::System.StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
		}

		private void OnEnable()
		{
			ApplyNewMaterials();
		}

		private void OnDisable()
		{
			RestoreMaterials();
		}

		private void Awake()
		{
			activeCustomCoordTextureIndex = -1;
		}

		private void Start()
		{
			if (!werePropertiesAppliedFromMaterial)
			{
				AssignPropertiesFromSourceMaterial();
			}
			ApplyNewMaterials();
			CacheDefaultCustomCoordIndices();
		}

		private void LateUpdate()
		{
			Apply();
		}

		private void OnDestroy()
		{
			RestoreMaterials();
		}

		private void AssignPropertiesFromMaterial(global::UnityEngine.Material sourceMaterial)
		{
			if (!(sourceMaterial == null))
			{
				_Tear_GlobalWeight = sourceMaterial.GetFloat(PropertyIDs._Tear_GlobalWeight);
				_Teary_Weight = sourceMaterial.GetFloat(PropertyIDs._Teary_Weight);
				_Tear1_End = sourceMaterial.GetFloat(PropertyIDs._Tear1_End);
				_Tear1_Between = sourceMaterial.GetFloat(PropertyIDs._Tear1_Between);
				_Tear2_End = sourceMaterial.GetFloat(PropertyIDs._Tear2_End);
				_Tear2_Between = sourceMaterial.GetFloat(PropertyIDs._Tear2_Between);
				_Tear3_End = sourceMaterial.GetFloat(PropertyIDs._Tear3_End);
				_Tear3_Between = sourceMaterial.GetFloat(PropertyIDs._Tear3_Between);
				_Tear1_ScaleX = sourceMaterial.GetFloat(PropertyIDs._Tear1_ScaleX);
				_Tear1_ScaleY = sourceMaterial.GetFloat(PropertyIDs._Tear1_ScaleY);
				_Tear1_OffsetX = sourceMaterial.GetFloat(PropertyIDs._Tear1_OffsetX);
				_Tear1_OffsetY = sourceMaterial.GetFloat(PropertyIDs._Tear1_OffsetY);
				_Tear2_ScaleX = sourceMaterial.GetFloat(PropertyIDs._Tear2_ScaleX);
				_Tear2_ScaleY = sourceMaterial.GetFloat(PropertyIDs._Tear2_ScaleY);
				_Tear2_OffsetX = sourceMaterial.GetFloat(PropertyIDs._Tear2_OffsetX);
				_Tear2_OffsetY = sourceMaterial.GetFloat(PropertyIDs._Tear2_OffsetY);
				_Tear3_ScaleX = sourceMaterial.GetFloat(PropertyIDs._Tear3_ScaleX);
				_Tear3_ScaleY = sourceMaterial.GetFloat(PropertyIDs._Tear3_ScaleY);
				_Tear3_OffsetX = sourceMaterial.GetFloat(PropertyIDs._Tear3_OffsetX);
				_Tear3_OffsetY = sourceMaterial.GetFloat(PropertyIDs._Tear3_OffsetY);
				_Teary_ScaleX = sourceMaterial.GetFloat(PropertyIDs._Teary_ScaleX);
				_Teary_ScaleY = sourceMaterial.GetFloat(PropertyIDs._Teary_ScaleY);
				_Teary_OffsetX = sourceMaterial.GetFloat(PropertyIDs._Teary_OffsetX);
				_Teary_OffsetY = sourceMaterial.GetFloat(PropertyIDs._Teary_OffsetY);
				_Teary_Interval = sourceMaterial.GetFloat(PropertyIDs._Teary_Interval);
				_Emissive_Tear_Contrast = sourceMaterial.GetFloat(PropertyIDs._Emissive_Tear_Contrast);
				_Emissive_Tear_Offset = sourceMaterial.GetFloat(PropertyIDs._Emissive_Tear_Offset);
				_Emissive_Teary_Contrast = sourceMaterial.GetFloat(PropertyIDs._Emissive_Teary_Contrast);
				_Emissive_Teary_Offset = sourceMaterial.GetFloat(PropertyIDs._Emissive_Teary_Offset);
				_Tear_Mask_Top_Contrast = sourceMaterial.GetFloat(PropertyIDs._Tear_Mask_Top_Contrast);
				_Tear_Mask_Top_Offset = sourceMaterial.GetFloat(PropertyIDs._Tear_Mask_Top_Offset);
				_Tear_Mask_Side_Contrast = sourceMaterial.GetFloat(PropertyIDs._Tear_Mask_Side_Contrast);
				_Tear_Mask_Side_Offset = sourceMaterial.GetFloat(PropertyIDs._Tear_Mask_Side_Offset);
				_Tear_Mask_Edge_Contrast = sourceMaterial.GetFloat(PropertyIDs._Tear_Mask_Edge_Contrast);
				_Tear_Mask_Edge_Offset = sourceMaterial.GetFloat(PropertyIDs._Tear_Mask_Edge_Offset);
				_Tear_Debug = sourceMaterial.GetFloat(PropertyIDs._Tear_Debug);
			}
		}

		private void AssignFloatsToPropertyBlock(global::UnityEngine.MaterialPropertyBlock propertyBlock)
		{
			propertyBlock.SetFloat(PropertyIDs._Tear_GlobalWeight, _Tear_GlobalWeight);
			propertyBlock.SetFloat(PropertyIDs._Teary_Weight, _Teary_Weight);
			propertyBlock.SetFloat(PropertyIDs._Tear1_End, _Tear1_End);
			propertyBlock.SetFloat(PropertyIDs._Tear1_Between, _Tear1_Between);
			propertyBlock.SetFloat(PropertyIDs._Tear2_End, _Tear2_End);
			propertyBlock.SetFloat(PropertyIDs._Tear2_Between, _Tear2_Between);
			propertyBlock.SetFloat(PropertyIDs._Tear3_End, _Tear3_End);
			propertyBlock.SetFloat(PropertyIDs._Tear3_Between, _Tear3_Between);
			propertyBlock.SetFloat(PropertyIDs._Tear1_ScaleX, _Tear1_ScaleX);
			propertyBlock.SetFloat(PropertyIDs._Tear1_ScaleY, _Tear1_ScaleY);
			propertyBlock.SetFloat(PropertyIDs._Tear1_OffsetX, _Tear1_OffsetX);
			propertyBlock.SetFloat(PropertyIDs._Tear1_OffsetY, _Tear1_OffsetY);
			propertyBlock.SetFloat(PropertyIDs._Tear2_ScaleX, _Tear2_ScaleX);
			propertyBlock.SetFloat(PropertyIDs._Tear2_ScaleY, _Tear2_ScaleY);
			propertyBlock.SetFloat(PropertyIDs._Tear2_OffsetX, _Tear2_OffsetX);
			propertyBlock.SetFloat(PropertyIDs._Tear2_OffsetY, _Tear2_OffsetY);
			propertyBlock.SetFloat(PropertyIDs._Tear3_ScaleX, _Tear3_ScaleX);
			propertyBlock.SetFloat(PropertyIDs._Tear3_ScaleY, _Tear3_ScaleY);
			propertyBlock.SetFloat(PropertyIDs._Tear3_OffsetX, _Tear3_OffsetX);
			propertyBlock.SetFloat(PropertyIDs._Tear3_OffsetY, _Tear3_OffsetY);
			propertyBlock.SetFloat(PropertyIDs._Teary_ScaleX, _Teary_ScaleX);
			propertyBlock.SetFloat(PropertyIDs._Teary_ScaleY, _Teary_ScaleY);
			propertyBlock.SetFloat(PropertyIDs._Teary_OffsetX, _Teary_OffsetX);
			propertyBlock.SetFloat(PropertyIDs._Teary_OffsetY, _Teary_OffsetY);
			propertyBlock.SetFloat(PropertyIDs._Teary_Interval, _Teary_Interval);
			propertyBlock.SetFloat(PropertyIDs._Emissive_Tear_Contrast, _Emissive_Tear_Contrast);
			propertyBlock.SetFloat(PropertyIDs._Emissive_Tear_Offset, _Emissive_Tear_Offset);
			propertyBlock.SetFloat(PropertyIDs._Emissive_Teary_Contrast, _Emissive_Teary_Contrast);
			propertyBlock.SetFloat(PropertyIDs._Emissive_Teary_Offset, _Emissive_Teary_Offset);
			propertyBlock.SetFloat(PropertyIDs._Tear_Mask_Top_Contrast, _Tear_Mask_Top_Contrast);
			propertyBlock.SetFloat(PropertyIDs._Tear_Mask_Top_Offset, _Tear_Mask_Top_Offset);
			propertyBlock.SetFloat(PropertyIDs._Tear_Mask_Side_Contrast, _Tear_Mask_Side_Contrast);
			propertyBlock.SetFloat(PropertyIDs._Tear_Mask_Side_Offset, _Tear_Mask_Side_Offset);
			propertyBlock.SetFloat(PropertyIDs._Tear_Mask_Edge_Contrast, _Tear_Mask_Edge_Contrast);
			propertyBlock.SetFloat(PropertyIDs._Tear_Mask_Edge_Offset, _Tear_Mask_Edge_Offset);
			propertyBlock.SetFloat(PropertyIDs._Tear_Debug, _Tear_Debug);
		}

		private static int[] GetFloatPropertyIDs()
		{
			int[] array = new int[36];
			int num = array.Length;
			array[0] = PropertyIDs._Tear_GlobalWeight;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = PropertyIDs._Teary_Weight;
			array[2] = PropertyIDs._Tear1_End;
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = PropertyIDs._Tear1_Between;
			array[4] = PropertyIDs._Tear2_End;
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = PropertyIDs._Tear2_Between;
			array[6] = PropertyIDs._Tear3_End;
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = PropertyIDs._Tear3_Between;
			array[8] = PropertyIDs._Tear1_ScaleX;
			if (num == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = PropertyIDs._Tear1_ScaleY;
			array[10] = PropertyIDs._Tear1_OffsetX;
			if (num == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = PropertyIDs._Tear1_OffsetY;
			array[12] = PropertyIDs._Tear2_ScaleX;
			if (num == 13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = PropertyIDs._Tear2_ScaleY;
			array[14] = PropertyIDs._Tear2_OffsetX;
			if (num == 15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[15] = PropertyIDs._Tear2_OffsetY;
			array[16] = PropertyIDs._Tear3_ScaleX;
			if (num == 17)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[17] = PropertyIDs._Tear3_ScaleY;
			array[18] = PropertyIDs._Tear3_OffsetX;
			if (num == 19)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[19] = PropertyIDs._Tear3_OffsetY;
			array[20] = PropertyIDs._Teary_ScaleX;
			if (num == 21)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[21] = PropertyIDs._Teary_ScaleY;
			array[22] = PropertyIDs._Teary_OffsetX;
			if (num == 23)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[23] = PropertyIDs._Teary_OffsetY;
			array[24] = PropertyIDs._Teary_Interval;
			if (num == 25)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[25] = PropertyIDs._Emissive_Tear_Contrast;
			array[26] = PropertyIDs._Emissive_Tear_Offset;
			if (num == 27)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[27] = PropertyIDs._Emissive_Teary_Contrast;
			array[28] = PropertyIDs._Emissive_Teary_Offset;
			if (num == 29)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[29] = PropertyIDs._Tear_Mask_Top_Contrast;
			array[30] = PropertyIDs._Tear_Mask_Top_Offset;
			if (num == 31)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[31] = PropertyIDs._Tear_Mask_Side_Contrast;
			array[32] = PropertyIDs._Tear_Mask_Side_Offset;
			if (num == 33)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[33] = PropertyIDs._Tear_Mask_Edge_Contrast;
			array[34] = PropertyIDs._Tear_Mask_Edge_Offset;
			if (num == 35)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[35] = PropertyIDs._Tear_Debug;
			return array;
		}

		private global::System.Collections.Generic.KeyValuePair<string, float>[] GetCurrentFloatPropertyValues()
		{
			global::System.Collections.Generic.KeyValuePair<string, float>[] array = new global::System.Collections.Generic.KeyValuePair<string, float>[36];
			float tear_GlobalWeight = _Tear_GlobalWeight;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair = default;
			array[0] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_GlobalWeight", tear_GlobalWeight);
			float teary_Weight = _Teary_Weight;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair2 = default;
			array[1] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Teary_Weight", teary_Weight);
			float tear1_End = _Tear1_End;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair3 = default;
			array[2] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear1_End", tear1_End);
			float tear1_Between = _Tear1_Between;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair4 = default;
			array[3] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear1_Between", tear1_Between);
			float tear2_End = _Tear2_End;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair5 = default;
			array[4] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear2_End", tear2_End);
			float tear2_Between = _Tear2_Between;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair6 = default;
			array[5] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear2_Between", tear2_Between);
			float tear3_End = _Tear3_End;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair7 = default;
			array[6] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear3_End", tear3_End);
			float tear3_Between = _Tear3_Between;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair8 = default;
			array[7] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear3_Between", tear3_Between);
			float tear1_ScaleX = _Tear1_ScaleX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair9 = default;
			array[8] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear1_ScaleX", tear1_ScaleX);
			float tear1_ScaleY = _Tear1_ScaleY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair10 = default;
			array[9] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear1_ScaleY", tear1_ScaleY);
			float tear1_OffsetX = _Tear1_OffsetX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair11 = default;
			array[10] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear1_OffsetX", tear1_OffsetX);
			float tear1_OffsetY = _Tear1_OffsetY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair12 = default;
			array[11] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear1_OffsetY", tear1_OffsetY);
			float tear2_ScaleX = _Tear2_ScaleX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair13 = default;
			array[12] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear2_ScaleX", tear2_ScaleX);
			float tear2_ScaleY = _Tear2_ScaleY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair14 = default;
			array[13] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear2_ScaleY", tear2_ScaleY);
			float tear2_OffsetX = _Tear2_OffsetX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair15 = default;
			array[14] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear2_OffsetX", tear2_OffsetX);
			float tear2_OffsetY = _Tear2_OffsetY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair16 = default;
			array[15] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear2_OffsetY", tear2_OffsetY);
			float tear3_ScaleX = _Tear3_ScaleX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair17 = default;
			array[16] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear3_ScaleX", tear3_ScaleX);
			float tear3_ScaleY = _Tear3_ScaleY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair18 = default;
			array[17] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear3_ScaleY", tear3_ScaleY);
			float tear3_OffsetX = _Tear3_OffsetX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair19 = default;
			array[18] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear3_OffsetX", tear3_OffsetX);
			float tear3_OffsetY = _Tear3_OffsetY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair20 = default;
			array[19] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear3_OffsetY", tear3_OffsetY);
			float teary_ScaleX = _Teary_ScaleX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair21 = default;
			array[20] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Teary_ScaleX", teary_ScaleX);
			float teary_ScaleY = _Teary_ScaleY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair22 = default;
			array[21] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Teary_ScaleY", teary_ScaleY);
			float teary_OffsetX = _Teary_OffsetX;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair23 = default;
			array[22] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Teary_OffsetX", teary_OffsetX);
			float teary_OffsetY = _Teary_OffsetY;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair24 = default;
			array[23] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Teary_OffsetY", teary_OffsetY);
			float teary_Interval = _Teary_Interval;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair25 = default;
			array[24] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Teary_Interval", teary_Interval);
			float emissive_Tear_Contrast = _Emissive_Tear_Contrast;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair26 = default;
			array[25] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Emissive_Tear_Contrast", emissive_Tear_Contrast);
			float emissive_Tear_Offset = _Emissive_Tear_Offset;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair27 = default;
			array[26] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Emissive_Tear_Offset", emissive_Tear_Offset);
			float emissive_Teary_Contrast = _Emissive_Teary_Contrast;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair28 = default;
			array[27] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Emissive_Teary_Contrast", emissive_Teary_Contrast);
			float emissive_Teary_Offset = _Emissive_Teary_Offset;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair29 = default;
			array[28] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Emissive_Teary_Offset", emissive_Teary_Offset);
			float tear_Mask_Top_Contrast = _Tear_Mask_Top_Contrast;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair30 = default;
			array[29] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_Mask_Top_Contrast", tear_Mask_Top_Contrast);
			float tear_Mask_Top_Offset = _Tear_Mask_Top_Offset;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair31 = default;
			array[30] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_Mask_Top_Offset", tear_Mask_Top_Offset);
			float tear_Mask_Side_Contrast = _Tear_Mask_Side_Contrast;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair32 = default;
			array[31] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_Mask_Side_Contrast", tear_Mask_Side_Contrast);
			float tear_Mask_Side_Offset = _Tear_Mask_Side_Offset;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair33 = default;
			array[32] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_Mask_Side_Offset", tear_Mask_Side_Offset);
			float tear_Mask_Edge_Contrast = _Tear_Mask_Edge_Contrast;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair34 = default;
			array[33] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_Mask_Edge_Contrast", tear_Mask_Edge_Contrast);
			float tear_Mask_Edge_Offset = _Tear_Mask_Edge_Offset;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair35 = default;
			array[34] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_Mask_Edge_Offset", tear_Mask_Edge_Offset);
			float tear_Debug = _Tear_Debug;
			global::System.Collections.Generic.KeyValuePair<string, float> keyValuePair36 = default;
			array[35] = new global::System.Collections.Generic.KeyValuePair<string, float>("_Tear_Debug", tear_Debug);
			return array;
		}
	}
}
