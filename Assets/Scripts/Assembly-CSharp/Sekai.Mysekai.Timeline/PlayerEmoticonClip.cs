using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class PlayerEmoticonClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public string[] PlayerEmoticonNames;

		[global::UnityEngine.HideInInspector]
		public int SelectIndex;

		public global::UnityEngine.GameObject EffectObject { get; set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public string PlayerEmoticonName
		{
			get
			{
				string[] playerEmoticonNames = PlayerEmoticonNames;
				if (playerEmoticonNames != null)
				{
					return playerEmoticonNames[SelectIndex];
				}
				return null;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.PlayerEmoticonBehaviour>.Create(graph);
		}
	}
}
