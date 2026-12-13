using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FixtureCharacterEmoticonClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public string[] EmoticonNameList;

		[global::UnityEngine.HideInInspector]
		public int SelectIndex;

		public global::UnityEngine.GameObject EffectObject { get; set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public string EmoticonName
		{
			get
			{
				string[] emoticonNameList = EmoticonNameList;
				if (emoticonNameList != null)
				{
					return emoticonNameList[SelectIndex];
				}
				return null;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FixtureCharacterEmoticonBehaviour>.Create(graph);
		}
	}
}
