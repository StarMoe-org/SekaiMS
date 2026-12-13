using System;
using CP;
using Sekai.Extensions;
using Sekai.Mysekai.Event;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.SiteEdit
{
	public class SiteEditView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _saveButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _removeAllButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _infoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _presetSaveButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _changeLookButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rotateButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _uiDisableButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _uiEnableButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _uiEnableCanvasGroup;

		private global::Sekai.Mysekai.FixtureController _selectedFixtureController;

		private global::System.Action _onRemoveFixtureAll;

		private global::System.Action _onMoveToPreset;

		private global::System.Action _onPushLayoutSave;

		public global::Sekai.UI.CustomButton SaveButton => _saveButton;

		public void Setup(global::System.Action onRemoveFixtureAll, global::System.Action onMoveToPreset, global::System.Action onPushLayoutSave)
		{
			_onRemoveFixtureAll = onRemoveFixtureAll;
			_onMoveToPreset = onMoveToPreset;
			_onPushLayoutSave = onPushLayoutSave;
			_saveButton.RemoveAllAndAddListener(OnPushSaveLayoutButton);
			_removeAllButton.RemoveAllAndAddListener(OnRemoveFixtureAll);
			_infoButton.RemoveAllAndAddListener(OnClickInfoButton);
			_presetSaveButton.RemoveAllAndAddListener(OnClickPresetSave);
			_changeLookButton.RemoveAllAndAddListener(() =>
			{
				LayoutEditAction(global::Sekai.Mysekai.EditActionType.ChangeLookCamera);
			});
			_rotateButton.RemoveAllAndAddListener(OnPushRotateCameraButton);
			_uiDisableButton.RemoveAllAndAddListener(OnClickUIDisableButton);
			_uiEnableButton.RemoveAllAndAddListener(OnClickUIEnableButton);
			_uiEnableButton.SetActive(isActive: false);
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				_removeAllButton.enabled = false;
				_presetSaveButton.enabled = false;
			}
		}

		private void OnRemoveFixtureAll()
		{
			_onRemoveFixtureAll?.Invoke();
		}

		private void LayoutEditAction(global::Sekai.Mysekai.EditActionType type)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.LayoutEdit, new global::Sekai.Mysekai.LayoutEditEventData(type));
		}

		public void SetEnableChangeLookButton(bool enable)
		{
			_changeLookButton.enabled = enable;
		}

		private void OnPushSaveLayoutButton()
		{
			_onPushLayoutSave?.Invoke();
		}

		private void OnPushRotateCameraButton()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.RotateCamera, new global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData());
		}

		private void OnClickInfoButton()
		{
			
		}

		private void OnClickPresetSave()
		{
			_onMoveToPreset?.Invoke();
		}

		private void OnClickUIDisableButton()
		{
			_uiEnableCanvasGroup.ignoreParentGroups = true;
			_uiEnableButton.SetActive(isActive: true);
			global::Sekai.ScreenManager.Instance.FadeRoot(isShow: false, interactable: false, blockRaycasts: false);
		}

		private void OnClickUIEnableButton()
		{
			_uiEnableCanvasGroup.ignoreParentGroups = false;
			_uiEnableButton.SetActive(isActive: false);
			global::Sekai.ScreenManager.Instance.FadeRoot(isShow: true, interactable: true);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			_onRemoveFixtureAll = null;
			_onMoveToPreset = null;
			_onPushLayoutSave = null;
		}
	}
}
