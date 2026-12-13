using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeEyePresetClip : global::UnityEngine.Playables.PlayableAsset
	{
		public global::Sekai.Mysekai.NPCAvatarEyeData[] EyeDataList;

		[global::UnityEngine.HideInInspector]
		public int SelectIndex;

		public bool IsChangeEyePreset
		{
			get
			{
				global::Sekai.Mysekai.NPCAvatarEyeData[] eyeDataList = EyeDataList;
				if (eyeDataList != null)
				{
					return eyeDataList.Length != 0;
				}
				return false;
			}
		}

		public string NpcAvatarEyePatternName => EyeDataList[SelectIndex].PatternName;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeEyePresetMixerBehaviour>.Create(graph);
		}
	}
}
