using System;

namespace FUnit
{
	public class InterpolateAction : GameAction
	{
		private readonly Interpolator interpolator;

		private readonly float interpolationTime;

		private readonly global::System.Func<float, float> curveFunction;

		private readonly global::System.Action<float> onUpdate;

		private readonly float normalizedWaitTime;

		public InterpolateAction(Interpolator inInterpolator, float inInterpolationTime, global::System.Func<float, float> inCurveFunction, global::System.Action<float> inOnUpdate, float inNormalizedWaitTime = 1f)
		{
			interpolator = inInterpolator;
			interpolationTime = inInterpolationTime;
			curveFunction = inCurveFunction;
			onUpdate = inOnUpdate;
			normalizedWaitTime = inNormalizedWaitTime;
		}

		public override void Activate()
		{
			interpolator.Interpolate(interpolationTime, curveFunction, onUpdate);
		}

		public override bool Update()
		{
			float normalizedTime = interpolator.NormalizedTime;
			if (normalizedTime < 1f)
			{
				return normalizedTime < normalizedWaitTime;
			}
			return false;
		}

		public override void Kill()
		{
			interpolator.StopInterpolating(inJumpToTarget: false);
		}
	}
}
