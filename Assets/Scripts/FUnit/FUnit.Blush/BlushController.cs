using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Blush
{
	[global::UnityEngine.ExecuteInEditMode]
	public class BlushController : global::UnityEngine.MonoBehaviour
	{
		public const string BlushMapProperty = "_BlushMap";

		public bool updateAutomatically = true;

		[global::UnityEngine.TooltipAttribute("頬紅濃度")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float blushIntensity;

		[global::UnityEngine.TooltipAttribute("頬紅シェーダーが適用されたレンダラーとそのマテリアル番号")]
		[global::UnityEngine.SerializeField]
		private global::FUnit.RendererWithMaterialIndex[] blushRenderers;

		private const string BlushIntensityProperty = "_BlushIntensity";

		private static int blushIntensityId = global::UnityEngine.Shader.PropertyToID("_BlushIntensity");

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		public float BlushIntensity
		{
			get
			{
				return blushIntensity;
			}
			set
			{
				blushIntensity = value;
			}
		}

		public global::FUnit.RendererWithMaterialIndex[] BlushRenderers
		{
			get
			{
				return blushRenderers;
			}
			set
			{
				blushRenderers = ((value != null) ? value : global::System.Array.Empty<global::FUnit.RendererWithMaterialIndex>());
			}
		}

		public void Initialize(bool forceFindBlushRenderers = false)
		{
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			blushIntensityId = global::UnityEngine.Shader.PropertyToID("_BlushIntensity");
			if (!forceFindBlushRenderers)
			{
				if (NeedToFindBlushRenderers(blushRenderers))
				{
					blushRenderers = FindBlushRenderers(gameObject);
				}
			}
			else
			{
				blushRenderers = FindBlushRenderers(gameObject);
			}
		}

		public void Apply()
		{
			global::FUnit.RendererWithMaterialIndex[] array = blushRenderers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::FUnit.RendererWithMaterialIndex rendererWithMaterialIndex = array[(nint)num];
				global::UnityEngine.Renderer renderer = rendererWithMaterialIndex.renderer;
				int materialIndex = rendererWithMaterialIndex.materialIndex;
				renderer.GetPropertyBlock(propertyBlock, materialIndex);
				propertyBlock.SetFloat(blushIntensityId, blushIntensity);
				renderer.SetPropertyBlock(propertyBlock, materialIndex);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static global::FUnit.RendererWithMaterialIndex[] FindBlushRenderers(global::UnityEngine.GameObject rootObject)
		{
			int blushMapPropertyId = global::UnityEngine.Shader.PropertyToID("_BlushMap");
			blushIntensityId = global::UnityEngine.Shader.PropertyToID("_BlushIntensity");
			global::UnityEngine.Renderer[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
					global::UnityEngine.Material[] materials = renderer.materials;
					int num3 = materials.Length;
					if (num3 >= 1)
					{
						if ((long)(uint)num3 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						long num4 = 0L;
						int num5 = 0;
						while (true)
						{
							if (IsBlushMaterial(materials[(nint)num4], blushMapPropertyId))
							{
								list.Add(new global::FUnit.RendererWithMaterialIndex(renderer, num5));
							}
							if (num3 + -1L == num4)
							{
								break;
							}
							if ((uint)(num4 + 1L) >= (uint)materials.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num4++;
							num5++;
						}
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
			static bool IsBlushMaterial(global::UnityEngine.Material material, int nameID)
			{
				if (material != null)
				{
					if (!(material.shader != null))
					{
						return false;
					}
					if (!material.shader.name.StartsWith("FlightUnit/EnStars/Face", global::System.StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					if (!material.HasProperty(blushIntensityId))
					{
						return false;
					}
					return material.HasProperty(nameID);
				}
				return false;
			}
		}

		private static bool NeedToFindBlushRenderers(global::FUnit.RendererWithMaterialIndex[] blushRenderers)
		{
			bool flag;
			if (blushRenderers != null)
			{
				int num = blushRenderers.Length;
				if (num == 0)
				{
					flag = true;
				}
				else if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						flag = blushRenderers[(nint)num2].renderer == null;
						if (flag || num3 + 1 >= blushRenderers.Length)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		private void Start()
		{
			Initialize();
		}

		private void OnDisable()
		{
			global::FUnit.RendererWithMaterialIndex[] array = blushRenderers;
			if (array == null || propertyBlock == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::FUnit.RendererWithMaterialIndex rendererWithMaterialIndex = array[(nint)num];
				global::UnityEngine.Renderer renderer = rendererWithMaterialIndex.renderer;
				int materialIndex = rendererWithMaterialIndex.materialIndex;
				renderer.GetPropertyBlock(propertyBlock, materialIndex);
				propertyBlock.SetFloat(blushIntensityId, 0f);
				renderer.SetPropertyBlock(propertyBlock, materialIndex);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void LateUpdate()
		{
			if (updateAutomatically)
			{
				Apply();
			}
		}
	}
}
