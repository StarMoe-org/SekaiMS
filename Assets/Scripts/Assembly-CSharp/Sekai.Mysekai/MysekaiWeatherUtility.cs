using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public static class MysekaiWeatherUtility
	{
		public static global::System.TimeSpan GetTimeSpan(int hour)
		{
			global::System.TimeSpan timeSpan = default;
			return new global::System.TimeSpan(hour, 0, 0);
		}

		public static global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> GetOrderWeatherList()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiPhenomenaSchedules.OrderBy((global::Sekai.ApiData.MysekaiPhenomenaSchedule x) => global::Sekai.TimeUtility.TimestampToDateTime(x.scheduleDate)).ToList();
		}

		public static bool IsInRefreshTime(global::System.TimeSpan startTime, global::System.TimeSpan endTime)
		{
			global::System.TimeSpan timeSpan = global::Sekai.TimeUtility.TimestampToDateTime(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.refreshedAt).TimeOfDay;
			if ((uint)timeSpan.Hours >> 31 << 31 == 0 && timeSpan.Hours <= 4)
			{
				global::System.TimeSpan timeSpan2 = default;
				timeSpan = timeSpan.Add(new global::System.TimeSpan(24, 0, 0));
			}
			if (startTime <= timeSpan)
			{
				return timeSpan < endTime;
			}
			return false;
		}
	}
}
