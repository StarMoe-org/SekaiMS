using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiWeatherDialog : global::Sekai.Common1ButtonDialog
	{
		private const int WEATHER_CHANGE_COUNT = 2;

		[global::UnityEngine.SerializeField]
		private MysekaiWeatherCellList[] _weatherCellList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _tomorrowLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _timeLabel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _timeHighlight;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private global::System.TimeSpan offSet;

		private int _currTimeIndex;

		public void Setup()
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> orderWeatherList = MysekaiWeatherUtility.GetOrderWeatherList();
			_tomorrowLabel.text = global::Sekai.TimeUtility.TimestampToDateTime(orderWeatherList.LastOrDefault().scheduleDate).ToString("MM/dd");
			MysekaiWeatherCellList[] weatherCellList = _weatherCellList;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (num < weatherCellList.Length)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> range = orderWeatherList.GetRange(num2, 2);
				if (range.Count != 0)
				{
					_weatherCellList[(nint)num3].InitWeatherCell(range);
					weatherCellList = _weatherCellList;
					num++;
					num2 += 2;
					num3++;
					continue;
				}
				global::CP.LogUtility.LogError("weatherList is null");
				return;
			}
			SetTimeLabel();
			SetWeatherCellGreyOut();
		}

		private void SetTimeLabel()
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiRefreshTimePeriod> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiRefreshTimePeriods().ToList();
			global::Sekai.UI.CustomTextMesh[] timeLabel = _timeLabel;
			int num = 0;
			long num2 = 0L;
			while (num < timeLabel.Length)
			{
				int startHour = list[num].startHour;
				global::System.TimeSpan timeSpan = default;
				timeSpan = new global::System.TimeSpan(startHour, 0, 0);
				int endHour = list[num].endHour;
				global::System.TimeSpan timeSpan2 = default;
				bool flag = MysekaiWeatherUtility.IsInRefreshTime(endTime: new global::System.TimeSpan(endHour, 0, 0), startTime: timeSpan);
				_timeLabel[(nint)num2].text = timeSpan.ToString("hh\\:mm");
				global::Sekai.UI.CustomTextMesh customTextMesh = _timeLabel[(nint)num2];
				if (flag)
				{
					customTextMesh.color = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
					global::Sekai.UI.CustomTextMesh customTextMesh2 = _timeLabel[(nint)num2];
					_timeHighlight.localPosition = customTextMesh2.transform.localPosition;
					_currTimeIndex = num;
				}
				else
				{
					customTextMesh.color = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
				}
				timeLabel = _timeLabel;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private void SetWeatherCellGreyOut()
		{
			MysekaiWeatherCellList mysekaiWeatherCellList = _weatherCellList[0];
			if (mysekaiWeatherCellList is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (_currTimeIndex < 1)
			{
				return;
			}
			MysekaiWeatherCell[] weatherCell = mysekaiWeatherCellList.GetWeatherCell();
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				weatherCell[(nint)num].SetCover(isCover: true);
				if (num2 + 1 >= _currTimeIndex)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public MysekaiWeatherDialog()
		{
			global::System.TimeSpan timeSpan = default;
			offSet = new global::System.TimeSpan(0, 1, 0);
		}
	}
}
