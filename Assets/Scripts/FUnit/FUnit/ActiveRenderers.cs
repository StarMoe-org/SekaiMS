using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class ActiveRenderers : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public struct RendererInfo
		{
			public global::UnityEngine.Renderer renderer;

			public global::UnityEngine.Shader[] originalShaders;

			public RendererInfo(global::UnityEngine.Renderer renderer, global::UnityEngine.Shader[] originalShaders)
			{
				this.renderer = renderer;
				this.originalShaders = originalShaders;
			}
		}

		public RendererInfo[] activeRenderers;

		public void ResetToInitialState()
		{
			global::UnityEngine.Renderer[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Renderer>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					componentsInChildren[(nint)num].enabled = false;
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			RendererInfo[] array = activeRenderers;
			if (array.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				array[(nint)num3].renderer.enabled = true;
				if (num4 + 1 >= array.Length)
				{
					break;
				}
				num3 = (uint)(num4 + 1);
				num4++;
			}
		}

		public void SetVisible(bool visible)
		{
			RendererInfo[] array = activeRenderers;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2].renderer.enabled = visible;
				if (num == num3 + 1)
				{
					return;
				}
				array = activeRenderers;
				if (array == null)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
			throw new global::System.NullReferenceException();
		}

		public void SetOverrideShader(global::UnityEngine.Shader overrideShader)
		{
			if (overrideShader == null)
			{
				ClearOverrideShader();
				return;
			}
			RendererInfo[] array = activeRenderers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material[] materials = array[(nint)num].renderer.materials;
				if (materials.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::UnityEngine.Material material = materials[(nint)num3];
						if (!material.shader.name.Contains("eye", global::System.StringComparison.OrdinalIgnoreCase))
						{
							material.shader = overrideShader;
						}
						if (num4 + 1 >= materials.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ClearOverrideShader()
		{
			RendererInfo[] array = activeRenderers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Shader[] originalShaders = array[(nint)num].originalShaders;
				int num3 = originalShaders.Length;
				if (num3 >= 1)
				{
					global::UnityEngine.Renderer renderer = array[(nint)num].renderer;
					int num4 = 0;
					long num5 = 0L;
					while (true)
					{
						global::UnityEngine.Material[] materials = renderer.materials;
						if ((uint)num4 >= (uint)materials.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num4 >= (uint)originalShaders.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Material material = materials[(nint)num5];
						if (material is null)
						{
							throw new global::System.NullReferenceException();
						}
						material.shader = originalShaders[(nint)num5];
						if (num3 == num4 + 1)
						{
							break;
						}
						num5 = (uint)(num4 + 1);
						num4++;
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public global::UnityEngine.Renderer FindRendererByName(string rendererName)
		{
			RendererInfo[] array = activeRenderers;
			int num = array.Length;
			global::UnityEngine.Renderer renderer;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					renderer = array[(nint)num2].renderer;
					if (renderer.name == rendererName)
					{
						break;
					}
					if (num == num3 + 1)
					{
						renderer = null;
						break;
					}
					array = activeRenderers;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			else
			{
				renderer = null;
			}
			return renderer;
		}

		[global::UnityEngine.ContextMenu("Reacquire Renderers", false)]
		public void ReacquireRenderers()
		{
			global::UnityEngine.Renderer[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Renderer>();
			int num = componentsInChildren.Length;
			global::System.Collections.Generic.List<global::FUnit.ActiveRenderers.RendererInfo> list = new global::System.Collections.Generic.List<global::FUnit.ActiveRenderers.RendererInfo>(num);
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num2];
					if (renderer.enabled)
					{
						list.Add(BuildRendererInfo(renderer));
					}
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				activeRenderers = list.ToArray();
			}
			else
			{
				activeRenderers = list.ToArray();
			}
			static RendererInfo BuildRendererInfo(global::UnityEngine.Renderer renderer2)
			{
				global::UnityEngine.Material[] materials = renderer2.materials;
				int num4 = materials.Length;
				global::UnityEngine.Shader[] array = new global::UnityEngine.Shader[num4];
				if (num4 >= 1)
				{
					long num5 = 0L;
					int num6 = 0;
					while (true)
					{
						array[(nint)num5] = materials[(nint)num5].shader;
						if (num4 == num6 + 1)
						{
							break;
						}
						num5 = (uint)(num6 + 1);
						num6++;
					}
					return new RendererInfo
					{
						renderer = renderer2,
						originalShaders = array
					};
				}
				return new RendererInfo
				{
					renderer = renderer2,
					originalShaders = array
				};
			}
		}

		private void Awake()
		{
			RendererInfo[] array = activeRenderers;
			if (array != null)
			{
				if (array.Length == 0)
				{
					ReacquireRenderers();
				}
			}
			else
			{
				ReacquireRenderers();
			}
		}
	}
}
