using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionSheetCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _titleBg;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _imageRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _getObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _rewardText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _otherText;

		private MysekaiMissionListViewData _viewData;

		public void Setup(MysekaiMissionListViewData data)
		{
			_viewData = data;
			global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterMissionSheet = data.MasterMissionSheet;
			_titleText.text = masterMissionSheet.name;
			global::UnityEngine.RectTransform rectTransform = _titleBg.rectTransform;
			float preferredWidth = _titleText.preferredWidth;
			global::UnityEngine.Vector2 sizeDelta = _titleBg.rectTransform.sizeDelta;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth + 32f,
				y = sizeDelta.y
			};
			global::Sekai.ApiData.UserMysekaiNormalMission userMissionStatusData = data.CompleteMissionData.UserMissionStatusData;
			_getObject.SetActive(userMissionStatusData.MissionStatus == global::Sekai.MysekaiMissionStatus.received);
			_infoButton.RemoveAllAndAddListener(OnClickInfoButton);
			_otherText.SetActive(value: false);
			global::CP.GameObjectUtility.DestroyInTransform(_imageRoot.transform);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData> list = MysekaiMissionUtility.ConvertRewardDataToDetailData(_viewData.CompleteMissionData.Rewards);
			if (list.Count < 1)
			{
				return;
			}
			MysekaiMissionRewardDetailData mysekaiMissionRewardDetailData = list[0];
			global::Sekai.UIPartsThumbnail uIPartsThumbnail;
			if (mysekaiMissionRewardDetailData.RewardType != MysekaiMissionRewardDetailData.Type.PlayerStatus)
			{
				if (mysekaiMissionRewardDetailData.RewardType != MysekaiMissionRewardDetailData.Type.ResourceBox)
				{
					if (mysekaiMissionRewardDetailData.RewardType == MysekaiMissionRewardDetailData.Type.UserResource)
					{
						uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(transform: _imageRoot.transform, resource: mysekaiMissionRewardDetailData.UserResource);
						_rewardText.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(mysekaiMissionRewardDetailData.UserResource));
					}
					else
					{
						uIPartsThumbnail = null;
					}
				}
				else
				{
					uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(transform: _imageRoot, box: mysekaiMissionRewardDetailData.ResourceBox, thumbnailSize: global::Sekai.UIPartsThumbnail.Size.S);
					_rewardText.SetText(mysekaiMissionRewardDetailData.ResourceBox.name);
				}
			}
			else
			{
				uIPartsThumbnail = MysekaiResourceUtility.CreatePlayerStatusThumbnail(parent: _imageRoot.transform, reward: mysekaiMissionRewardDetailData.PlayerStatus);
				global::Sekai.MysekaiNormalMissionRewardType normalMissionRewardType = mysekaiMissionRewardDetailData.PlayerStatus.NormalMissionRewardType;
				_rewardText.SetText(MysekaiResourceUtility.GetPlayerStatusWord(normalMissionRewardType));
			}
			if (uIPartsThumbnail != null)
			{
				uIPartsThumbnail.Stretch();
			}
			if (list.Count >= 2)
			{
				_otherText.SetText(string.Format(global::Sekai.WordingManager.Get("WORD_OTHER_KIND_COUNT"), (list.Count + -1).ToString()));
				_otherText.SetActive(value: true);
			}
		}

		private void OnClickInfoButton()
		{
			MysekaiMissionDetailDialog mysekaiMissionDetailDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiMissionDetailDialog>(global::Sekai.DialogType.MysekaiMissionDetailDialog, null, null);
			MysekaiMissionListViewData viewData = _viewData;
			mysekaiMissionDetailDialog.SetupInformation(sheet: viewData.MasterMissionSheet, viewData: viewData.CompleteMissionData);
		}
	}
}
