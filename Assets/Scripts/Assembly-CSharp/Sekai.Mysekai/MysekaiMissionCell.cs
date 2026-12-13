using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionCell : global::Sekai.MissionCellBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage completeLabelTexture;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _otherLabel;

		public MysekaiMissionViewData Data { get; private set; }

		public void Setup(MysekaiMissionViewData viewData)
		{
			Data = viewData;
			global::CP.GameObjectUtility.DestroyInTransform(RewardThumbnailRoot.transform);
			MysekaiMissionViewData mysekaiMissionViewData = Data;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData> rewards = mysekaiMissionViewData.Rewards;
			if (rewards != null && rewards.Count >= 1)
			{
				global::Sekai.UIPartsThumbnail uIPartsThumbnail = MysekaiMissionUtility.CreateMissionRewardTopThumbnail(rewards[0], RewardThumbnailRoot);
				mysekaiMissionViewData = Data;
			}
			SetProgress(mysekaiMissionViewData.CurrentProgress, mysekaiMissionViewData.MaxProgress);
			SetMissionContent(Data.MasterNormalMission.sentence);
			SetCompleteLabel(Data.IsComplete);
			_otherLabel.SetActive(value: false);
		}

		public void SetupCompleteLabelTexture(global::UnityEngine.Texture texture)
		{
			completeLabelTexture.texture = texture;
			completeLabelTexture.gameObject.SetActive(value: true);
		}

		public void SetupOtherCount(int rewardCount)
		{
			global::Sekai.UI.CustomTextMesh otherLabel = _otherLabel;
			bool active;
			if (rewardCount < 2)
			{
				active = false;
			}
			else
			{
				otherLabel.SetText(string.Format(global::Sekai.WordingManager.Get("WORD_OTHER_KIND_COUNT"), (rewardCount + -1).ToString()));
				otherLabel = _otherLabel;
				active = true;
			}
			otherLabel.SetActive(active);
		}
	}
}
