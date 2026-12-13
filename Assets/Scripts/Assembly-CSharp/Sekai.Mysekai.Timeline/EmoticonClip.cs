using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class EmoticonClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		private EmoticonBehaviour _emoticonBehaviour;

		public string[] EmoticonNames;

		public bool UseRootTransform = true;

		[global::UnityEngine.HideInInspector]
		public int SelectIndex;

		public global::UnityEngine.GameObject EffectObject { get; set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public int CharacterUnitId { get; private set; }

		public string EmoticonName => EmoticonNames[SelectIndex];

		public void SetCharacterId(int npcCharacterUnitId)
		{
			CharacterUnitId = npcCharacterUnitId;
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.EmoticonBehaviour>.Create(graph);
		}
	}
}
