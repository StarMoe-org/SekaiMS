using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class TouchData
	{
		public int PointerID { get; private set; }

		public global::UnityEngine.Vector2 StartPosition { get; private set; }

		public global::UnityEngine.Vector2 CurrentPosition { get; set; }

		public global::UnityEngine.Vector2 Delta { get; set; }

		public float touchingTime { get; private set; }

		public TouchData(int id, global::UnityEngine.Vector2 start)
		{
			PointerID = id;
			StartPosition = start;
			CurrentPosition = start;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			touchingTime = 0f;
			Delta = zero;
		}

		public void UpdateTouchTime()
		{
			float num = touchingTime;
			if (num < float.MaxValue)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = num + deltaTime;
				float num3 = float.MaxValue;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				touchingTime = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
		}
	}
}
