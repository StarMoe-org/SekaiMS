using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace FUnit
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(EnableRendererTrackAsset))]
	public class EnableRendererTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("対象のGameObjectのすべてのRendererを使用します。その場合はrendererNamesは無視されます。")]
		private bool useAllRenderers;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("表示を切り替えるRenderer名。allRenderersがオフの場合のみに使われます。")]
		private string[] rendererNames;

		public string[] RendererNames => rendererNames;

		public void ClearCachedRenderers()
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				((EnableRendererTrackAsset)clip.asset).ClearRenderers();
			}
		}

		public void CacheRenderers(global::UnityEngine.GameObject rootObject)
		{
			if (rootObject == null)
			{
				global::UnityEngine.Debug.LogError("ルートオブジェクトが無効になっています", this);
				ClearCachedRenderers();
				return;
			}
			global::System.Collections.Generic.IList<global::UnityEngine.Renderer> targetRenderers = GetTargetRenderers(rootObject);
			if (targetRenderers.Count != 0)
			{
				AssignRenderersToClips(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>(GetClips()), targetRenderers);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning($"<b>{rootObject}</b> に対象のRendererは見つかりません", this);
			}
			static void AssignRenderersToClips(global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TimelineClip> clips, global::System.Collections.Generic.IList<global::UnityEngine.Renderer> newItems)
			{
				int count = clips.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						((EnableRendererTrackAsset)clips[num].asset).SetRenderers(newItems);
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
				}
			}
		}

		private global::System.Collections.Generic.IList<global::UnityEngine.Renderer> GetTargetRenderers(global::UnityEngine.GameObject rootObject)
		{
			if (useAllRenderers)
			{
				return rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			}
			string[] array = rendererNames;
			if (array != null)
			{
				if (array.Length == 0)
				{
					global::UnityEngine.Debug.LogError("RendererNamesが空になっています", this);
					ClearCachedRenderers();
					return global::System.Array.Empty<global::UnityEngine.Renderer>();
				}
				return FindRenderersByName(rootObject, array);
			}
			global::UnityEngine.Debug.LogError("RendererNamesが空になっています", this);
			ClearCachedRenderers();
			return global::System.Array.Empty<global::UnityEngine.Renderer>();
			static global::System.Collections.Generic.List<global::UnityEngine.Renderer> FindRenderersByName(global::UnityEngine.GameObject gameObject, string[] rendererNames)
			{
				if (rendererNames == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>(rendererNames.Length);
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
						if (global::System.Array.IndexOf(rendererNames, renderer.name) != -1)
						{
							list.Add(renderer);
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
		}
	}
}
