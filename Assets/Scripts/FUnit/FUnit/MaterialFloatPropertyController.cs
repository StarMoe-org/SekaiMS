using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class MaterialFloatPropertyController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string propertyName;

		public float propertyValue;

		private RendererWithMaterialIndex[] renderers;

		private int propertyId;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		public string PropertyName => propertyName;

		public void SetPropertyName(string newPropertyName)
		{
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			propertyName = ((newPropertyName != null) ? newPropertyName : "");
			propertyId = global::UnityEngine.Shader.PropertyToID(propertyName);
			renderers = ReacquireMaterials(gameObject, propertyId);
			static RendererWithMaterialIndex[] ReacquireMaterials(global::UnityEngine.GameObject gameObject, int propertyId)
			{
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>();
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
						global::UnityEngine.Material[] materials = renderer.materials;
						if (materials.Length >= 1)
						{
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								global::UnityEngine.Material material = materials[(nint)num3];
								if (material != null && material.HasProperty(propertyId))
								{
									list.Add(new RendererWithMaterialIndex(renderer, num4));
								}
								if (num3 + 1L >= materials.Length)
								{
									break;
								}
								num3++;
								num4++;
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
			}
		}

		private void Start()
		{
			if (propertyBlock == null)
			{
				SetPropertyName(propertyName);
			}
		}

		private void LateUpdate()
		{
			RendererWithMaterialIndex[] array = renderers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RendererWithMaterialIndex rendererWithMaterialIndex = array[(nint)num];
				rendererWithMaterialIndex.renderer.GetPropertyBlock(propertyBlock, rendererWithMaterialIndex.materialIndex);
				propertyBlock.SetFloat(propertyId, propertyValue);
				rendererWithMaterialIndex.renderer.SetPropertyBlock(propertyBlock, rendererWithMaterialIndex.materialIndex);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
