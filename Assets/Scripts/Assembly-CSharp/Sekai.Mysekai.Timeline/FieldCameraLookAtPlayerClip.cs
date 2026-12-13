using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class FieldCameraLookAtPlayerClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _easing;

		public global::UnityEngine.AnimationCurve Easing => _easing;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FieldCameraLookAtPlayerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FieldCameraLookAtPlayerBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Clip = this;
			return scriptPlayable;
		}
	}
}
