using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class RendererWithMaterialIndex
	{
		public global::UnityEngine.Renderer renderer;

		public int materialIndex;

		public RendererWithMaterialIndex(global::UnityEngine.Renderer renderer, int materialIndex)
		{
			this.renderer = renderer;
			this.materialIndex = materialIndex;
		}

		public static global::System.Collections.Generic.IList<global::FUnit.RendererWithMaterialIndex> BuildFromAllMaterials(global::UnityEngine.Renderer renderer)
		{
			RendererWithMaterialIndex[] array;
			if (!(renderer == null))
			{
				global::UnityEngine.Material[] materials = renderer.materials;
				if (materials == null)
				{
					array = global::System.Array.Empty<RendererWithMaterialIndex>();
				}
				else
				{
					int num = materials.Length;
					if (num == 0)
					{
						array = global::System.Array.Empty<RendererWithMaterialIndex>();
					}
					else
					{
						array = new RendererWithMaterialIndex[num];
						if (num >= 1)
						{
							int num2 = 0;
							long num3 = 0L;
							while (true)
							{
								RendererWithMaterialIndex rendererWithMaterialIndex = new RendererWithMaterialIndex(renderer, num2);
								if (array == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (rendererWithMaterialIndex is RendererWithMaterialIndex)
								{
									array[(nint)num3] = rendererWithMaterialIndex;
									if ((uint)num == num3 + 1L)
									{
										break;
									}
									num2++;
									num3++;
									continue;
								}
								throw new global::System.ArrayTypeMismatchException();
							}
						}
					}
				}
			}
			else
			{
				array = global::System.Array.Empty<RendererWithMaterialIndex>();
			}
			return array;
		}

		public static global::System.Collections.Generic.IList<global::FUnit.RendererWithMaterialIndex> FindByMaterialName(global::System.Collections.Generic.IList<global::UnityEngine.Renderer> sourceRenderers, string nameToFind, global::System.StringComparison stringComparison = global::System.StringComparison.OrdinalIgnoreCase)
		{
			global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>();
			foreach (global::UnityEngine.Renderer sourceRenderer in sourceRenderers)
			{
				global::UnityEngine.Material[] array = ((!global::UnityEngine.Application.isPlaying) ? sourceRenderer.sharedMaterials : sourceRenderer.materials);
				int num = array.Length;
				if (num < 1)
				{
					continue;
				}
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if (DoesMaterialNameMatch(array[(nint)num2], nameToFind, stringComparison))
					{
						list.Add(new RendererWithMaterialIndex(sourceRenderer, num3));
					}
					if ((uint)num + -1L == num2)
					{
						break;
					}
					if ((uint)(num2 + 1L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2++;
					num3++;
				}
			}
			return list;
			static bool DoesMaterialNameMatch(UnityEngine.Object material, string b, global::System.StringComparison comparison)
			{
				if (material == null)
				{
					return false;
				}
				return string.Equals(MaterialUtilities.RemoveInstanceFromMaterialName(material.name), b, comparison);
			}
		}

		public static global::System.Collections.Generic.IList<global::FUnit.RendererWithMaterialIndex> FindWhere(global::System.Collections.Generic.IList<global::UnityEngine.Renderer> sourceRenderers, global::System.Func<global::UnityEngine.Material, bool> condition)
		{
			global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>();
			foreach (global::UnityEngine.Renderer sourceRenderer in sourceRenderers)
			{
				global::UnityEngine.Material[] array = ((!global::UnityEngine.Application.isPlaying) ? sourceRenderer.sharedMaterials : sourceRenderer.materials);
				int num = array.Length;
				if (num < 1)
				{
					continue;
				}
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if (condition == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (condition(array[(nint)num2]))
					{
						list.Add(new RendererWithMaterialIndex(sourceRenderer, num3));
					}
					if ((uint)num + -1L == num2)
					{
						break;
					}
					if ((uint)(num2 + 1L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2++;
					num3++;
				}
			}
			return list;
		}

		public override string ToString()
		{
			return string.Format("{0} {1}", (!(renderer != null)) ? "<null>" : renderer.name, materialIndex);
		}
	}
}
