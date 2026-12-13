using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class TutorialGuide : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform cloneRoot;

		[global::UnityEngine.SerializeField]
		private UIPartsTutorialCursor Cursor;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton frontButton;

		private global::UnityEngine.Transform _backupTransform;

		private global::UnityEngine.GameObject _targetObject;

		private global::Sekai.UI.CustomButton _targetButton;

		private global::System.Action _onClickCover;

		public void Setup(global::UnityEngine.GameObject obj, TutorialManager.NavigatinType naviType, global::UnityEngine.Vector2 balloonPositionOffset, global::System.Action onClickCover = null)
		{
			global::UnityEngine.Transform transform = global::CP.GameObjectUtility.Instantiate(obj, cloneRoot, isWorldSpace: true).transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			rectTransform.position = obj.transform.position;
			Cursor.SetupBalloon(naviType, balloonPositionOffset);
			Cursor.transform.position = rectTransform.position;
			frontButton.onClick.AddListener(() =>
			{
				onClickCover?.Invoke();
			});
		}

		public void SetupTapNavigate(global::UnityEngine.GameObject targetObject, global::UnityEngine.Vector2 positionOffset, global::System.Action onClickCover = null, global::Sekai.UI.CustomButton targetButton = null, UIPartsTutorialCursor.CursorType cursorType = UIPartsTutorialCursor.CursorType.None, string balloonText = null)
		{
			global::Sekai.UI.CustomButton componentInChildren = targetObject.GetComponentInChildren<global::Sekai.UI.CustomButton>();
			if (targetButton == null)
			{
				_targetButton = componentInChildren;
			}
			else
			{
				_targetButton = targetButton;
			}
			_backupTransform = targetObject.transform.parent;
			_targetObject = targetObject;
			targetObject.transform.SetParent(cloneRoot);
			Cursor.transform.position = targetObject.transform.position;
			switch (cursorType)
			{
			case UIPartsTutorialCursor.CursorType.None:
				Cursor.SetupCusrorOnly();
				break;
			case UIPartsTutorialCursor.CursorType.Balloon:
				Cursor.SetupBalloon(UIPartsTutorialCursor.BalloonDirection.TopCenter, balloonText, positionOffset);
				break;
			case UIPartsTutorialCursor.CursorType.Arrow:
				Cursor.SetupArrow(UIPartsTutorialCursor.ArrowDirection.Top, new global::UnityEngine.Vector2
				{
					x = positionOffset.x + 0f,
					y = positionOffset.y + -48f
				});
				Cursor.SetArrowParent(cloneRoot);
				break;
			}
			Cursor.SetCircleOffset(positionOffset);
			_onClickCover = onClickCover;
			_targetButton.onClick.AddListener(InvokeFinish);
			cloneRoot.transform.SetAsLastSibling();
		}

		private void InvokeFinish()
		{
			_onClickCover?.Invoke();
		}

		public void RestoreTargetButton()
		{
			if (!(_targetButton == null) && !(_backupTransform == null))
			{
				_targetButton.onClick.RemoveListener(InvokeFinish);
				_targetObject.transform.SetParent(_backupTransform);
			}
		}

		public void Kill()
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
