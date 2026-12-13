using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SetSpringBonesEnabledBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public SetSpringBonesEnabledAsset SourceAsset { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			SetSpringBonesEnabledAsset setSpringBonesEnabledAsset = SourceAsset;
			global::System.Collections.Generic.List<global::FUnit.SpringBone> cachedBones = setSpringBonesEnabledAsset.CachedBones;
			bool enableBones = setSpringBonesEnabledAsset.enableBones;
			foreach (SpringBone item in cachedBones)
			{
				if (item == null)
				{
					break;
				}
				item.enabled = enableBones;
			}
		}
	}
}
