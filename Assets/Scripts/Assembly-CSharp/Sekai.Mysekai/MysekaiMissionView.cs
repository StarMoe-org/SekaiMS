using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionView : global::UnityEngine.MonoBehaviour, global::Sekai.UI.IMissionView
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private MysekaiMissionCell _completeCell;

		private MysekaiMissionViewData _completeRewardMissionData;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData> _missionList;

		private global::System.Action<global::Sekai.Mysekai.MysekaiMissionViewData, bool> _onClickCell;

		private int _missionSheetId;

		public bool HasMission => !_missionList.IsNullOrEmpty();

		public int MissionSheetId => _missionSheetId;

		public MysekaiMissionViewData ParentMission => _completeRewardMissionData;

		public void Initialize(int missionSheetId, global::System.Action<global::Sekai.Mysekai.MysekaiMissionViewData, bool> onClickCell)
		{
			_missionSheetId = missionSheetId;
			_onClickCell = onClickCell;
			_listView.OnCreateCell = OnSetupCell;
			_listView.OnInstantiate = OnInstantiateCell;
			_completeCell.OnClick = OnClickMissionCell;
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/mysekai_mission");
			if (assetBundleLoader != null)
			{
				_completeCell.SetupCompleteLabelTexture(assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>("icon_complete_mission"));
			}
		}

		private void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			MysekaiMissionCell mysekaiMissionCell = ((item is not null) ? (item as MysekaiMissionCell) : null);
			if (!(mysekaiMissionCell == null))
			{
				mysekaiMissionCell.Setup(_missionList[index]);
			}
		}

		private void OnInstantiateCell(global::Sekai.UI.ListViewItem item)
		{
			MysekaiMissionCell mysekaiMissionCell = ((item is not null) ? (item as MysekaiMissionCell) : null);
			if (!(mysekaiMissionCell == null))
			{
				mysekaiMissionCell.OnClick = OnClickMissionCell;
			}
		}

		private void OnClickMissionCell(global::Sekai.MissionCellBase cellBase)
		{
			MysekaiMissionCell mysekaiMissionCell = ((cellBase is not null) ? (cellBase as MysekaiMissionCell) : null);
			if (!(mysekaiMissionCell == null))
			{
				MysekaiMissionViewData data = mysekaiMissionCell.Data;
				if (data.MasterNormalMission.NormalMissionType == global::Sekai.MysekaiNormalMissionType.complete_sheet)
				{
					_onClickCell?.Invoke(data, data.IsComplete);
					return;
				}
				global::Sekai.ApiData.UserMysekaiNormalMission userMissionStatusData = data.UserMissionStatusData;
				bool arg = userMissionStatusData != null && userMissionStatusData.MissionStatus == global::Sekai.MysekaiMissionStatus.achieved;
				_onClickCell?.Invoke(data, arg);
			}
		}

		public void Refresh()
		{
			_completeCell.Setup(_completeRewardMissionData);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData> list = MysekaiMissionUtility.ConvertRewardDataToDetailData(_completeRewardMissionData.Rewards);
			_completeCell.SetupOtherCount(list.Count);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData> missionList = _missionList;
			_listView.CreateViewItem(missionList.Count);
			_listView.SetContentFirstIndex(0);
		}

		public void CreateMissionList()
		{
			_completeRewardMissionData = MysekaiMissionUtility.CreateViewData(MysekaiMissionUtility.GetParentMission(_missionSheetId));
			int childMissionProgressCount = MysekaiMissionUtility.GetChildMissionProgressCount(_missionSheetId);
			MysekaiMissionViewData completeRewardMissionData = _completeRewardMissionData;
			int maxProgress = completeRewardMissionData.MaxProgress;
			completeRewardMissionData.UpdateProgress(childMissionProgressCount);
			if (MysekaiTutorialManager.IsTutorial)
			{
				_completeRewardMissionData.ForceComplete(isComplete: false);
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission> childMissions = MysekaiMissionUtility.GetChildMissions(_missionSheetId);
			_missionList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData>();
			foreach (global::Sekai.ApiData.MasterMysekaiNormalMission item in childMissions)
			{
				MysekaiMissionViewData mysekaiMissionViewData = MysekaiMissionUtility.CreateViewData(item);
				if (mysekaiMissionViewData.UserMissionStatusData.MissionStatus != global::Sekai.MysekaiMissionStatus.received)
				{
					_missionList.Add(mysekaiMissionViewData);
				}
			}
		}

		public void UpdateMissionSheetId(int missionSheetId)
		{
			_missionSheetId = missionSheetId;
		}

		public global::System.Collections.Generic.List<int> GetReceivableMissionAll(ref global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> receiveItemList)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> list = receiveItemList;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData>.Enumerator enumerator;
			if (!MysekaiTutorialManager.IsTutorial)
			{
				MysekaiMissionViewData completeRewardMissionData = _completeRewardMissionData;
				if (completeRewardMissionData.UserMissionStatusData.MissionStatus != global::Sekai.MysekaiMissionStatus.achieved)
				{
					enumerator = _missionList.GetEnumerator();
				}
				else
				{
					list2.Add(completeRewardMissionData.MasterNormalMission.id);
					enumerator = _missionList.GetEnumerator();
				}
			}
			else
			{
				enumerator = _missionList.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					MysekaiMissionViewData current = enumerator.Current;
					if (current.UserMissionStatusData.MissionStatus == global::Sekai.MysekaiMissionStatus.achieved)
					{
						list2.Add(current.MasterNormalMission.id);
					}
				}
				return list2;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/mysekai_mission", unloadLoadedAssets: true);
		}
	}
}
