using System;
using System.Threading.Tasks;
using UnityEngine;

namespace CP.Realtime
{
	public class LagEmulator
	{
		public static float Lag { get; set; }

		public static float RandomRange { get; set; }

		public bool HaveLag => Lag + RandomRange > 0f;

		public async global::System.Threading.Tasks.Task LagCall(global::System.Action onFinish)
		{
			float num = RandomRange;
			float num2 = UnityEngine.Random.Range(-num, num);
			float num3 = Lag;
			int num4;
			if (num2 * 1000f + num3 * 1000f == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = num2 * 1000f + num3 * 1000f;
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int num6 = num4;
			int num7;
			if (num2 * 1000f + num3 * 1000f == float.PositiveInfinity)
			{
				num7 = 1;
			}
			else
			{
				float num8 = num2 * 1000f + num3 * 1000f;
				num7 = (((uint)((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
			}
			if ((num6 & ~((byte)num7 << 31 >> 31)) >= 1)
			{
				int num9;
				if (num2 * 1000f + num3 * 1000f == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num10 = num2 * 1000f + num3 * 1000f;
					num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
				}
				int num11 = num9;
				int num12;
				if (num2 * 1000f + num3 * 1000f == float.PositiveInfinity)
				{
					num12 = 1;
				}
				else
				{
					float num13 = num2 * 1000f + num3 * 1000f;
					num12 = (((uint)((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
				}
				await global::System.Threading.Tasks.Task.Delay(num11 & ~((byte)num12 << 31 >> 31));
			}
			onFinish?.Invoke();
		}
	}
}
