using System;
using UnityEngine;

namespace FUnit
{
	public class SetPositionToCameraFOV : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Camera targetCamera;

		public float multiplier = -100f;

		private void Start()
		{
			if (targetCamera == null)
			{
				targetCamera = GetComponentInParent<global::UnityEngine.Camera>();
			}
		}

		private void LateUpdate()
		{
			global::UnityEngine.Camera camera = targetCamera;
			float num = multiplier;
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			float num2 = global::System.Math.Abs(num * localPosition.x);
			float num3 = 1f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			camera.fieldOfView = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
		}
	}
}
