using System;
using CP;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ChatButtonList : global::UnityEngine.MonoBehaviour
	{
		private const float BUTTON_LIST_X = 520f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _leftButtonListBase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _rightButtonListBase;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _muteButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _profileButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _communityReportButtons;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton[] _kickButtons;

		public void SetupButton(string otherUserId, global::System.Action onClickCommunityReportButton, global::System.Action onClickProfileButton, global::System.Action onClickKickButton, global::UnityEngine.Vector3 buttonRootPosition)
		{
			_muteButtons.ForEach((global::Sekai.UI.CustomButton x) =>
			{
				x.RemoveAllAndAddListener(() =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SetMuteUserId(otherUserId, isMute: true);
				});
			});
			_profileButtons.ForEach((global::Sekai.UI.CustomButton x) =>
			{
				x.RemoveAllAndAddListener(() =>
				{
					onClickProfileButton?.Invoke();
				});
			});
			SetEnableReportButton(global::CP.TextUtility.StringToLong(otherUserId));
			_communityReportButtons.ForEach((global::Sekai.UI.CustomButton x) =>
			{
				x.RemoveAllAndAddListener(() =>
				{
					onClickCommunityReportButton?.Invoke();
				});
			});
			SetKickButton(onClickKickButton);
			SetButtonListY(buttonRootPosition);
			SetButtonListX();
		}

		public void SetButtonListY(global::UnityEngine.Vector3 buttonRootPosition)
		{
			global::UnityEngine.Vector3 vector = global::Sekai.ScreenManager.Instance.GetUICamera().WorldToScreenPoint(buttonRootPosition);
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x
			};
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: global::Sekai.ScreenManager.Instance.GetUICamera(), rect: (global::UnityEngine.RectTransform)transform, screenPoint: new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = vector.y
			}, localPoint: out var localPoint);
			global::UnityEngine.Vector2 anchoredPosition2 = ((global::UnityEngine.RectTransform)transform).anchoredPosition;
			((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition2.x,
				y = localPoint.y
			};
		}

		public void SetButtonListX()
		{
			int width = global::UnityEngine.Screen.width;
			global::UnityEngine.Vector2 vector = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(global::UnityEngine.Camera.main, base.transform.parent.position);
			_leftButtonListBase.SetActive(vector.x < (float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1));
			_rightButtonListBase.SetActive(vector.x > (float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1));
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = ((!(vector.x > (float)((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1))) ? 520f : (-520f)),
				y = anchoredPosition.y
			};
		}

		public void SetEnableReportButton(long otherUserId)
		{
			global::Sekai.Extensions.CollectionExtensions.ForEach(_communityReportButtons, (!global::Sekai.CommunityReportUtility.CanReportUserId(otherUserId)) ? ((global::System.Action<global::Sekai.UI.CustomButton>)((global::Sekai.UI.CustomButton x) =>
			{
				x.ShowCover();
				x.enabled = false;
			})) : ((global::System.Action<global::Sekai.UI.CustomButton>)((global::Sekai.UI.CustomButton x) =>
			{
				x.HideCover();
				x.enabled = true;
			})));
		}

		private void SetKickButton(global::System.Action onClickKickButton)
		{
			bool isOwner = global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner();
			_kickButtons.ForEach((global::Sekai.UI.CustomButton x) =>
			{
				x.gameObject.SetActive(isOwner);
				x.RemoveAllAndAddListener(() =>
				{
					onClickKickButton?.Invoke();
				});
			});
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
