using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class LoopParticleControlPlayableAsset : global::UnityEngine.Playables.PlayableAsset
	{
		public global::UnityEngine.ExposedReference<global::UnityEngine.GameObject> TargetGameObject;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LoopParticleControlBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LoopParticleControlBehaviour>.Create(graph);
			LoopParticleControlBehaviour behaviour = scriptPlayable.GetBehaviour();
			global::UnityEngine.IExposedPropertyTable resolver = ((global::UnityEngine.Playables.PlayableGraph)graph).GetResolver();
			global::UnityEngine.GameObject gameObject = TargetGameObject.Resolve(resolver);
			if (behaviour != null)
			{
				if (!(gameObject != null))
				{
					return scriptPlayable;
				}
				behaviour.SetTargetGameObject(gameObject);
			}
			return scriptPlayable;
		}
	}
}
