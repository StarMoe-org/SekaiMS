using CP;
using DG.Tweening;
using Sekai.Mysekai;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiHarvestSummary : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _bgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _rankExpText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _eventPointText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _eventBadgeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _eventBadgeLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _animationCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _eventPointContent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _eventBadgeContent;

		private global::UnityEngine.Vector3 _hidePosition = new global::UnityEngine.Vector3
		{
			y = 400f
		};

		private global::DG.Tweening.Sequence _animationSeq;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
			Initialize();
		}

		private void Initialize()
		{
			_animationCanvasGroup.alpha = 0f;
			global::UnityEngine.RectTransform rectTransform = (global::UnityEngine.RectTransform)_animationCanvasGroup.transform;
			float x = _hidePosition.x;
			float y = _hidePosition.y;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		protected override void OnInitComponent()
		{
		}

		public void Play(int rankExpCount, int eventId, int eventPointCount, int badgeCount)
		{
			_rankExpText.text = ((int)rankExpCount).ToString();
			SetupEventPoint(eventPointCount);
			SetupEventBadge(eventId, badgeCount);
			Initialize();
			global::UnityEngine.Transform transform = _animationCanvasGroup.transform;
			global::UnityEngine.RectTransform target = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			_animationSeq?.Kill();
			_animationSeq = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = _animationSeq.Append(target.DOAnchorPosY(0f, 0.75f).SetEase(global::DG.Tweening.Ease.OutCubic));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_animationSeq, _animationCanvasGroup.DOFade(1f, 0.75f));
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.TweenSettingsExtensions.Join(_animationSeq, _bgImage.DOFade(1f, 0.375f));
			global::DG.Tweening.Sequence sequence4 = _animationSeq.AppendInterval(1f);
			global::DG.Tweening.Sequence sequence5 = global::DG.Tweening.TweenSettingsExtensions.Append(_animationSeq, target.DOAnchorPosY(_hidePosition.y, 0.75f).SetEase(global::DG.Tweening.Ease.OutCubic));
			global::DG.Tweening.Sequence sequence6 = global::DG.Tweening.TweenSettingsExtensions.Join(_animationSeq, _animationCanvasGroup.DOFade(0f, 0.1875f));
			global::DG.Tweening.Sequence sequence7 = global::DG.Tweening.TweenSettingsExtensions.Join(_animationSeq, _bgImage.DOFade(0f, 0.375f));
			global::DG.Tweening.Sequence sequence8 = _animationSeq.OnComplete(() =>
			{
				ScreenManager.Instance.RemoveScreen(screenData.ScreenType);
			});
			global::DG.Tweening.Sequence sequence9 = _animationSeq.Play();
		}

		private void SetupEventBadge(int eventId, int badge)
		{
			bool flag = global::Sekai.Mysekai.HarvestUserDataManager.Instance.WasHarvestInBreakTime();
			global::UnityEngine.GameObject eventBadgeContent = _eventBadgeContent;
			if (flag && badge <= 0)
			{
				eventBadgeContent.SetActive(value: true);
				_eventBadgeText.text = WordingManager.Get("WORD_DASH_SYMBOL");
				MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
				(MasterEventItem, int?) masterEventItem = global::Sekai.Utility.EventItemUtility.GetMasterEventItem(masterEvent);
				if (masterEventItem.Item1 != null)
				{
					EventUtility.GetIconTextureLoader(masterEvent, _eventBadgeLoader, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.S, masterEventItem.Item2);
				}
			}
			else if (badge > 0)
			{
				eventBadgeContent.SetActive(value: true);
				_eventBadgeText.text = ((int)badge).ToString();
				MasterEvent masterEvent2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
				(MasterEventItem, int?) masterEventItem2 = global::Sekai.Utility.EventItemUtility.GetMasterEventItem(masterEvent2);
				if (masterEventItem2.Item1 != null)
				{
					EventUtility.GetIconTextureLoader(masterEvent2, _eventBadgeLoader, EventUtility.EventIconType.Badge, EventUtility.EventIconSize.S, masterEventItem2.Item2);
				}
			}
			else
			{
				eventBadgeContent.SetActive(value: false);
			}
		}

		private void SetupEventPoint(int point)
		{
			bool flag = global::Sekai.Mysekai.HarvestUserDataManager.Instance.WasHarvestInBreakTime();
			global::UnityEngine.GameObject eventPointContent = _eventPointContent;
			if (flag && point <= 0)
			{
				eventPointContent.SetActive(value: true);
				_eventPointText.text = "ー";
			}
			else if (point > 0)
			{
				eventPointContent.SetActive(value: true);
				_eventPointText.text = ((int)point).ToString();
			}
			else
			{
				eventPointContent.SetActive(value: false);
			}
		}

		protected override void OnScreenStart()
		{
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
	}
}
