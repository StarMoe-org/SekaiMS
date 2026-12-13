using System;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class OverrideSpringManagerTimestepBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public float timestep = 2f;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			SpringManager springManager = ((playerData != null) ? (playerData as SpringManager) : null);
			if (!(springManager == null))
			{
				springManager.OverrideTimestepThisFrame = timestep;
			}
		}
	}
}
