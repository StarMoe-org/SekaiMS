using System;
using UnityEngine;

namespace FUnit
{
	public class InterpolateTransform : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Vector3 targetPosition;

		public global::UnityEngine.Quaternion targetRotation;

		private global::UnityEngine.Vector3 startPosition;

		private global::UnityEngine.Quaternion startRotation;

		private float inverseTransitionTime;

		internal float transitionTimeRemaining;

		private global::System.Func<float, float> curveFunction;

		private SteppedUpdater steppedUpdater;

		public bool IsInterpolating => transitionTimeRemaining > 0f;

		public float NormalizedTime
		{
			get
			{
				float num = inverseTransitionTime;
				return 1f - transitionTimeRemaining * num;
			}
		}

		private static float DeltaTime => global::UnityEngine.Time.deltaTime;

		public void InterpolateTo(global::UnityEngine.Vector3 inTargetPosition, global::UnityEngine.Quaternion inTargetRotation, float inTransitionTime)
		{
			InterpolateTo(inTargetPosition, inTargetRotation, inTransitionTime, Interpolator.AccelerateInOutCurve);
		}

		public void InterpolateTo(global::UnityEngine.Vector3 inTargetPosition, global::UnityEngine.Quaternion inTargetRotation, float inTransitionTime, global::System.Func<float, float> inCurveFunction)
		{
			global::UnityEngine.Transform transform = base.transform;
			curveFunction = inCurveFunction;
			float num;
			if (!(inTransitionTime <= 0f))
			{
				startPosition = transform.position;
				startRotation = transform.rotation;
				targetPosition = inTargetPosition;
				targetRotation = inTargetRotation;
				inverseTransitionTime = 1f / inTransitionTime;
				num = inTransitionTime;
			}
			else
			{
				transform.SetPositionAndRotation(inTargetPosition, inTargetRotation);
				num = 0f;
			}
			transitionTimeRemaining = num;
		}

		public void ResetInterpolateTarget(global::UnityEngine.Vector3 inTargetPosition, global::UnityEngine.Quaternion inTargetRotation)
		{
			targetPosition = inTargetPosition;
			targetRotation = inTargetRotation;
		}

		public void StopInterpolating(bool inJumpToTarget)
		{
			if (inJumpToTarget)
			{
				if (!(transitionTimeRemaining > 0f))
				{
					transitionTimeRemaining = 0f;
					return;
				}
				transform.SetPositionAndRotation(targetPosition, targetRotation);
			}
			transitionTimeRemaining = 0f;
		}

		private void SteppedUpdate(float inDeltaTime)
		{
			if (transitionTimeRemaining <= 0f)
			{
				return;
			}
			global::UnityEngine.Transform transform = base.transform;
			float num = transitionTimeRemaining;
			transitionTimeRemaining = num - inDeltaTime;
			if (!(num - inDeltaTime <= 0f))
			{
				float num2 = inverseTransitionTime;
				float num3 = curveFunction?.Invoke(1f - (num - inDeltaTime) * num2) ?? (1f - (num - inDeltaTime) * num2);
				float z = startPosition.z;
				global::UnityEngine.Quaternion a = startRotation;
				float z2 = targetPosition.z;
				global::UnityEngine.Quaternion b = targetRotation;
				float x = startPosition.x;
				float y = startPosition.y;
				float x2 = targetPosition.x;
				float y2 = targetPosition.y;
				global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.Slerp(a, b, num3);
				global::UnityEngine.Vector3 position = default;
				float num4 = x2 - x;
				float num9;
				if (!(num3 < 0f))
				{
					float num5 = 1f;
					float num6 = num3;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				position.x = x + num4 * num9;
				float num10 = y2 - y;
				float num15;
				if (!(num3 < 0f))
				{
					float num11 = 1f;
					float num12 = num3;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				position.y = y + num10 * num15;
				float num20;
				if (!(num3 < 0f))
				{
					float num16 = 1f;
					float num17 = num3;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				position.z = z + num20 * (z2 - z);
				transform.SetPositionAndRotation(position, rotation);
			}
			else
			{
				transform.SetPositionAndRotation(targetPosition, targetRotation);
				transitionTimeRemaining = 0f;
			}
		}

		private void Awake()
		{
			curveFunction = Interpolator.AccelerateInOutCurve;
			steppedUpdater = new SteppedUpdater();
		}

		private void LateUpdate()
		{
			steppedUpdater.Update(SteppedUpdate, global::UnityEngine.Time.deltaTime);
		}
	}
}
