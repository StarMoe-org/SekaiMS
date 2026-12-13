using UnityEngine;

namespace FUnit
{
	public class TimeDelayAction : GameAction
	{
		private readonly float duration;

		private float timeRemaining;

		public TimeDelayAction(float inTimeDuration)
		{
			duration = inTimeDuration;
		}

		public override void Activate()
		{
			timeRemaining = duration;
		}

		public override bool Update()
		{
			float num = timeRemaining;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			timeRemaining = num - deltaTime;
			return num - deltaTime > 0f;
		}
	}
}
