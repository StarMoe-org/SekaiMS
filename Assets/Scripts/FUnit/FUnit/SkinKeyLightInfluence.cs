using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SkinKeyLightInfluence : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("キャラの肌へのキーライトの影響値")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float keyLightInfluence = 1f;

		private static readonly int keyLightInfluencePropertyID = global::UnityEngine.Shader.PropertyToID("_KeyLightInfluence");

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		private global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> skinRendererInfos;

		private void Start()
		{
			propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			skinRendererInfos = FindSkinRenderers(gameObject);
			static global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> FindSkinRenderers(global::UnityEngine.GameObject gameObject)
			{
				global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>();
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
						global::UnityEngine.Material[] array = ((!global::UnityEngine.Application.isPlaying) ? renderer.sharedMaterials : renderer.materials);
						int num3 = array.Length;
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
								if (IsSkinMaterial(array[(nint)num4]))
								{
									list.Add(new RendererWithMaterialIndex(renderer, num5));
								}
								if ((uint)num3 + -1L == num4)
								{
									break;
								}
								if ((uint)(num4 + 1L) >= (uint)array.Length)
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
					return list;
				}
				return list;
			}
			static bool IsSkinMaterial(global::UnityEngine.Material material)
			{
				if (!material.name.Contains("skin", global::System.StringComparison.OrdinalIgnoreCase))
				{
					string text = material.shader.name;
					if (text.Contains("face", global::System.StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return text.Contains("eye", global::System.StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
		}

		private void LateUpdate()
		{
			foreach (RendererWithMaterialIndex skinRendererInfo in skinRendererInfos)
			{
				skinRendererInfo.renderer.GetPropertyBlock(propertyBlock, skinRendererInfo.materialIndex);
				propertyBlock.SetFloat(keyLightInfluencePropertyID, keyLightInfluence);
				skinRendererInfo.renderer.SetPropertyBlock(propertyBlock, skinRendererInfo.materialIndex);
			}
		}
	}
}
