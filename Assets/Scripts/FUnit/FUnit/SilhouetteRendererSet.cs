using System;
using UnityEngine;

namespace FUnit
{
	public class SilhouetteRendererSet : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("全てのシルエットが投影されるマスクレンダラー")]
		public global::UnityEngine.Renderer[] maskRenderers;

		[global::UnityEngine.TooltipAttribute("シルエットを作るレンダラー")]
		public global::UnityEngine.Renderer[] silhouetteRenderers;

		private void Start()
		{
			bool flag = SceneSilhouetteRenderers.TryGetInstance(out var renderers);
			global::UnityEngine.Renderer[] array = maskRenderers;
			if (flag)
			{
				if (array != null)
				{
					int num = array.Length;
					if (num >= 1)
					{
						long num2 = 0L;
						uint num3 = (uint)num;
						while (true)
						{
							if ((uint)num2 >= num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (renderers is null)
							{
								throw new global::System.NullReferenceException();
							}
							global::UnityEngine.Renderer newRenderer = array[(nint)num2];
							renderers.AddMaskRenderer(newRenderer);
							int num4 = array.Length;
							if (num2 + 1L >= num4)
							{
								break;
							}
							num2++;
							num3 = (uint)num4;
						}
					}
				}
				global::UnityEngine.Renderer[] array2 = silhouetteRenderers;
				if (array2 == null)
				{
					return;
				}
				int num5 = array2.Length;
				if (num5 < 1)
				{
					return;
				}
				long num6 = 0L;
				uint num7 = (uint)num5;
				while (true)
				{
					if ((uint)num6 >= num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (renderers is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Renderer newRenderer2 = array2[(nint)num6];
					renderers.AddSilhouetteRenderer(newRenderer2);
					int num8 = array2.Length;
					if (num6 + 1L >= num8)
					{
						break;
					}
					num6++;
					num7 = (uint)num8;
				}
			}
			else if (array != null && array.Length != 0)
			{
				global::UnityEngine.Debug.LogWarning($"<b>{this}</b> : シーンにシルエット用のカメラが存在しません。\n" + "シルエットが正常に描画されない可能性があります。", gameObject);
			}
		}

		private void OnDestroy()
		{
			if (!SceneSilhouetteRenderers.TryGetInstance(out var renderers))
			{
				return;
			}
			global::UnityEngine.Renderer[] array = maskRenderers;
			if (array != null)
			{
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (renderers is null)
						{
							throw new global::System.NullReferenceException();
						}
						global::UnityEngine.Renderer rendererToRemove = array[(nint)num2];
						renderers.RemoveRenderer(rendererToRemove);
						int num4 = array.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
			}
			global::UnityEngine.Renderer[] array2 = silhouetteRenderers;
			if (array2 == null)
			{
				return;
			}
			int num5 = array2.Length;
			if (num5 < 1)
			{
				return;
			}
			long num6 = 0L;
			uint num7 = (uint)num5;
			while (true)
			{
				if ((uint)num6 >= num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (renderers is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Renderer rendererToRemove2 = array2[(nint)num6];
				renderers.RemoveRenderer(rendererToRemove2);
				int num8 = array2.Length;
				if (num6 + 1L >= num8)
				{
					break;
				}
				num6++;
				num7 = (uint)num8;
			}
		}
	}
}
