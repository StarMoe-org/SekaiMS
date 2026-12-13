using System;
using CP;
using Sekai.Core.VirtualLive;
using Sekai.Mysekai.Multi;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiPlayerHUD : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform busyRoot;

		[global::UnityEngine.SerializeField]
		private MysekaiPlayerBusyIcon[] _busyIcons;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material textWhiteOutline;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material textGrayOutline;

		private global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType _playerStatusIconType;

		private global::Sekai.TweenBase _busyTween;

		private global::UnityEngine.Transform _followTarget;

		private global::UnityEngine.Transform _useTimelineFixtureFollowTarget;

		private global::System.Func<bool> _followTargetIsVisible;

		private global::System.Func<float> _targetHudScale;

		private global::System.Func<bool> _isInSamePlace;

		private global::System.Func<bool> _useTimelineFixture;

		private bool _enable;

		private string _userId;

		private bool _isMine;

		private bool _showFlag = true;

		

		private global::UnityEngine.Transform _transform { get; set; }

		public void Setup(string userId, string nickName, global::UnityEngine.Transform followTarget, global::UnityEngine.Transform useTimelineFixtureFollowTarget, bool isMine, global::System.Func<bool> followTargetIsVisible = null, global::System.Func<float> targetHudScale = null, global::System.Func<bool> isInSamePlace = null, global::System.Func<bool> useTimelineFixture = null)
		{
			if (followTarget == null)
			{
				Destroy();
				return;
			}
			_followTarget = followTarget;
			_useTimelineFixtureFollowTarget = useTimelineFixtureFollowTarget;
			_followTargetIsVisible = followTargetIsVisible;
			_targetHudScale = targetHudScale;
			_isInSamePlace = isInSamePlace;
			_useTimelineFixture = useTimelineFixture;
			_userId = userId;
			_isMine = isMine;
			_transform = transform;
			_showFlag = true;
			global::UnityEngine.Vector3 position = followTarget.position;
			_transform.position = LobbyToUIPosition(new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y + -0.15f,
				z = position.z
			});
			UpdatePlayerNameText(nickName);
			UpdateColor();
			_busyTween = busyRoot.GetComponent<global::Sekai.TweenBase>();
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).AddMysekaiPlayerHUD(this);
			SetupIcons();
		}

		private void SetupIcons()
		{
			MysekaiPlayerBusyIcon[] busyIcons = _busyIcons;
			if (busyIcons.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiPlayerBusyIcon mysekaiPlayerBusyIcon = busyIcons[(nint)num];
				mysekaiPlayerBusyIcon.Setup();
				mysekaiPlayerBusyIcon.gameObject.SetActive(value: false);
				if (num2 + 1 >= busyIcons.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetActiveIcons(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType status)
		{
			MysekaiPlayerBusyIcon[] busyIcons = _busyIcons;
			if (busyIcons.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiPlayerBusyIcon mysekaiPlayerBusyIcon = busyIcons[(nint)num];
				global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType type = mysekaiPlayerBusyIcon.Type;
				mysekaiPlayerBusyIcon.gameObject.SetActive(type == status);
				if (num2 + 1 >= busyIcons.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateColor()
		{
			try
			{
				if (!_isMine)
				{
					bool flag = long.TryParse(_userId, out var result);
					
					global::Sekai.UI.CustomTextMesh customTextMesh = nameText;
					{
						customTextMesh.color = global::Sekai.ColorUtility.Create(global::Sekai.ColorUtility.VIRTUAL_LIVE_AVATOR_FONT_COLOR_OTHER);
						nameText.fontMaterial = textGrayOutline;
					}
					return;
				}
				nameText.color = global::Sekai.ColorUtility.Create(global::Sekai.ColorUtility.VIRTUAL_LIVE_AVATOR_FONT_COLOR_MINE);
				nameText.fontMaterial = textWhiteOutline;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return;
			}
			
		}

		public void SetupBusy(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType status)
		{
			if (_playerStatusIconType != status && !_isMine)
			{
				_playerStatusIconType = status;
				(bool, string) playerHUDIconName = MysekaiUtility.GetPlayerHUDIconName(status);
				busyRoot.gameObject.SetActive(playerHUDIconName.Item1);
				SetActiveIcons(status);
				if (playerHUDIconName.Item1)
				{
					_busyTween.SetCallback(null);
				}
			}
		}

		public void UpdateHud()
		{
			if (!_enable)
			{
				return;
			}
			if (_followTarget == null)
			{
				Destroy();
				return;
			}
			float num = _targetHudScale?.Invoke() ?? 1f;
			global::System.Func<bool> followTargetIsVisible = _followTargetIsVisible;
			bool flag = (followTargetIsVisible == null || followTargetIsVisible()) && _showFlag && num > global::Sekai.Core.VirtualLive.VirtualLiveConfig.AvatarHudViewScaleThreshold && (_isInSamePlace?.Invoke() ?? true);
			(bool, string) playerHUDIconName = MysekaiUtility.GetPlayerHUDIconName(_playerStatusIconType);
			nameText.enabled = flag;
			busyRoot.gameObject.SetActive((byte)(flag ? ((byte)((playerHUDIconName.Item1 ? 1u : 0u) & 1u)) : 0) != 0);
			if (!flag)
			{
				return;
			}
			global::System.Func<bool> useTimelineFixture = _useTimelineFixture;
			global::UnityEngine.Transform transform;
			float z;
			float num2;
			float num3;
			float x2;
			if (useTimelineFixture != null)
			{
				if (!useTimelineFixture())
				{
					global::UnityEngine.Vector3 position = _followTarget.position;
					transform = _transform;
					float x = position.x;
					float y = position.y;
					z = position.z;
					num2 = -0.15f;
					num3 = y;
					x2 = x;
				}
				else
				{
					global::UnityEngine.Vector3 position2 = _useTimelineFixtureFollowTarget.position;
					transform = _transform;
					float x3 = position2.x;
					float y2 = position2.y;
					z = position2.z;
					num2 = -0.5f;
					num3 = y2;
					x2 = x3;
				}
			}
			else
			{
				global::UnityEngine.Vector3 position = _followTarget.position;
				transform = _transform;
				float x4 = position.x;
				float y3 = position.y;
				z = position.z;
				num2 = -0.15f;
				num3 = y3;
				x2 = x4;
			}
			transform.position = LobbyToUIPosition(new global::UnityEngine.Vector3
			{
				x = x2,
				y = num3 + num2,
				z = z
			});
			global::UnityEngine.Transform transform2 = _transform;
			float y4 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			float x5 = global::UnityEngine.Vector3.one.x;
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = num * x5,
				y = num * y4,
				z = num * z2
			};
			if (!playerHUDIconName.Item1)
			{
				return;
			}
			global::System.Func<bool> useTimelineFixture2 = _useTimelineFixture;
			global::UnityEngine.Transform transform3;
			float z3;
			float num4;
			float num5;
			float x7;
			if (useTimelineFixture2 != null)
			{
				if (!useTimelineFixture2())
				{
					global::UnityEngine.Vector3 position3 = _followTarget.position;
					transform3 = busyRoot;
					float x6 = position3.x;
					float y5 = position3.y;
					z3 = position3.z;
					num4 = 0.85f;
					num5 = y5;
					x7 = x6;
				}
				else
				{
					global::UnityEngine.Vector3 position4 = _useTimelineFixtureFollowTarget.position;
					transform3 = busyRoot;
					float x8 = position4.x;
					float y6 = position4.y;
					z3 = position4.z;
					num4 = 1f;
					num5 = y6;
					x7 = x8;
				}
			}
			else
			{
				global::UnityEngine.Vector3 position3 = _followTarget.position;
				transform3 = busyRoot;
				float x9 = position3.x;
				float y7 = position3.y;
				z3 = position3.z;
				num4 = 0.85f;
				num5 = y7;
				x7 = x9;
			}
			transform3.position = LobbyToUIPosition(new global::UnityEngine.Vector3
			{
				x = x7,
				y = num5 + num4,
				z = z3
			});
		}

		public void UpdatePlayerNameText(string nickName)
		{
			nameText.text = nickName;
			global::UnityEngine.RectTransform rectTransform = nameText.rectTransform;
			float preferredWidth = nameText.preferredWidth;
			global::UnityEngine.Vector2 sizeDelta = nameText.rectTransform.sizeDelta;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth + 8f,
				y = sizeDelta.y
			};
		}

		public void SetNameTextVisible(bool isVisible)
		{
			nameText.gameObject.SetActive(isVisible);
		}

		public void SetHideFlag()
		{
			_showFlag = false;
		}

		public void SetShowFlag()
		{
			_showFlag = true;
		}

		public void OnEnable()
		{
			_enable = true;
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateFriend += UpdateColor;
		}

		public void OnDisable()
		{
			_enable = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.OnUpdateFriend -= UpdateColor;
		}

		public void Destroy()
		{
			UnityEngine.Object.Destroy(gameObject);
		}

		private global::UnityEngine.Vector3 LobbyToUIPosition(global::UnityEngine.Vector3 worldPosition)
		{
			return global::Sekai.ScreenManager.Instance.GetUICamera().ScreenToWorldPoint(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.WorldToScreenPoint(worldPosition));
		}
	}
}
