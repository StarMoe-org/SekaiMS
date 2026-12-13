using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace Sekai.Mysekai.Timeline
{
	public class FadeCharacterClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_animationCurve")]
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.AnimationCurve AnimationCurve;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.FadeCharacterBehaviour>.Create(graph);
		}
	}
}
