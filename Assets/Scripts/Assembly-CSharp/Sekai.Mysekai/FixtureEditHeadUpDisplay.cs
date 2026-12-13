using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class FixtureEditHeadUpDisplay : HeadUpDisplayBase, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton deleteButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton cancelButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rotateButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton decideButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutGroup _layoutGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter _contentSizeFitter;

		[global::UnityEngine.SerializeField]
		private float _screenOffsetScale = 0.05f;

		private global::UnityEngine.Vector3 _target;

		private global::UnityEngine.Transform _targetTransform;

		private bool _isUpdatePosition;

		private global::System.Action _onRemoveFixture;

		private global::System.Action _onClickEditCancelButton;

		private global::System.Action _onClickDecideButton;

		private bool _canUseDeleteButton = true;

		private bool _canUseRotateButton = true;

		private bool _canUseDecideButton = true;

		private bool _canUseCancelButton = true;

		private FieldCamera _fieldCamera;

		private global::UnityEngine.Vector2 _contentPosision = global::UnityEngine.Vector2.zero;

		public global::Sekai.UI.CustomButton DecideButton => decideButton;

		public void Initialize(FieldCamera fieldCamera, global::System.Action onRemoveFixture, global::System.Action onClickDecideButton, global::System.Action onClickEditCancelButton)
		{
			_fieldCamera = fieldCamera;
			_onRemoveFixture = onRemoveFixture;
			_onClickEditCancelButton = onClickEditCancelButton;
			_onClickDecideButton = onClickDecideButton;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.TutorialSetupEditSelector, OnReceiveTutorialSetupEditSelectorEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateEditActionSelector, OnReceiveEditActionSelectorEventData);
			Setup();
			rotateButton.RemoveAllAndAddListener(() =>
			{
				LayoutEditAction(EditActionType.Rotation);
			});
			decideButton.RemoveAllAndAddListener(OnClickDecideButton);
			cancelButton.RemoveAllAndAddListener(OnClickCancelButton);
			deleteButton.RemoveAllAndAddListener(OnRemoveFixture);
			decideButton.SetActive(isActive: true);
			Hide();
		}

		private void OnRemoveFixture()
		{
			_onRemoveFixture?.Invoke();
		}

		private void OnClickDecideButton()
		{
			_onClickDecideButton?.Invoke();
		}

		private void OnClickCancelButton()
		{
			_onClickEditCancelButton?.Invoke();
		}

		private void LayoutEditAction(EditActionType type)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(type));
		}

		private void OnReceiveEditActionSelectorEventData(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase == null || !(eventDataBase is UpdateEditActionSelectorEventData) || !(eventDataBase is UpdateEditActionSelectorEventData { Target: var target } updateEditActionSelectorEventData))
			{
				return;
			}
			_target = target;
			_targetTransform = updateEditActionSelectorEventData.TargetTransform;
			_isUpdatePosition = updateEditActionSelectorEventData.IsUpdatePosition;
			float offset = updateEditActionSelectorEventData.Offset;
			_offset.y = offset;
			ActiveLayoutGroup();
			if (updateEditActionSelectorEventData.IsShowSelector)
			{
				Show();
				SetVisibleDeleteButton(updateEditActionSelectorEventData.IsShowDeleteButton);
				SetVisibleRotateButton(updateEditActionSelectorEventData.IsShowRotation);
				SetEnableDeleteButton(updateEditActionSelectorEventData.IsEnableDeleteButton);
				SetEnableRotateButton(updateEditActionSelectorEventData.IsEnableRotation);
				SetEnableDecideButton(updateEditActionSelectorEventData.IsEnableDecideButton);
				SetEnableCancelButton(updateEditActionSelectorEventData.IsEnableCancelButton);
				if (_isUpdatePosition)
				{
					UpdatePosition(_target);
				}
			}
			else
			{
				Hide();
				SetVisibleDeleteButton(updateEditActionSelectorEventData.IsShowDeleteButton);
				SetVisibleRotateButton(updateEditActionSelectorEventData.IsShowRotation);
				SetEnableDeleteButton(updateEditActionSelectorEventData.IsEnableDeleteButton);
				SetEnableRotateButton(updateEditActionSelectorEventData.IsEnableRotation);
				SetEnableDecideButton(updateEditActionSelectorEventData.IsEnableDecideButton);
				SetEnableCancelButton(updateEditActionSelectorEventData.IsEnableCancelButton);
				if (_isUpdatePosition)
				{
					UpdatePosition(_target);
				}
			}
			InactiveLayoutGroup();
		}

		private void ActiveLayoutGroup()
		{
			if (_layoutGroup != null)
			{
				_layoutGroup.enabled = true;
			}
			if (_contentSizeFitter != null)
			{
				_contentSizeFitter.enabled = true;
			}
		}

		private void InactiveLayoutGroup()
		{
			global::UnityEngine.RectTransform component = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			global::UnityEngine.Rect rect = component.rect;
			if (_layoutGroup != null)
			{
				_layoutGroup.enabled = false;
			}
			if (_contentSizeFitter != null)
			{
				_contentSizeFitter.enabled = false;
			}
			component.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, rect.width);
		}

		private void OnReceiveTutorialSetupEditSelectorEventData(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is TutorialSetupEditSelectorEventData && eventDataBase is TutorialSetupEditSelectorEventData { CanUseDeleteButton: var canUseDeleteButton } tutorialSetupEditSelectorEventData)
			{
				_canUseDeleteButton = canUseDeleteButton;
				_canUseRotateButton = tutorialSetupEditSelectorEventData.CanUseRotateButton;
				_canUseDecideButton = tutorialSetupEditSelectorEventData.CanUseDecideButton;
				_canUseCancelButton = tutorialSetupEditSelectorEventData.CanUseCancelButton;
			}
		}

		private void Update()
		{
			AdjustCameraPitch();
			if (!(_targetTransform == null) && _isUpdatePosition)
			{
				UpdatePosition(_targetTransform.position);
			}
		}

		public override void UpdatePosition(global::UnityEngine.Vector3 followTargetPosition)
		{
			if (!global::CP.GameObjectUtility.IsNull(fieldCamera) && !global::CP.GameObjectUtility.IsNull(uiCamera))
			{
				global::UnityEngine.Transform parent = GetComponent<global::UnityEngine.RectTransform>().parent;
				global::UnityEngine.Camera camera = fieldCamera;
				float y = _offset.y;
				float z = _offset.z;
				float x = _offset.x;
				global::UnityEngine.Vector3 vector = (_screenPoint = camera.WorldToScreenPoint(new global::UnityEngine.Vector3
				{
					x = followTargetPosition.x + x,
					y = followTargetPosition.y + y,
					z = followTargetPosition.z + z
				}));
				global::UnityEngine.Camera cam = uiCamera;
				if (parent is not null && !(parent is global::UnityEngine.RectTransform))
				{
					throw new global::System.InvalidCastException();
				}
				bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(parent as global::UnityEngine.RectTransform, new global::UnityEngine.Vector2
				{
					x = vector.x,
					y = vector.y
				}, cam, out var localPoint);
				int width = global::UnityEngine.Screen.width;
				int height = global::UnityEngine.Screen.height;
				global::UnityEngine.UI.ContentSizeFitter contentSizeFitter = _contentSizeFitter;
				float screenOffsetScale = _screenOffsetScale;
				global::UnityEngine.Rect rect = (contentSizeFitter.transform as global::UnityEngine.RectTransform).rect;
				_transform.localPosition = new global::UnityEngine.Vector3
				{
					x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits((float)width * 0.5f - rect.width * 0.5f - (float)width * screenOffsetScale) ^ ((global::System.BitConverter.SingleToInt32Bits((float)width * 0.5f - rect.width * 0.5f - (float)width * screenOffsetScale) ^ global::System.BitConverter.SingleToInt32Bits(localPoint.x)) & ~((localPoint.x > (float)width * 0.5f - rect.width * 0.5f - (float)width * screenOffsetScale) ? (-1) : 0)) ^ ((global::System.BitConverter.SingleToInt32Bits((float)width * 0.5f - rect.width * 0.5f - (float)width * screenOffsetScale) ^ ((global::System.BitConverter.SingleToInt32Bits((float)width * 0.5f - rect.width * 0.5f - (float)width * screenOffsetScale) ^ global::System.BitConverter.SingleToInt32Bits(localPoint.x)) & ~((localPoint.x > (float)width * 0.5f - rect.width * 0.5f - (float)width * screenOffsetScale) ? (-1) : 0)) ^ global::System.BitConverter.SingleToInt32Bits((float)width * screenOffsetScale + (rect.width * 0.5f - (float)width * 0.5f))) & (((float)width * screenOffsetScale + (rect.width * 0.5f - (float)width * 0.5f) > localPoint.x) ? (-1) : 0))),
					y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits((float)height * 0.5f - rect.height * 0.5f - (float)height * screenOffsetScale) ^ ((global::System.BitConverter.SingleToInt32Bits((float)height * 0.5f - rect.height * 0.5f - (float)height * screenOffsetScale) ^ global::System.BitConverter.SingleToInt32Bits(localPoint.y)) & ~((localPoint.y > (float)height * 0.5f - rect.height * 0.5f - (float)height * screenOffsetScale) ? (-1) : 0)) ^ ((global::System.BitConverter.SingleToInt32Bits((float)height * 0.5f - rect.height * 0.5f - (float)height * screenOffsetScale) ^ ((global::System.BitConverter.SingleToInt32Bits((float)height * 0.5f - rect.height * 0.5f - (float)height * screenOffsetScale) ^ global::System.BitConverter.SingleToInt32Bits(localPoint.y)) & ~((localPoint.y > (float)height * 0.5f - rect.height * 0.5f - (float)height * screenOffsetScale) ? (-1) : 0)) ^ global::System.BitConverter.SingleToInt32Bits((float)height * screenOffsetScale + (rect.height * 0.5f - (float)height * 0.5f))) & (((float)height * screenOffsetScale + (rect.height * 0.5f - (float)height * 0.5f) > localPoint.y) ? (-1) : 0)))
				};
			}
		}

		private void AdjustCameraPitch()
		{
			if (!(_contentSizeFitter == null) && !(_fieldCamera == null))
			{
				global::UnityEngine.Transform transform = _contentSizeFitter.transform;
				global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
				float x;
				float y;
				if (_fieldCamera.CurrentState == CameraStateType.FloorEdit)
				{
					float pitch = _fieldCamera.Pitch;
					_contentPosision.y = (55f - pitch) * -3f;
					x = _contentPosision.x;
					y = (55f - pitch) * -3f;
				}
				else
				{
					x = global::UnityEngine.Vector2.zero.x;
					y = global::UnityEngine.Vector2.zero.y;
				}
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
			}
		}

		private void SetVisibleHUD(bool visible)
		{
			if (visible)
			{
				Show();
			}
			else
			{
				Hide();
			}
		}

		private void SetVisibleDeleteButton(bool visible)
		{
			deleteButton.SetActive(visible);
			deleteButton.enabled = _canUseDeleteButton;
		}

		private void SetVisibleRotateButton(bool visible)
		{
			rotateButton.SetActive(visible);
			rotateButton.enabled = _canUseRotateButton;
		}

		private void SetEnableDeleteButton(bool enable)
		{
			global::Sekai.UI.CustomButton customButton = deleteButton;
			if (customButton is null)
			{
				throw new global::System.NullReferenceException();
			}
			bool canUseDeleteButton = _canUseDeleteButton;
			customButton.enabled = enable && canUseDeleteButton;
		}

		private void SetEnableRotateButton(bool enable)
		{
			global::Sekai.UI.CustomButton customButton = rotateButton;
			if (customButton is null)
			{
				throw new global::System.NullReferenceException();
			}
			bool canUseRotateButton = _canUseRotateButton;
			customButton.enabled = enable && canUseRotateButton;
		}

		private void SetEnableDecideButton(bool enable)
		{
			global::Sekai.UI.CustomButton customButton = decideButton;
			if (customButton is null)
			{
				throw new global::System.NullReferenceException();
			}
			bool canUseDecideButton = _canUseDecideButton;
			customButton.enabled = enable && canUseDecideButton;
		}

		private void SetEnableCancelButton(bool enable)
		{
			cancelButton.SetActive(enable);
			cancelButton.enabled = _canUseCancelButton;
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateEditActionSelector, OnReceiveEditActionSelectorEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.TutorialSetupEditSelector, OnReceiveTutorialSetupEditSelectorEventData);
			_onRemoveFixture = null;
			_onClickDecideButton = null;
			_onClickEditCancelButton = null;
		}
	}
}
