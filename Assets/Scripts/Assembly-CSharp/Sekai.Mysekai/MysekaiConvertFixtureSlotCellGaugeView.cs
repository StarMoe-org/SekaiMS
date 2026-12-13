using System;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFixtureSlotCellGaugeView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string FX_WAIT_PREFAB_NAME = "fx_mysekai_convert_furniture_wait";

		private const string FX_KIRA_PREFAB_NAME = "fx_mysekai_convert_furniture_kira";

		private const string FX_PROGRESS_HIGHLIGHT_PREFAB_NAME = "fx_mysekai_convert_furniture_highlight_light";

		private const string FX_COMPLETE_HIGHLIGHT_PREFAB_NAME = "fx_mysekai_convert_furniture_highlight";

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFixtureSlotView _slotView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _emptySlotButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _progressText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _lockedContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _readyContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _settingContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _progressContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _completeContent;

		[global::UnityEngine.SerializeField]
		private UIWaveGaugeAnimation _gaugeAnimation;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _waitEffectRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _progressHighlightEffectRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _completeHighlightEffectRoot;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("設定中アニメーション時間(秒)")]
		private float _settingAnimationSeconds = 0.5f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("受け取りアニメーション時間(秒)")]
		private float _receiveAnimationSeconds = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("受け取りアニメーションカーブ")]
		private global::UnityEngine.AnimationCurve _receiveAnimationCurve = global::UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 1f);

		private global::System.Action _onSelected;

		public void SetupEffect()
		{
			try
			{
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/ui/mysekai_convert_furniture", "fx_mysekai_convert_furniture_wait"), _waitEffectRoot);
				global::UnityEngine.GameObject fxPrefab = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/ui/mysekai_convert_furniture", "fx_mysekai_convert_furniture_kira");
				_gaugeAnimation.SetupEffect(fxPrefab);
				_progressHighlightEffectRoot.DestroyAllChildren();
				global::UnityEngine.GameObject gameObject2 = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/ui/mysekai_convert_furniture", "fx_mysekai_convert_furniture_highlight_light"), _progressHighlightEffectRoot);
				_completeHighlightEffectRoot.DestroyAllChildren();
				global::UnityEngine.GameObject gameObject3 = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/ui/mysekai_convert_furniture", "fx_mysekai_convert_furniture_highlight"), _completeHighlightEffectRoot);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.NullReferenceException)
				{
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		public void Setup(MysekaiConvertFurnitureSlotModel slotModel, global::System.Action onSelected)
		{
			_slotView.Setup(convertItemModel: slotModel.ConvertItemModel, slotId: slotModel.SlotId);
			MysekaiConvertSlotState slotState = slotModel.SlotState;
			if ((uint)slotState <= 3u)
			{
				switch (slotState)
				{
				case MysekaiConvertSlotState.Complete:
					SetupInComplete(slotModel);
					break;
				case MysekaiConvertSlotState.Processing:
					SetupInProcessing(slotModel);
					break;
				case MysekaiConvertSlotState.Ready:
					SetupInReady();
					break;
				default:
					SetupInLocked();
					break;
				}
			}
			_onSelected = onSelected;
		}

		public void Refresh(MysekaiConvertFurnitureSlotModel slotModel)
		{
			switch (slotModel.SlotState)
			{
			case MysekaiConvertSlotState.Processing:
				RefreshInProcessing(slotModel);
				break;
			case MysekaiConvertSlotState.Complete:
				RefreshInComplete(slotModel);
				break;
			}
		}

		private void SetupInLocked()
		{
			_lockedContent.SetActive(value: true);
			_readyContent.SetActive(value: false);
			_settingContent.SetActive(value: false);
			_progressContent.SetActive(value: false);
			_completeContent.SetActive(value: false);
			_progressText.SetActive(value: false);
			_gaugeAnimation.Hide();
			_progressHighlightEffectRoot.gameObject.SetActive(value: false);
			_completeHighlightEffectRoot.gameObject.SetActive(value: false);
			_emptySlotButton.enabled = true;
			_emptySlotButton.RemoveAllAndAddListener(OnSelected);
		}

		private void SetupInReady()
		{
			_lockedContent.SetActive(value: false);
			_readyContent.SetActive(value: true);
			_settingContent.SetActive(value: false);
			_progressContent.SetActive(value: false);
			_completeContent.SetActive(value: false);
			_progressText.SetActive(value: false);
			_gaugeAnimation.Hide();
			_progressHighlightEffectRoot.gameObject.SetActive(value: false);
			_completeHighlightEffectRoot.gameObject.SetActive(value: false);
			_emptySlotButton.enabled = true;
			_emptySlotButton.RemoveAllAndAddListener(OnSelected);
		}

		private void SetupInProcessing(MysekaiConvertFurnitureSlotModel slotModel)
		{
			_lockedContent.SetActive(value: false);
			_readyContent.SetActive(value: false);
			_settingContent.SetActive(value: false);
			_progressContent.SetActive(value: true);
			_completeContent.SetActive(value: false);
			_progressText.SetActive(value: true);
			_progressHighlightEffectRoot.gameObject.SetActive(value: true);
			_completeHighlightEffectRoot.gameObject.SetActive(value: false);
			_emptySlotButton.enabled = false;
			RefreshInProcessing(slotModel);
		}

		private void RefreshInProcessing(MysekaiConvertFurnitureSlotModel slotModel)
		{
			string value = string.Format(global::Sekai.WordingManager.Get("WORD_CONVERT_PROGRESS_FORMAT"), slotModel.CurrentCompletedConvertCount, slotModel.RemainingConvertCount);
			_progressText.SetText(value);
			_gaugeAnimation.Show();
			_gaugeAnimation.SetProgress(slotModel.NormalizedProgressTime);
		}

		private void SetupInComplete(MysekaiConvertFurnitureSlotModel slotModel)
		{
			_lockedContent.SetActive(value: false);
			_readyContent.SetActive(value: false);
			_settingContent.SetActive(value: false);
			_progressContent.SetActive(value: false);
			_completeContent.SetActive(value: true);
			RefreshInComplete(slotModel);
			_progressText.SetActive(value: true);
			_gaugeAnimation.Show();
			_gaugeAnimation.SetProgress(1f);
			_progressHighlightEffectRoot.gameObject.SetActive(value: false);
			_completeHighlightEffectRoot.gameObject.SetActive(value: true);
			_emptySlotButton.enabled = false;
		}

		private void RefreshInComplete(MysekaiConvertFurnitureSlotModel slotModel)
		{
			string value = string.Format(global::Sekai.WordingManager.Get("WORD_CONVERT_PROGRESS_FORMAT"), slotModel.CurrentCompletedConvertCount, slotModel.RemainingConvertCount);
			_progressText.SetText(value);
		}

		private void OnSelected()
		{
			_onSelected?.Invoke();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayConvertStartAsync(MysekaiConvertFurnitureSlotModel slotModel)
		{
			slotModel.SetupSlotState();
			_slotView.Setup(slotModel.SlotId, slotModel.ConvertItemModel);
			_readyContent.SetActive(value: false);
			_settingContent.SetActive(value: true);
			_progressContent.SetActive(value: false);
			_completeContent.SetActive(value: false);
			_gaugeAnimation.Hide();
			_progressHighlightEffectRoot.gameObject.SetActive(value: true);
			_completeHighlightEffectRoot.gameObject.SetActive(value: false);
			string value = string.Format(global::Sekai.WordingManager.Get("WORD_CONVERT_PROGRESS_FORMAT"), slotModel.CurrentCompletedConvertCount, slotModel.RemainingConvertCount);
			_progressText.SetText(value);
			_progressText.SetActive(value: true);
			_emptySlotButton.enabled = false;
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(_settingAnimationSeconds), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			slotModel.SetupSlotState();
			_gaugeAnimation.SetProgress(slotModel.NormalizedProgressTime);
			_gaugeAnimation.Show();
			await _gaugeAnimation.FadeInAsync();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayReceiveAsync(float fromProgress, float toProgress)
		{
			await global::DG.Tweening.DOVirtual.Float(fromProgress, toProgress, _receiveAnimationSeconds, (float x) =>
			{
				_gaugeAnimation.SetProgress(x);
			}).SetEase(_receiveAnimationCurve).ToAwaiter(this.GetCancellationTokenOnDestroy());
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayShortenAsync(float currentProgress)
		{
			await global::DG.Tweening.DOVirtual.Float(currentProgress, 1f, _receiveAnimationSeconds, (float x) =>
			{
				_gaugeAnimation.SetProgress(x);
			}).SetEase(_receiveAnimationCurve).ToAwaiter(this.GetCancellationTokenOnDestroy());
		}

		public void Dispose()
		{
			_onSelected = null;
			_slotView.Dispose();
			_gaugeAnimation.Dispose();
			_waitEffectRoot.DestroyAllChildren();
			_progressHighlightEffectRoot.DestroyAllChildren();
			_completeHighlightEffectRoot.DestroyAllChildren();
		}
	}
}
