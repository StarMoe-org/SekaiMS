using System;
using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class LoopParticleTimelineEffectData
	{
		public LoopParticleControlPlayableAsset ParticleControlPlayableAsset;

		public string BindName;

		public global::UnityEngine.PropertyName ExposedName;

		public LoopParticleTimelineEffectData(LoopParticleControlPlayableAsset particleControlPlayableAsset, string bindName, global::UnityEngine.PropertyName exposedName)
		{
			ParticleControlPlayableAsset = particleControlPlayableAsset;
			BindName = bindName;
			ExposedName = exposedName;
		}
	}
}
