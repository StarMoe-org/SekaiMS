using System;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SpringRemoveRootPositionControlBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public bool removeYAxisOnly;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			SpringManager springManager = ((playerData != null) ? (playerData as SpringManager) : null);
			if (springManager != null)
			{
				if (removeYAxisOnly)
				{
					springManager.RemoveRootPositionYMovementOneFrame = true;
				}
				else
				{
					springManager.RemoveRootPositionMovementOneFrame = true;
				}
			}
		}
	}
}
