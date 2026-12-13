using System;
using UnityEngine;

namespace FUnit
{
	public class InterpolateTransformAction : GameAction
	{
		public struct PositionRotationPair
		{
			public global::UnityEngine.Vector3 position;

			public global::UnityEngine.Quaternion rotation;

			public PositionRotationPair(global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation)
			{
				this.position = position;
				this.rotation = rotation;
			}
		}

		private readonly InterpolateTransform interpolator;

		private readonly global::System.Func<global::FUnit.InterpolateTransformAction.PositionRotationPair> getTargetOrientationFunction;

		private readonly float interpolationTime;

		private readonly global::System.Func<float, float> curveFunction;

		public InterpolateTransformAction(InterpolateTransform inInterpolator, global::System.Func<global::FUnit.InterpolateTransformAction.PositionRotationPair> inGetTargetOrientationFunction, float inInterpolationTime, global::System.Func<float, float> inCurveFunction)
		{
			interpolator = inInterpolator;
			getTargetOrientationFunction = inGetTargetOrientationFunction;
			curveFunction = inCurveFunction;
			interpolationTime = inInterpolationTime;
		}

		public override void Activate()
		{
			PositionRotationPair positionRotationPair = getTargetOrientationFunction();
			interpolator.InterpolateTo(positionRotationPair.position, positionRotationPair.rotation, interpolationTime, curveFunction);
		}

		public override bool Update()
		{
			PositionRotationPair positionRotationPair = getTargetOrientationFunction();
			InterpolateTransform interpolateTransform = interpolator;
			interpolateTransform.targetPosition.x = positionRotationPair.position.x;
			interpolateTransform.targetPosition.y = positionRotationPair.position.y;
			interpolateTransform.targetPosition.z = positionRotationPair.position.z;
			interpolateTransform.targetRotation.x = positionRotationPair.rotation.x;
			interpolateTransform.targetRotation.y = positionRotationPair.rotation.y;
			interpolateTransform.targetRotation.z = positionRotationPair.rotation.z;
			interpolateTransform.targetRotation.w = positionRotationPair.rotation.w;
			InterpolateTransform interpolateTransform2 = interpolator;
			return interpolateTransform.IsInterpolating;
		}

		public override void Kill()
		{
			interpolator.StopInterpolating(inJumpToTarget: true);
		}
	}
}
