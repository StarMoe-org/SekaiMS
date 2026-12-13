using System;

namespace FUnit
{
	public class SteppedUpdater
	{
		private float leftOverTime;

		public void Update(global::System.Action<float> updateAction, float frameTime, float stepInterval = 1f / 120f)
		{
			float num = leftOverTime;
			while (true)
			{
				updateAction(stepInterval);
				if (!(num + stepInterval + stepInterval < frameTime))
				{
					break;
				}
				num += stepInterval;
			}
			float num2 = frameTime - (num + stepInterval);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			leftOverTime = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
		}
	}
}
