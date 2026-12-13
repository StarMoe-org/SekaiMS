using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionListDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _missionListView;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData> _missionViewList;

		public void Setup(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData> missionViewList)
		{
			_missionViewList = missionViewList;
			_missionListView.OnCreateCell = OnCreateCell;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData> missionViewList2 = _missionViewList;
			_missionListView.CreateViewItem(missionViewList2.Count);
			SetupFirstView();
		}

		private void SetupFirstView()
		{
			bool flag = MysekaiMissionUtility.IsAllCompleted();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionListViewData> missionViewList = _missionViewList;
			int num;
			if (flag)
			{
				num = missionViewList.Count + -1;
			}
			else
			{
				num = 0;
				while (true)
				{
					if (num < missionViewList.Count)
					{
						if (missionViewList[num].MasterMissionSheet.id == MysekaiMissionUtility.GetCurrentMissionSheetId())
						{
							break;
						}
						missionViewList = _missionViewList;
						num++;
						continue;
					}
					num = 0;
					break;
				}
			}
			_missionListView.SetContentFirstIndex(num);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			MysekaiMissionSheetCell mysekaiMissionSheetCell = ((item is not null) ? (item as MysekaiMissionSheetCell) : null);
			if (!(mysekaiMissionSheetCell == null))
			{
				mysekaiMissionSheetCell.Setup(_missionViewList[index]);
			}
		}
	}
}
