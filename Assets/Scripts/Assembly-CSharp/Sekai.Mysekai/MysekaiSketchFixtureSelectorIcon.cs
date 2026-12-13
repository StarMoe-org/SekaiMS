using System;
using CP;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiSketchFixtureSelectorIcon : global::UnityEngine.MonoBehaviour
	{
		private const float FOLLOW_OFFSET_Y = 1.5f;

		[global::UnityEngine.SerializeField]
		private UIPartsFixtureThumbnail _thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _sketchTargetLeftButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _sketchTargetRightButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _canNotSketchIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _hadSketchedIcon;

		private global::Sekai.UserResource _targetResource;

		public global::Sekai.UserResource TargetResource => _targetResource;

		public void Setup(global::System.Action onClickLeftButton, global::System.Action onClickRightButton)
		{
			_sketchTargetLeftButton.RemoveAllAndAddListener(onClickLeftButton);
			_sketchTargetRightButton.RemoveAllAndAddListener(onClickRightButton);
		}

		public void SetFixtureThumbnailIcon(FixtureController fixtureController, bool isEnableSketch, bool hasBluePrint)
		{
			_targetResource = new global::Sekai.UserResource(fixtureController.FixtureId, global::Sekai.Constants.ResourceType.mysekai_fixture, 0, 1);
			UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = new UIPartsFixtureThumbnail.FixtureThumbnailData(fixtureController.FixtureId, fixtureController.ColorId, 1);
			_thumbnail.Setup(fixtureThumbnailData, null);
			HideThumbnailText();
			_canNotSketchIcon.SetActive(!isEnableSketch);
			_hadSketchedIcon.SetActive(hasBluePrint);
		}

		private void Update()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView == null)
			{
				UnityEngine.Object.Destroy(this);
			}
			else
			{
				SetToFollowPosition();
			}
		}

		private void SetToFollowPosition()
		{
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.AvatarRoot.position;
			transform.position = LobbyToUIPosition(new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y + 1.5f,
				z = position.z
			});
		}

		public void HideThumbnailText()
		{
			_thumbnail.VisibleInnerText = false;
		}

		public void SetSketchSelectorIconVisible(bool isVisible)
		{
			gameObject.SetActive(isVisible);
		}

		private global::UnityEngine.Vector3 LobbyToUIPosition(global::UnityEngine.Vector3 worldPosition)
		{
			return global::Sekai.ScreenManager.Instance.GetUICamera().ScreenToWorldPoint(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.WorldToScreenPoint(worldPosition));
		}

		public void SetActiveChangeTargetButton(bool isActive)
		{
			_sketchTargetLeftButton.gameObject.SetActive(isActive);
			_sketchTargetRightButton.gameObject.SetActive(isActive);
		}

		private void Destroy()
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
