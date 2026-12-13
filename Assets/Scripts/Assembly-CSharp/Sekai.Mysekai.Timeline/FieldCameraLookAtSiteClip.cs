using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class FieldCameraLookAtSiteClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.MysekaiSiteType _siteType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _easing;

		public global::Sekai.MysekaiSiteType SiteType => _siteType;

		public global::UnityEngine.AnimationCurve Easing => _easing;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FieldCameraLookAtSiteBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FieldCameraLookAtSiteBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().Clip = this;
			return scriptPlayable;
		}
	}
}
