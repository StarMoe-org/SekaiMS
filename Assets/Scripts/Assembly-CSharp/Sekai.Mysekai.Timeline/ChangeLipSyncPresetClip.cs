using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeLipSyncPresetClip : global::UnityEngine.Playables.PlayableAsset
	{
		public global::Sekai.Mysekai.NPCAvatarLipSyncData[] LipSyncDataList;

		[global::UnityEngine.HideInInspector]
		public int SelectIndex;

		public bool IsChangeLipSyncPreset
		{
			get
			{
				global::Sekai.Mysekai.NPCAvatarLipSyncData[] lipSyncDataList = LipSyncDataList;
				if (lipSyncDataList != null)
				{
					return lipSyncDataList.Length != 0;
				}
				return false;
			}
		}

		public string NpcAvatarLipSyncPatternName => LipSyncDataList[SelectIndex].Name;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeLipSyncPresetMixerBehaviour>.Create(graph);
		}
	}
}
