using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MyRoomSiteSelector : global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase
	{
		private static readonly int None = global::UnityEngine.Animator.StringToHash("none");

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiActionInternalButton _goFirstFloorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiActionInternalButton _goSecondFloorButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiActionInternalButton _goThirdFloorButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _showSelectorAnimator;

		[global::UnityEngine.SerializeField]
		private float _fadeTime = 0.2f;

		public override void Setup(global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> onShowButtonStack, global::System.Action onAction, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			RemoveAllAndAddListener(onAction);
			_goFirstFloorButton.RemoveAllAndAddListener(() =>
			{
				ChangeSite(global::Sekai.MysekaiSiteType.first_floor);
			});
			_goSecondFloorButton.RemoveAllAndAddListener(() =>
			{
				ChangeSite(global::Sekai.MysekaiSiteType.second_floor);
			});
			_goThirdFloorButton.RemoveAllAndAddListener(() =>
			{
				ChangeSite(global::Sekai.MysekaiSiteType.third_floor);
			});
			HideAll();
		}

		public override void ChangeEnableView(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerActionButtonType> disableActionButtonTypes = null)
		{
			base.ChangeEnableView(disableActionButtonTypes);
			bool buttonEnable = GetButtonEnable();
			_goFirstFloorButton.enabled = buttonEnable;
			_goSecondFloorButton.enabled = buttonEnable;
			_goThirdFloorButton.enabled = buttonEnable;
		}

		public override void ShowObject(bool flag)
		{
			if (flag)
			{
				SetShowAction();
			}
			else
			{
				HideAll();
			}
		}

		public void HideAll()
		{
			_showSelectorAnimator.SetTrigger(None);
			_button.gameObject.SetActive(value: false);
			if (_goFirstFloorButton.isActiveAndEnabled)
			{
				_goFirstFloorButton.gameObject.SetActive(value: false);
				_goFirstFloorButton.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
			if (_goSecondFloorButton.isActiveAndEnabled)
			{
				_goSecondFloorButton.gameObject.SetActive(value: false);
				_goSecondFloorButton.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
			if (_goThirdFloorButton.isActiveAndEnabled)
			{
				_goThirdFloorButton.gameObject.SetActive(value: false);
				_goThirdFloorButton.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
		}

		private void SetShowAction()
		{
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			InitializeShowAction();
			_button.gameObject.SetActive(value: true);
			global::DG.Tweening.Tweener tweener = _button.image.DOFade(1f, _fadeTime);
			SetActiveSmallButton();
			_showSelectorAnimator.SetTrigger(currentSiteType.ToString());
		}

		private void SetActiveSmallButton()
		{
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			global::Sekai.Mysekai.ActionButton.MysekaiActionInternalButton goFirstFloorButton = _goFirstFloorButton;
			global::Sekai.MysekaiSiteType currentSiteType = instance.CurrentSiteType;
			goFirstFloorButton.gameObject.SetActive(currentSiteType != global::Sekai.MysekaiSiteType.first_floor && MysekaiUtility.IsReleasedSiteType(global::Sekai.MysekaiSiteType.first_floor));
			_goSecondFloorButton.gameObject.SetActive(currentSiteType != global::Sekai.MysekaiSiteType.second_floor && MysekaiUtility.IsReleasedSiteType(global::Sekai.MysekaiSiteType.second_floor));
			_goThirdFloorButton.gameObject.SetActive(currentSiteType != global::Sekai.MysekaiSiteType.third_floor && MysekaiUtility.IsReleasedSiteType(global::Sekai.MysekaiSiteType.third_floor));
		}

		private void InitializeShowAction()
		{
			_button.image.SetOpacity(0f);
			global::UnityEngine.Vector3 localPosition = _button.transform.localPosition;
			_goFirstFloorButton.transform.localPosition = localPosition;
			_goSecondFloorButton.transform.localPosition = localPosition;
			_goThirdFloorButton.transform.localPosition = localPosition;
		}

		private static void ChangeSite(global::Sekai.MysekaiSiteType type)
		{
			global::Sekai.Mysekai.Event.ChangeSiteEventData eventData = new global::Sekai.Mysekai.Event.ChangeSiteEventData(type, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSite, eventData);
		}
	}
}
