using System;

namespace Sekai.Mysekai
{
	public class DeliverySiteDropRangeData
	{
		public float BaseAngle;

		public float AngleRange;

		public float MinDistanceRange;

		public float MaxDistanceRange;

		public DeliverySiteDropRangeData(float baseAngle, float angleRange, float minDistanceRange, float maxDistanceRange)
		{
			BaseAngle = baseAngle;
			AngleRange = angleRange;
			MinDistanceRange = minDistanceRange;
			MaxDistanceRange = maxDistanceRange;
		}

		public static DeliverySiteDropRangeData CreateAllRangeData()
		{
			return new DeliverySiteDropRangeData(0f, (float)3.141592653589793, 1.5f, 4f);
		}
	}
}
