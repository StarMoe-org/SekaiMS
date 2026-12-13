using System;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class ResetSpringBonesToAnimationBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public int iterationCount = 5;

		public float deltaTime = 1f / 60f;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			SpringManager springManager = ((playerData != null) ? (playerData as SpringManager) : null);
			if (!(springManager == null))
			{
				springManager.ResetToAnimationThisFrame(iterationCount, deltaTime);
			}
		}
	}
}
