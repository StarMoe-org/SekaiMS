using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeLipSyncStateClip : global::UnityEngine.Playables.PlayableAsset
	{
		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeLipSyncStateMixerBehaviour>.Create(graph);
		}
	}
}
