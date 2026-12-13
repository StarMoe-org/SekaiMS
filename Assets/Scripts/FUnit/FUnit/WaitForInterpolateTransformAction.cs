namespace FUnit
{
	public class WaitForInterpolateTransformAction : GameAction
	{
		private readonly InterpolateTransform interpolator;

		private readonly float normalizedWaitTime;

		private bool isWaiting;

		public WaitForInterpolateTransformAction(InterpolateTransform inInterpolator, float inNormalizedWaitTime = 1f)
		{
			interpolator = inInterpolator;
			normalizedWaitTime = inNormalizedWaitTime;
			isWaiting = true;
		}

		public override void Activate()
		{
			isWaiting = true;
		}

		public override bool Update()
		{
			if (isWaiting)
			{
				InterpolateTransform interpolateTransform = interpolator;
				float transitionTimeRemaining = interpolateTransform.transitionTimeRemaining;
				float normalizedTime = interpolateTransform.NormalizedTime;
				if (transitionTimeRemaining > 0f)
				{
					return normalizedTime < normalizedWaitTime;
				}
				return false;
			}
			return false;
		}

		public override void Kill()
		{
			isWaiting = false;
		}
	}
}
