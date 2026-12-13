using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/CurveSet")]
	public class CurveSet : global::UnityEngine.ScriptableObject
	{
		public global::UnityEngine.AnimationCurve[] curves;

		public static float GetCurveDuration(global::UnityEngine.AnimationCurve curve)
		{
			if (curve == null)
			{
				return 0f;
			}
			if (curve.keys == null)
			{
				return 0f;
			}
			if (curve.keys.Length == 0)
			{
				return 0f;
			}
			float num = curve.keys[0].time;
			global::UnityEngine.Keyframe[] keys = curve.keys;
			if (keys.Length < 1)
			{
				return num;
			}
			long num2 = 0L;
			float time;
			while (true)
			{
				time = ((global::UnityEngine.Keyframe)keys[(nint)num2]).time;
				if (num2 + 1L >= keys.Length)
				{
					break;
				}
				long num3 = num2 + 1L;
				num = ((!(time > num)) ? num : time);
				num2 = num3;
			}
			return (!(time > num)) ? num : time;
		}

		public static void CopyCurve(global::UnityEngine.AnimationCurve source, global::UnityEngine.AnimationCurve target)
		{
			if (target != null && source != null && source != target)
			{
				target.keys = new global::System.Collections.Generic.List<global::UnityEngine.Keyframe>(source.keys).ToArray();
				target.preWrapMode = source.preWrapMode;
				target.postWrapMode = source.postWrapMode;
			}
		}
	}
}
