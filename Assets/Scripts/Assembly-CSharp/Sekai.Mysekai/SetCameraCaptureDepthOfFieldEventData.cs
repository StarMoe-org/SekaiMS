using System;

namespace Sekai.Mysekai
{
	public sealed class SetCameraCaptureDepthOfFieldEventData : MysekaiEventDataBase
	{
		public float DepthOfFieldIntensity;

		public SetCameraCaptureDepthOfFieldEventData(float value)
			: base(MysekaiEventType.SetCameraCaptureDepthOfField)
		{
			float minDepthOfFieldIntensity = MysekaiPhotoShotUtility.MinDepthOfFieldIntensity;
			float maxDepthOfFieldIntensity = MysekaiPhotoShotUtility.MaxDepthOfFieldIntensity;
			float num4;
			if (!(value < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
			}
			else
			{
				num4 = 0f;
			}
			DepthOfFieldIntensity = minDepthOfFieldIntensity + num4 * (maxDepthOfFieldIntensity - minDepthOfFieldIntensity);
		}
	}
}
