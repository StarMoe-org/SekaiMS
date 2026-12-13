using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiHomeSiteEditButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _disableCoverImage;

		public MysekaiCustomButton Button => _button;

		public void Setup(bool isActive, global::System.Action onClick)
		{
			_button.RemoveAllAndAddListener(onClick);
			bool active;
			if (MysekaiTutorialManager.IsTutorial)
			{
				active = MysekaiMenuUIContent.TutorialEnableEdit;
			}
			else
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
				{
					SetActive(isActive);
					SetEnable(!MysekaiGateUtility.IsVisitingCharacterFromGate());
					return;
				}
				active = false;
			}
			SetActive(active);
		}

		private void OnChangedVisitingCharacterFromGateStatus(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is VisitingCharacterFromGateStatusChangedEventData)
			{
				SetEnable((eventDataBase as VisitingCharacterFromGateStatusChangedEventData).StatusChanged == VisitingCharacterFromGateStatusChangedEventData.StatusChangedEnum.End);
			}
		}

		private void SetEnable(bool enable)
		{
			_disableCoverImage.SetActive(!enable);
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		private void OnEnable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.VisitingCharacterFromGateStatusChanged, OnChangedVisitingCharacterFromGateStatus);
		}

		private void OnDisable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.VisitingCharacterFromGateStatusChanged, OnChangedVisitingCharacterFromGateStatus);
		}
	}
}
