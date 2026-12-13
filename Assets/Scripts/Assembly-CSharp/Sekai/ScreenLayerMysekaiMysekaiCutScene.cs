using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiMysekaiCutScene : ScreenLayer, global::Sekai.Mysekai.IScreenLayerMysekaiCutScene
	{
		public const float FADE_TIME = 0.5f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _uiLayerCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _fadeImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _skipButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _uiDisableButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _uiEnableButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _screenShotButton;

		[global::UnityEngine.SerializeField]
		private ScreenShotUxGenerator _screenShotUx;

		[global::UnityEngine.SerializeField]
		private TalkWindow _talkWindow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _talkWindowCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _nextButton;

		private Common2ButtonDialog _skipConfirmDialog;

		private global::DG.Tweening.Tweener _uiTweener;

		private bool _isShowAllText = true;

		public global::UnityEngine.GameObject GameObject => gameObject;

		public void ShowLabel(string label)
		{
			_talkWindow.SetLabel(label);
		}

		private void ResetTexts()
		{
			_talkWindow.SetText("");
			_talkWindow.SetLabel("");
		}

		public void ShowUI()
		{
			_skipButton.SetActive(isActive: true);
			_talkWindow.gameObject.SetActive(value: true);
			SetUIActive(active: true);
		}

		public void HideUI()
		{
			_skipButton.SetActive(isActive: false);
			_talkWindow.gameObject.SetActive(value: false);
			SetUIActive(active: false);
		}

		public void ShowText(string text, int showCount)
		{
			_talkWindow.SetText(text.Substring(0, showCount));
		}

		public void ResetText()
		{
			_talkWindow.SetText("");
		}

		public void SetTalkWindowAlpha(float value)
		{
			global::UnityEngine.CanvasGroup talkWindowCanvasGroup = _talkWindowCanvasGroup;
			float alpha;
			if (!(value < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				alpha = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
			}
			else
			{
				alpha = 0f;
			}
			talkWindowCanvasGroup.alpha = alpha;
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeIn(global::System.Threading.CancellationToken cancellationToken, bool forceFadeFrom0Value = false, float duration = 0.5f, global::UnityEngine.Color color = default(global::UnityEngine.Color))
		{
			float r = color.r;
			float g = color.g;
			float b = color.b;
			float num = color.a;
			if (num * num + (b * b + (r * r + g * g)) < 9.9999994E-11f)
			{
				await _fadeImage.DOColor(ColorUtility.BLACK_ALPHA_1, duration).ToAwaiter(cancellationToken);
				return;
			}
			if (forceFadeFrom0Value)
			{
				_fadeImage.Alpha = 0f;
				color.a = 0f;
				num = 0f;
			}
			global::Sekai.UI.CustomImage fadeImage = _fadeImage;
			float g2 = color.g;
			float b2 = color.b;
			float r2 = color.r;
			fadeImage.color = new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = num
			};
			await _fadeImage.DOFade(1f, duration).ToAwaiter(cancellationToken);
		}

		public async global::Cysharp.Threading.Tasks.UniTask FadeOut(global::System.Threading.CancellationToken cancellationToken, bool forceFadeFrom1Value = false, float duration = 0.5f, global::UnityEngine.Color color = default(global::UnityEngine.Color))
		{
			float r = color.r;
			float g = color.g;
			float b = color.b;
			float a = color.a;
			if (a * a + (b * b + (r * r + g * g)) < 9.9999994E-11f)
			{
				color = ColorUtility.BLACK_ALPHA_1;
			}
			if (forceFadeFrom1Value)
			{
				_fadeImage.Alpha = 1f;
				color.a = 1f;
			}
			_fadeImage.color = color;
			await _fadeImage.DOFade(0f, duration).ToAwaiter(cancellationToken);
		}

		public void SetAlpha(float value, global::UnityEngine.Color color = default(global::UnityEngine.Color))
		{
			global::Sekai.UI.CustomImage fadeImage = _fadeImage;
			float a;
			float b2;
			float g2;
			float r2;
			if (!(color.a * color.a + (color.b * color.b + (color.r * color.r + color.g * color.g)) < 9.9999994E-11f))
			{
				float r = color.r;
				float g = color.g;
				float b = color.b;
				a = color.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				r2 = 0f;
				g2 = 0f;
				b2 = 0f;
				a = 1f;
			}
			fadeImage.color = new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			};
			_fadeImage.Alpha = value;
		}

		public bool GetIsShowAllText()
		{
			return _isShowAllText;
		}

		public void SetIsShowAllText(bool show)
		{
			_isShowAllText = show;
		}

		public void SetupSkipEvent(global::System.Action onSkip)
		{
			_skipButton.RemoveAllAndAddListener(() =>
			{
				ShowSkipConfirmDialog(onSkip);
			});
		}

		private void OnNextButtonAction()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.CutSceneNextSituation, new global::Sekai.Mysekai.CutSceneNextSituationEventData());
		}

		public void OnCutSceneEndAsync()
		{
			HideUI();
			if (_skipConfirmDialog != null)
			{
				_skipConfirmDialog.Close();
				_skipConfirmDialog = null;
			}
		}

		private void ShowSkipConfirmDialog(global::System.Action onSkip)
		{
			_skipConfirmDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "MSG_SKIP_SCENE_CONFIRM", "WORD_SKIP", "WORD_CANCEL", () =>
			{
				ScreenLayerMysekaiMysekaiCutScene screenLayerMysekaiMysekaiCutScene = this;
				if (screenLayerMysekaiMysekaiCutScene is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Action action = onSkip;
				if (action != null)
				{
					screenLayerMysekaiMysekaiCutScene.HideUI();
					action();
				}
			}, null);
		}

		private void OnSkip(global::System.Action onSkip)
		{
			if (onSkip != null)
			{
				HideUI();
				onSkip();
			}
		}

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_talkWindowCanvasGroup.alpha = 0f;
			_screenShotButton.RemoveAllAndAddListener(OnClickScreenShotButton);
			_uiDisableButton.RemoveAllAndAddListener(() =>
			{
				SetUIActive(active: false);
			});
			_uiEnableButton.RemoveAllAndAddListener(() =>
			{
				SetUIActive(active: true);
			});
			_nextButton.RemoveAllAndAddListener(OnNextButtonAction);
		}

		protected override void OnScreenStart()
		{
			base.OnScreenStart();
			ResetTexts();
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private void SetUIActive(bool active)
		{
			int num = global::DG.Tweening.DOTween.Kill(_uiTweener);
			_uiTweener = global::DG.Tweening.DOTween.To(() => _uiLayerCanvasGroup.alpha, (float value) =>
			{
				_uiLayerCanvasGroup.alpha = value;
			}, (!active) ? 0f : 1f, 0.2f);
			_uiEnableButton.SetActive(!active);
		}

		private void OnClickScreenShotButton()
		{
			global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
			if (viewCamera == null)
			{
				global::CP.LogUtility.LogError("fieldViewCameraが存在しません");
			}
			else
			{
				MysekaiScreenShotUtility.OnClickScreenShotButton(viewCamera, _screenShotUx, this.GetCancellationTokenOnDestroy());
			}
		}

		private void OnDestroy()
		{
			global::DG.Tweening.DOTween.Kill(_uiTweener);
		}
	}
}
