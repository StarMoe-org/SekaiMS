using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class SceneSilhouetteRenderers : global::UnityEngine.MonoBehaviour
	{
		public struct SilhouetteRendererItem
		{
			public global::UnityEngine.Renderer renderer;

			public int materialIndex;

			public global::UnityEngine.Material material;

			public SilhouetteRendererItem(global::UnityEngine.Renderer renderer, int materialIndex, global::UnityEngine.Material material)
			{
				this.renderer = renderer;
				this.material = material;
				this.materialIndex = materialIndex;
			}
		}

		internal enum Culling
		{
			None,
			Back,
			Front
		}

		private class RendererComparer : global::System.Collections.Generic.IComparer<global::UnityEngine.Renderer>
		{
			public global::UnityEngine.Vector3 CameraForward { get; set; }

			public int Compare(global::UnityEngine.Renderer item1, global::UnityEngine.Renderer item2)
			{
				if (item2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = CameraForward.x;
				float y = CameraForward.y;
				float z = CameraForward.z;
				global::UnityEngine.Bounds bounds = item2.bounds;
				global::UnityEngine.Bounds bounds2 = item1.bounds;
				return (z * (bounds.center.z - bounds2.center.z) + (x * (bounds.center.x - bounds2.center.x) + y * (bounds.center.y - bounds2.center.y)) != 0f) ? ((!(z * (bounds.center.z - bounds2.center.z) + (x * (bounds.center.x - bounds2.center.x) + y * (bounds.center.y - bounds2.center.y)) < 0f)) ? 1 : (-1)) : 0;
			}
		}

		[global::UnityEngine.TooltipAttribute("不透明シルエットシェーダー")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("Shaders")]
		private global::UnityEngine.Shader opaqueSilhouetteShader;

		[global::UnityEngine.TooltipAttribute("半透明・アルファクリップ用のシルエットシェーダー")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader transparentSilhouetteShader;

		[global::UnityEngine.HeaderAttribute("Initial Renderers")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Start時に登録されるマスクレンダラー")]
		private global::UnityEngine.Renderer[] initialMaskRenderers;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Start時に登録されるシルエットレンダラー")]
		private global::UnityEngine.Renderer[] initialSilhouetteRenderers;

		private static SceneSilhouetteRenderers instance;

		private static bool hasInstance;

		private static readonly int SourceBlendId = global::UnityEngine.Shader.PropertyToID("_SrcBlend");

		private static readonly int DestBlendId = global::UnityEngine.Shader.PropertyToID("_DstBlend");

		private static readonly int CullingId = global::UnityEngine.Shader.PropertyToID("_Culling");

		private static readonly int AlphaClipId = global::UnityEngine.Shader.PropertyToID("_EnableAlphaClip");

		private global::System.Collections.Generic.List<global::UnityEngine.Renderer> maskRenderers;

		private global::UnityEngine.Material opaqueDoubleSidedMaterial;

		private global::UnityEngine.Material opaqueBackCulledMaterial;

		private global::UnityEngine.Material opaqueFrontCulledMaterial;

		private RendererComparer _rendererComparer = new RendererComparer();

		public global::System.Collections.Generic.List<global::UnityEngine.Renderer> MaskRenderers => maskRenderers;

		public global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> OpaqueSilhouetteRenderersDoubleSided { get; private set; }

		public global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> OpaqueSilhouetteRenderersBackCulled { get; private set; }

		public global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> OpaqueSilhouetteRenderersFrontCulled { get; private set; }

		public global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> TransparentSilhouetteRenderers { get; private set; }

		public static bool TryGetInstance(out SceneSilhouetteRenderers renderers)
		{
			renderers = ((!hasInstance) ? null : instance);
			return hasInstance;
		}

		public int GetTotalSilhouetteRendererCount()
		{
			int num = OpaqueSilhouetteRenderersDoubleSided?.Count ?? 0;
			return (OpaqueSilhouetteRenderersBackCulled?.Count ?? 0) + num + (OpaqueSilhouetteRenderersFrontCulled?.Count ?? 0) + (TransparentSilhouetteRenderers?.Count ?? 0);
		}

		public void AddMaskRenderer(global::UnityEngine.Renderer newRenderer)
		{
			if (newRenderer == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = maskRenderers;
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list2;
			if (list == null)
			{
				list2 = null;
			}
			else
			{
				if (list.Contains(newRenderer))
				{
					return;
				}
				list2 = maskRenderers;
			}
			if (list2 == null)
			{
				maskRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
				list2 = maskRenderers;
			}
			list2.Add(newRenderer);
		}

		public void ClearMaskRenderers()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = maskRenderers;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
		}

		public void SortMaskRenderers(global::UnityEngine.Camera targetCamera)
		{
			_rendererComparer.CameraForward = targetCamera.transform.forward;
			maskRenderers.Sort(_rendererComparer);
		}

		public void AddSilhouetteRenderer(global::UnityEngine.Renderer newRenderer)
		{
			if (newRenderer == null)
			{
				return;
			}
			if (OpaqueSilhouetteRenderersDoubleSided == null)
			{
				OpaqueSilhouetteRenderersDoubleSided = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			if (OpaqueSilhouetteRenderersBackCulled == null)
			{
				OpaqueSilhouetteRenderersBackCulled = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			if (OpaqueSilhouetteRenderersFrontCulled == null)
			{
				OpaqueSilhouetteRenderersFrontCulled = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			if (TransparentSilhouetteRenderers == null)
			{
				TransparentSilhouetteRenderers = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			foreach (SilhouetteRendererItem item in OpaqueSilhouetteRenderersDoubleSided)
			{
				if (!(item.renderer == newRenderer))
				{
					continue;
				}
				return;
			}
			foreach (SilhouetteRendererItem item2 in OpaqueSilhouetteRenderersBackCulled)
			{
				if (!(item2.renderer == newRenderer))
				{
					continue;
				}
				return;
			}
			foreach (SilhouetteRendererItem item3 in OpaqueSilhouetteRenderersFrontCulled)
			{
				if (!(item3.renderer == newRenderer))
				{
					continue;
				}
				return;
			}
			foreach (SilhouetteRendererItem item4 in TransparentSilhouetteRenderers)
			{
				if (!(item4.renderer == newRenderer))
				{
					continue;
				}
				return;
			}
			InitializeSharedMaterials();
			global::UnityEngine.Material[] sharedMaterials = newRenderer.sharedMaterials;
			int num = sharedMaterials.Length;
			if (num < 1)
			{
				return;
			}
			if ((long)(uint)num == 0L)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Material material = sharedMaterials[(nint)num2];
				global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> list;
				global::UnityEngine.Material material2;
				if (IsMaterialOpaque(material))
				{
					switch (GetCulling(material))
					{
					case Culling.Front:
						list = OpaqueSilhouetteRenderersFrontCulled;
						material2 = opaqueFrontCulledMaterial;
						break;
					default:
						list = OpaqueSilhouetteRenderersDoubleSided;
						material2 = opaqueDoubleSidedMaterial;
						break;
					case Culling.Back:
						list = OpaqueSilhouetteRenderersBackCulled;
						material2 = opaqueBackCulledMaterial;
						break;
					}
				}
				else
				{
					material2 = new global::UnityEngine.Material(sharedMaterials[(nint)num2]);
					material2.shader = transparentSilhouetteShader;
					list = TransparentSilhouetteRenderers;
				}
				list.Add(new SilhouetteRendererItem
				{
					renderer = newRenderer,
					materialIndex = num3,
					material = material2
				});
				if ((uint)num + -1L == num2)
				{
					return;
				}
				if ((uint)(num2 + 1L) >= (uint)sharedMaterials.Length)
				{
					break;
				}
				num2++;
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
			static Culling GetCulling(global::UnityEngine.Material material3)
			{
				if (material3.HasProperty(CullingId))
				{
					return (Culling)material3.GetInt(CullingId);
				}
				return Culling.None;
			}
			static bool IsMaterialOpaque(global::UnityEngine.Material material3)
			{
				if (material3.HasProperty(AlphaClipId) && material3.GetInt(AlphaClipId) != 0)
				{
					return false;
				}
				if (material3.HasProperty(SourceBlendId))
				{
					if (material3.GetInt(SourceBlendId) != 1)
					{
						return false;
					}
					return material3.GetInt(DestBlendId) == 0;
				}
				return true;
			}
		}

		public void RemoveRenderer(global::UnityEngine.Renderer rendererToRemove)
		{
			RemoveMaskRenderer(maskRenderers, rendererToRemove);
			RemoveOpaqueSilhouetteRenderer(OpaqueSilhouetteRenderersFrontCulled, rendererToRemove);
			RemoveOpaqueSilhouetteRenderer(OpaqueSilhouetteRenderersBackCulled, rendererToRemove);
			RemoveOpaqueSilhouetteRenderer(OpaqueSilhouetteRenderersDoubleSided, rendererToRemove);
			RemoveTransparentSilhouetteRenderer(TransparentSilhouetteRenderers, rendererToRemove);
			static void RemoveMaskRenderer(global::System.Collections.Generic.List<global::UnityEngine.Renderer> maskRenderers, global::UnityEngine.Renderer renderer)
			{
				if (maskRenderers != null)
				{
					int count = maskRenderers.Count;
					if (count + -1 >= 0)
					{
						int num = count + -1;
						while (true)
						{
							if (maskRenderers[num] == renderer)
							{
								maskRenderers.RemoveAt(num);
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
			}
			static void RemoveOpaqueSilhouetteRenderer(global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> rendererItems, global::UnityEngine.Renderer renderer)
			{
				if (rendererItems != null)
				{
					int count = rendererItems.Count;
					if (count + -1 >= 0)
					{
						int num = count + -1;
						while (true)
						{
							if (rendererItems[num].renderer == renderer)
							{
								rendererItems.RemoveAt(num);
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
			}
			static void RemoveTransparentSilhouetteRenderer(global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> rendererItems, global::UnityEngine.Renderer renderer)
			{
				if (rendererItems != null)
				{
					int count = rendererItems.Count;
					if (count + -1 >= 0)
					{
						int num = count + -1;
						while (true)
						{
							if (rendererItems[num].renderer == renderer)
							{
								UnityEngine.Object.Destroy(rendererItems[num].material);
								rendererItems.RemoveAt(num);
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
			}
		}

		public void ClearSilhouetteRenderers()
		{
			global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> list = TransparentSilhouetteRenderers;
			if (list != null)
			{
				foreach (SilhouetteRendererItem item in list)
				{
					UnityEngine.Object.Destroy(item.material);
				}
				global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> list2 = TransparentSilhouetteRenderers;
				int count = list2.Count;
				list2.Clear();
			}
			global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> list3 = OpaqueSilhouetteRenderersDoubleSided;
			if (list3 != null)
			{
				int count2 = list3.Count;
				list3.Clear();
			}
			global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> list4 = OpaqueSilhouetteRenderersBackCulled;
			if (list4 != null)
			{
				int count3 = list4.Count;
				list4.Clear();
			}
			global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem> list5 = OpaqueSilhouetteRenderersFrontCulled;
			if (list5 != null)
			{
				int count4 = list5.Count;
				list5.Clear();
			}
		}

		private void InitializeSharedMaterials()
		{
			if (opaqueDoubleSidedMaterial == null)
			{
				opaqueDoubleSidedMaterial = new global::UnityEngine.Material(opaqueSilhouetteShader);
			}
			if (opaqueBackCulledMaterial == null)
			{
				opaqueBackCulledMaterial = new global::UnityEngine.Material(opaqueSilhouetteShader);
			}
			if (opaqueFrontCulledMaterial == null)
			{
				opaqueFrontCulledMaterial = new global::UnityEngine.Material(opaqueSilhouetteShader);
			}
			opaqueDoubleSidedMaterial.SetInt(CullingId, 0);
			opaqueBackCulledMaterial.SetInt(CullingId, 1);
			opaqueFrontCulledMaterial.SetInt(CullingId, 2);
		}

		private void DestroySharedMaterials()
		{
			if (opaqueDoubleSidedMaterial != null)
			{
				UnityEngine.Object.Destroy(opaqueDoubleSidedMaterial);
				opaqueDoubleSidedMaterial = null;
			}
			if (opaqueBackCulledMaterial != null)
			{
				UnityEngine.Object.Destroy(opaqueBackCulledMaterial);
				opaqueBackCulledMaterial = null;
			}
			if (opaqueFrontCulledMaterial != null)
			{
				UnityEngine.Object.Destroy(opaqueFrontCulledMaterial);
				opaqueFrontCulledMaterial = null;
			}
		}

		private void Awake()
		{
			if (maskRenderers == null)
			{
				maskRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
			}
			if (OpaqueSilhouetteRenderersDoubleSided == null)
			{
				OpaqueSilhouetteRenderersDoubleSided = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			if (OpaqueSilhouetteRenderersBackCulled == null)
			{
				OpaqueSilhouetteRenderersBackCulled = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			if (OpaqueSilhouetteRenderersFrontCulled == null)
			{
				OpaqueSilhouetteRenderersFrontCulled = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			if (TransparentSilhouetteRenderers == null)
			{
				TransparentSilhouetteRenderers = new global::System.Collections.Generic.List<global::FUnit.SceneSilhouetteRenderers.SilhouetteRendererItem>();
			}
			instance = this;
			hasInstance = true;
		}

		private void Start()
		{
			global::UnityEngine.Renderer[] array = initialMaskRenderers;
			if (array != null && array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					AddMaskRenderer(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.Renderer[] array2 = initialSilhouetteRenderers;
			if (array2 == null || array2.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				AddSilhouetteRenderer(array2[(nint)num2]);
				if (num2 + 1L >= array2.Length)
				{
					break;
				}
				num2++;
			}
		}

		private void OnDestroy()
		{
			ClearSilhouetteRenderers();
			DestroySharedMaterials();
			if (!(instance != this))
			{
				hasInstance = false;
				instance = null;
			}
		}
	}
}
