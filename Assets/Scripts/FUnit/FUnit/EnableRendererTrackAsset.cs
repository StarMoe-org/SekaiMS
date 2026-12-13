using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class EnableRendererTrackAsset : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private bool enableRenderers = true;

		public bool EnableRenderers => enableRenderers;

		public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers { get; private set; }

		public void ClearRenderers()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = Renderers;
			if (list == null)
			{
				Renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
				list = Renderers;
			}
			int count = list.Count;
			list.Clear();
		}

		public void SetRenderers(global::System.Collections.Generic.IList<global::UnityEngine.Renderer> newRenderers)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = Renderers;
			if (list == null)
			{
				Renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
				list = Renderers;
			}
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = Renderers;
			}
			list.AddRange(newRenderers);
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::FUnit.EnableRendererTrackBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::FUnit.EnableRendererTrackBehaviour>.Create(graph);
			EnableRendererTrackBehaviour behaviour = scriptPlayable.GetBehaviour();
			if (Renderers == null)
			{
				Renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
			}
			behaviour.SourceAsset = this;
			return scriptPlayable;
		}
	}
}
