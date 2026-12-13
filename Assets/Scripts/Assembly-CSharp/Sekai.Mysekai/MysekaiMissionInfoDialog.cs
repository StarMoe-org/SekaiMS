using System.Collections.Generic;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionInfoDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _missionListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _sheetTitleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _completeMissionImageRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _completeMissionText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _getObject;

		public MysekaiMissionListViewData ViewData { get; private set; }

		public void Setup(MysekaiMissionListViewData viewData)
		{
			ViewData = viewData;
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterMissionSheet = ViewData.MasterMissionSheet;
			_sheetTitleText.text = masterMissionSheet.name;
			global::Sekai.ApiData.MasterMysekaiNormalMission masterNormalMission = ViewData.CompleteMissionData.MasterNormalMission;
			_completeMissionText.SetText(masterNormalMission.sentence);
			MysekaiMissionListViewData mysekaiMissionListViewData = ViewData;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData> rewards = mysekaiMissionListViewData.CompleteMissionData.Rewards;
			if (rewards.Count >= 1)
			{
				global::Sekai.UIPartsThumbnail uIPartsThumbnail = MysekaiMissionUtility.CreateMissionRewardTopThumbnail(rewards[0], _completeMissionImageRoot);
				mysekaiMissionListViewData = ViewData;
			}
			global::Sekai.ApiData.UserMysekaiNormalMission userMissionStatusData = mysekaiMissionListViewData.CompleteMissionData.UserMissionStatusData;
			_getObject.SetActive(userMissionStatusData.MissionStatus == global::Sekai.MysekaiMissionStatus.received);
			_missionListView.OnCreateCell = OnSetupCell;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData> missionDataList = ViewData.MissionDataList;
			_missionListView.CreateViewItem(missionDataList.Count);
		}

		private void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			MysekaiMissionCell mysekaiMissionCell = ((item is not null) ? (item as MysekaiMissionCell) : null);
			if (!(mysekaiMissionCell == null))
			{
				mysekaiMissionCell.Setup(ViewData.MissionDataList[index]);
			}
		}
	}
}
