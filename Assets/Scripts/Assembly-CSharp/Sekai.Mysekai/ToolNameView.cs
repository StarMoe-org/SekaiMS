using System.Threading;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ToolNameView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _toolName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _toolNameFrame;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _toolNameMask;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee _toolNameMarquee;

		private const float TOOL_NAME_HEIGHT = 50f;

		private const float TOOL_NAME_SHOW_TIME = 1f;

		private const float TOOL_NAME_FADE_TIME = 0.2f;

		private const float TOOL_NAME_MAX_WIDTH = 446f;

		private global::System.Threading.CancellationTokenSource _toolNameCancelTokenSource;

		private global::DG.Tweening.Sequence _toolNameShowSequence;

		private global::DG.Tweening.Sequence _toolNameHideSequence;

		public void UpdateToolName(global::Sekai.ApiData.MasterMysekaiTool masterTool, bool isHide = false)
		{
			if (isHide)
			{
				ShowAndHideToolNameAnimation();
			}
			else
			{
				ShowAnimation();
			}
			UpdateToolNameFrame(masterTool.name);
		}

		public void HideAnimation(float fadeTime = 0f)
		{
			_toolNameShowSequence?.Kill();
			_toolNameHideSequence?.Kill();
			_toolNameHideSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(_toolNameHideSequence, _toolName.DOFade(0f, fadeTime).SetEase(global::DG.Tweening.Ease.OutCubic));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_toolNameHideSequence, _toolNameFrame.DOFade(0f, fadeTime).SetEase(global::DG.Tweening.Ease.OutCubic));
			_toolNameHideSequence.Play();
		}

		private void ShowAndHideToolNameAnimation()
		{
			_toolNameMarquee.Init();
			_toolNameHideSequence?.Kill();
			_toolNameShowSequence?.Kill();
			_toolNameShowSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(_toolNameShowSequence, _toolName.DOFade(0f, 0.2f));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_toolNameShowSequence, _toolNameFrame.DOFade(0f, 0.2f));
			global::DG.Tweening.Sequence sequence3 = _toolNameShowSequence.AppendInterval(1f);
			_toolNameShowSequence.AppendCallback(() =>
			{
				HideAnimation();
			});
		}

		public void ShowAnimation()
		{
			_toolNameMarquee.Init();
			_toolNameHideSequence?.Kill();
			_toolNameShowSequence?.Kill();
			_toolNameShowSequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(_toolNameShowSequence, _toolName.DOFade(1f, 0f));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_toolNameShowSequence, _toolNameFrame.DOFade(0.4f, 0f));
			_toolNameShowSequence.Play();
		}

		private void UpdateToolNameFrame(string toolName)
		{
			_toolName.SetText(toolName);
			float preferredWidth = _toolName.preferredWidth;
			global::UnityEngine.Transform transform = base.transform;
			global::Sekai.UI.UIPartsMarquee toolNameMarquee;
			if (preferredWidth < 446f)
			{
				(transform as global::UnityEngine.RectTransform).sizeDelta = new global::UnityEngine.Vector2
				{
					x = preferredWidth,
					y = 50f
				};
				_toolNameMarquee.EnableMarquee = false;
				toolNameMarquee = _toolNameMarquee;
				toolNameMarquee.SetUnconditionalMarquee(flag: false);
			}
			else
			{
				(transform as global::UnityEngine.RectTransform).sizeDelta = new global::UnityEngine.Vector2
				{
					x = 446f,
					y = 50f
				};
				_toolNameMarquee.EnableMarquee = true;
				toolNameMarquee = _toolNameMarquee;
				toolNameMarquee.SetUnconditionalMarquee(flag: true);
			}
			toolNameMarquee.Init();
		}

		private void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _toolNameCancelTokenSource);
		}
	}
}
