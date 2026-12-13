using System;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionHomePanel : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGauge _progresGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _progressText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _missionText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _effectRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _childMissionClearObject;

		private global::UnityEngine.GameObject _clearObject;

		private global::UnityEngine.GameObject _clearEffect;

		private MysekaiMissionViewData _viewdata;

		public global::Sekai.UI.CustomButton Button => _button;

		private void LoadClearEffect()
		{
			if (_clearEffect != null)
			{
				return;
			}
			try
			{
				_clearEffect = global::CP.GameObjectUtility.Instantiate(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui_anim/fx_mysekai_mission_clear").LoadResource<global::UnityEngine.GameObject>("fx_mysekai_mission_clear"), _effectRoot);
				_clearObject = _clearEffect.transform.Find("ClearCheck").gameObject;
				_clearEffect.SetActive(value: false);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void UpdateContent(MysekaiMissionViewData viewdata, bool childMissionReceiveAvailable)
		{
			if (_clearEffect == null)
			{
				LoadClearEffect();
			}
			_viewdata = viewdata;
			MysekaiMissionViewData viewdata2 = _viewdata;
			int currentProgress = viewdata2.CurrentProgress;
			int maxProgress = viewdata2.MaxProgress;
			_progresGauge.Setup((currentProgress >= 0) ? ((currentProgress <= maxProgress) ? currentProgress : maxProgress) : 0, maxProgress);
			_progressText.SetText($"{((currentProgress >= 0) ? ((currentProgress <= maxProgress) ? currentProgress : maxProgress) : 0)}/{maxProgress}");
			global::Sekai.ApiData.MasterMysekaiNormalMission masterNormalMission = _viewdata.MasterNormalMission;
			_missionText.SetText(masterNormalMission.sentence);
			if (!MysekaiTutorialManager.IsTutorial && _clearObject != null)
			{
				if (!_clearObject.activeSelf && _viewdata.IsComplete)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_notice_mission_complete");
				}
				MysekaiMissionViewData viewdata3 = _viewdata;
				_clearObject.SetActive(viewdata3.IsComplete);
			}
			if (_clearEffect != null)
			{
				MysekaiMissionViewData viewdata4 = _viewdata;
				_clearEffect.SetActive(viewdata4.IsComplete);
			}
			_childMissionClearObject.SetActive(childMissionReceiveAvailable && !_clearObject.activeSelf);
		}
	}
}
