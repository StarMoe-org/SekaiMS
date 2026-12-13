using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class EyeHighlightFader : global::UnityEngine.MonoBehaviour
	{
		public bool applyAutomatically = true;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float allHighlightFade;

		[global::UnityEngine.SerializeField]
		private RendererWithMaterialIndex[] eyeRenderers;

		private static int highlightFadePropertyId;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		public void FindEyeRenderers()
		{
			FindEyeRenderers(gameObject);
		}

		public void FindEyeRenderers(global::UnityEngine.GameObject root)
		{
			eyeRenderers = FindChildEyeRenderers(root);
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			static RendererWithMaterialIndex[] FindChildEyeRenderers(global::UnityEngine.GameObject gameObject)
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
						int num3 = materials.Length;
						if (num3 >= 1)
						{
							if (num3 == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							long num4 = 0L;
							int num5 = 0;
							while (true)
							{
								if (materials[(nint)num4].shader.name.StartsWith("FlightUnit/EnStars/Eye", global::System.StringComparison.OrdinalIgnoreCase))
								{
									list.Add(new RendererWithMaterialIndex(renderer, num5));
								}
								if (num3 + -1 == num5)
								{
									break;
								}
								if ((uint)(num5 + 1) >= (uint)materials.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								num4 = (uint)(num5 + 1);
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
			}
		}

		public void Initialize()
		{
			Initialize(gameObject);
		}

		public void Initialize(global::UnityEngine.GameObject root)
		{
			highlightFadePropertyId = global::UnityEngine.Shader.PropertyToID("_HighlightFade");
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			RendererWithMaterialIndex[] array = eyeRenderers;
			if (array != null)
			{
				if (array.Length == 0)
				{
					FindEyeRenderers(root);
				}
			}
			else
			{
				FindEyeRenderers(root);
			}
		}

		public void Apply()
		{
			RendererWithMaterialIndex[] array = eyeRenderers;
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
				propertyBlock.SetFloat(highlightFadePropertyId, allHighlightFade);
				rendererWithMaterialIndex.renderer.SetPropertyBlock(propertyBlock, rendererWithMaterialIndex.materialIndex);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void Awake()
		{
			Initialize(gameObject);
		}

		private void LateUpdate()
		{
			if (applyAutomatically)
			{
				Apply();
			}
		}
	}
}
