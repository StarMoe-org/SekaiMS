using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class EnableRendererTrackBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public EnableRendererTrackAsset SourceAsset { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			EnableRendererTrackAsset enableRendererTrackAsset = SourceAsset;
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers = enableRendererTrackAsset.Renderers;
			bool enableRenderers = enableRendererTrackAsset.EnableRenderers;
			foreach (global::UnityEngine.Renderer item in renderers)
			{
				if (item == null)
				{
					break;
				}
				item.enabled = enableRenderers;
			}
		}
	}
}
