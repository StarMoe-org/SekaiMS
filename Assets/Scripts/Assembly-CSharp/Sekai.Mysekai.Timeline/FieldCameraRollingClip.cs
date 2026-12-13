using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class FieldCameraRollingClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private FieldCameraRollingData _rollingData;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _easing;

		public FieldCameraRollingData RollingData => _rollingData;

		public global::UnityEngine.AnimationCurve Easing => _easing;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FieldCameraRollingBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FieldCameraRollingBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Clip = this;
			return scriptPlayable;
		}
	}
}
