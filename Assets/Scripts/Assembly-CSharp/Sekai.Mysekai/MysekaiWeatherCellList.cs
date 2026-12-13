using System;
using System.Collections.Generic;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiWeatherCellList : global::UnityEngine.MonoBehaviour
	{
		private const int CELL_COUNT = 2;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _content;

		[global::UnityEngine.SerializeField]
		private MysekaiWeatherCell _weatherCellPrefab;

		private MysekaiWeatherCell[] _weatherCell;

		private global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> _phenomenaScheduleList;

		public void InitWeatherCell(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> weatherList)
		{
			_phenomenaScheduleList = weatherList;
			_weatherCell = new MysekaiWeatherCell[2];
			long num = 0L;
			int index = 0;
			bool flag = true;
			while (true)
			{
				MysekaiWeatherCell weatherCellPrefab = _weatherCellPrefab;
				MysekaiWeatherCell[] weatherCell = _weatherCell;
				MysekaiWeatherCell component = UnityEngine.Object.Instantiate(weatherCellPrefab, _content).GetComponent<MysekaiWeatherCell>();
				if (weatherCell == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (component is not null)
				{
					object obj = component;
					if (((!weatherCell.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				weatherCell[(nint)num] = component;
				MysekaiWeatherCell[] weatherCell2 = _weatherCell;
				if ((uint)num >= (uint)weatherCell2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiPhenomenaSchedule> phenomenaScheduleList = _phenomenaScheduleList;
				if (phenomenaScheduleList == null)
				{
					throw new global::System.NullReferenceException();
				}
				MysekaiWeatherCell mysekaiWeatherCell = weatherCell2[(nint)num];
				mysekaiWeatherCell.SetWeatherIcon(phenomenaScheduleList[index]);
				mysekaiWeatherCell.SetIconName();
				if (!flag)
				{
					break;
				}
				num = 1L;
				index = 1;
				flag = false;
			}
		}

		public MysekaiWeatherCell[] GetWeatherCell()
		{
			return _weatherCell;
		}
	}
}
