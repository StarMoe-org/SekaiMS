using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class MysekaiMissionDetailDialog : global::Sekai.Common2ButtonDialog
	{
		private const int PROGRESS_BASE_CONENT_ELEMENT_HEIGHT = 480;

		private const int INFORMATION_BASE_CONENT_ELEMENT_HEIGHT = 390;

		private const int PROGRESS_LIST_VIEW_TOP = -240;

		private const int INFORMATION_LIST_VIEW_TOP = -150;

		private const int REWARD_HEIGHT = 176;

		private const int LABEL_MARGIN_WIDTH = 32;

		private const int REWARD_VIEW_MAX = 3;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _rewardListView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGauge _progresGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _progressText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _missionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _infoMissionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonOK;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _buttonOKText;

		private global::System.Action _transitionMethod;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutElement _contentElement;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _progressContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _infomationContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rewardLabelBg;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _rewardLabelText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _missionClearObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _listViewRectTransform;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData> _rewards;

		public MysekaiMissionViewData ViewData { get; private set; }

		public void SetupProgress(MysekaiMissionViewData viewData)
		{
			ViewData = viewData;
			_progressContent.SetActive(value: true);
			_infomationContent.SetActive(value: false);
			_rewards = MysekaiMissionUtility.ConvertRewardDataToDetailData(ViewData.Rewards);
			MysekaiMissionViewData mysekaiMissionViewData = ViewData;
			int currentProgress = mysekaiMissionViewData.CurrentProgress;
			int maxProgress = mysekaiMissionViewData.MaxProgress;
			_progresGauge.Setup((currentProgress >= 0) ? ((currentProgress <= maxProgress) ? currentProgress : maxProgress) : 0, maxProgress);
			_progressText.SetText($"{((currentProgress >= 0) ? ((currentProgress <= maxProgress) ? currentProgress : maxProgress) : 0)}/{maxProgress}");
			global::Sekai.ApiData.MasterMysekaiNormalMission masterNormalMission = ViewData.MasterNormalMission;
			_missionText.SetText(masterNormalMission.sentence);
			_rewardLabelText.text = global::Sekai.WordingManager.Get("WORD_REWARD");
			global::Sekai.UI.CustomTextMesh rewardLabelText = _rewardLabelText;
			global::UnityEngine.RectTransform rewardLabelBg = _rewardLabelBg;
			float preferredWidth = rewardLabelText.preferredWidth;
			global::UnityEngine.Vector2 sizeDelta = _rewardLabelText.rectTransform.sizeDelta;
			rewardLabelBg.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth + 32f,
				y = sizeDelta.y
			};
			SetupContentElement(480, _rewards.Count).Forget();
			_rewardListView.OnCreateCell = OnSetupCell;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData> rewards = _rewards;
			_rewardListView.CreateViewItem(rewards.Count);
			global::UnityEngine.RectTransform listViewRectTransform = _listViewRectTransform;
			global::UnityEngine.Vector2 offsetMax = listViewRectTransform.offsetMax;
			listViewRectTransform.offsetMax = new global::UnityEngine.Vector2
			{
				x = offsetMax.x,
				y = -240f
			};
			_transitionMethod = null;
			_buttonOK.gameObject.SetActive(_transitionMethod != null);
		}

		public void SetupInformation(MysekaiMissionViewData viewData, global::Sekai.ApiData.MasterMysekaiNormalMissionSheet sheet)
		{
			ViewData = viewData;
			_progressContent.SetActive(value: false);
			_infomationContent.SetActive(value: true);
			_rewards = MysekaiMissionUtility.ConvertRewardDataToDetailData(ViewData.Rewards);
			global::Sekai.ApiData.MasterMysekaiNormalMission masterNormalMission = ViewData.MasterNormalMission;
			_infoMissionText.SetText(masterNormalMission.sentence);
			_rewardLabelText.text = global::Sekai.WordingManager.Get("WORD_COMPLETE_REWARD");
			global::Sekai.UI.CustomTextMesh rewardLabelText = _rewardLabelText;
			global::UnityEngine.RectTransform rewardLabelBg = _rewardLabelBg;
			float preferredWidth = rewardLabelText.preferredWidth;
			global::UnityEngine.Vector2 sizeDelta = _rewardLabelText.rectTransform.sizeDelta;
			rewardLabelBg.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth + 32f,
				y = sizeDelta.y
			};
			_missionClearObj.SetActive(viewData.IsComplete);
			SetupContentElement(390, _rewards.Count).Forget();
			_rewardListView.OnCreateCell = OnSetupCell;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardDetailData> rewards = _rewards;
			_rewardListView.CreateViewItem(rewards.Count);
			global::UnityEngine.RectTransform listViewRectTransform = _listViewRectTransform;
			global::UnityEngine.Vector2 offsetMax = listViewRectTransform.offsetMax;
			listViewRectTransform.offsetMax = new global::UnityEngine.Vector2
			{
				x = offsetMax.x,
				y = -150f
			};
			_buttonOK.gameObject.SetActive(value: false);
		}

		private void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			MysekaiMissionRewardCell mysekaiMissionRewardCell = ((item is not null) ? (item as MysekaiMissionRewardCell) : null);
			if (!(mysekaiMissionRewardCell == null))
			{
				mysekaiMissionRewardCell.Setup(_rewards[index]);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupContentElement(int baseHeight, int rewardCount)
		{
			_contentElement.preferredHeight = baseHeight + ((rewardCount >= 3) ? 3 : rewardCount) * 176 + -176;
			_rewardListView.SetContentFirstIndex(0);
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			global::Sekai.UI.CustomScrollRect scrollRect = _rewardListView.ScrollRect;
			scrollRect.enabled = rewardCount > 3;
			_rewardListView.ScrollRect.verticalScrollbar.gameObject.SetActive(rewardCount > 3);
		}

		public void SetupTransition()
		{
			_transitionMethod = null;
		}

		private void DoNextScreen(global::Sekai.MenuScreenType type)
		{
			global::Sekai.ScreenManager.Instance.PushUIScreen(type);
		}

		protected override void OnClickOK()
		{
			_transitionMethod?.Invoke();
			Close();
		}
	}
}
