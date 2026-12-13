using System;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SetSpringBonesDisabledBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public SetSpringBonesDisabledAsset SourceAsset { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			SourceAsset.ApplyToCachedBones();
		}
	}
}
