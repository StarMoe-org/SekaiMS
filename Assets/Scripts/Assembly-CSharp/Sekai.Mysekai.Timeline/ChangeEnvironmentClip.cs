using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeEnvironmentClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private int _environmentId;

		public int EnvironmentId => _environmentId;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.ChangeEnvironmentMixerBehaviour>.Create(graph);
		}
	}
}
