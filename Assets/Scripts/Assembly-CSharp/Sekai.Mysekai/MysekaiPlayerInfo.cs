using System;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiPlayerInfo : global::UnityEngine.MonoBehaviour
	{
		public enum Staus
		{
			Close,
			Opening,
			Open,
			Closing
		}

		private const string MUTE_OFF_SPRITE_NAME = "icon_voice_on_h34_wh";

		private const string MUTE_ON_SPRITE_NAME = "icon_voice_off_h34_wh";

		[global::UnityEngine.SerializeField]
		private int _ownerViewBGSizeX;

		[global::UnityEngine.SerializeField]
		private int _guestViewBGSizeX;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _bgRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh playerNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform faceThumbnailroot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh totalPowerText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorMainParent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorSub1Parent;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorSub2Parent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage muteIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton muteButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton profButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton kickoutButton;

		private global::UnityEngine.Transform _followTarget;

		private string _userId;

		private Staus _staus;

		private global::UnityEngine.RectTransform _rectTransform;

		private global::DG.Tweening.Tweener _tweenerPos;

		private global::DG.Tweening.Tweener _tweenerScale;

		private global::Sekai.UIPartsCardThumbnail _faceThumbnail;

		private global::Sekai.IUIPartsHonor _honorMain;

		private global::Sekai.IUIPartsHonor _honorSub1;

		private global::Sekai.IUIPartsHonor _honorSub2;

		private bool _isMute;

		private MysekaiRoomKickoutService _kickoutService = new MysekaiRoomKickoutService();

		public global::System.Action<long> OnUpdateBlockList { get; set; }

		public string UserId => _userId;

		private void Awake()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null)
			{
				_rectTransform = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				_rectTransform = null;
			}
			_staus = Staus.Close;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Open(PlayerAvatarView player, PlayerAvatarPresenter playerPresenter)
		{
			if ((uint)(_staus + -1) < 2u)
			{
				return;
			}
			try
			{
				if (!(player == null))
				{
					_staus = Staus.Opening;
					gameObject.SetActive(value: true);
					_followTarget = player.Transform;
					_userId = playerPresenter.UserId;
					_rectTransform.localScale = global::UnityEngine.Vector3.zero;
					_tweenerScale = _rectTransform.DOScale(1f, 0.2f);
					UpdatePosition();
					Setup(playerPresenter, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetPlayerInfo(playerPresenter));
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void Update()
		{
			if ((uint)(_staus + -1) <= 1u)
			{
				UpdatePosition();
			}
		}

		private void UpdatePosition()
		{
			if (_followTarget == null)
			{
				Close();
				return;
			}
			global::UnityEngine.Vector3 position = _followTarget.position;
			_rectTransform.transform.position = LobbyToUIPosition(new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y + 1f,
				z = position.z
			});
			global::UnityEngine.Vector2 anchoredPosition = _rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 sizeDelta = _rectTransform.sizeDelta;
			_rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = anchoredPosition.y + sizeDelta.y * 0.5f
			};
		}

		public void Setup(PlayerAvatarPresenter player, global::Sekai.Mysekai.Multi.PlayerInfoData data)
		{
			try
			{
				global::Sekai.IUIPartsHonor honorMain = _honorMain;
				if (honorMain != null)
				{
					honorMain.Release();
					_honorMain = null;
				}
				global::Sekai.IUIPartsHonor honorSub = _honorSub1;
				if (honorSub != null)
				{
					honorSub.Release();
					_honorSub1 = null;
				}
				global::Sekai.IUIPartsHonor honorSub2 = _honorSub2;
				if (honorSub2 != null)
				{
					honorSub2.Release();
					_honorSub2 = null;
				}
				if (_faceThumbnail != null)
				{
					UnityEngine.Object.Destroy(_faceThumbnail.gameObject);
					_faceThumbnail = null;
				}
				bool flag = global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(global::CP.TextUtility.StringToLong(player.UserId));
				playerNameText.text = ((!flag) ? player.AudienceAvatarInfo.NickName : global::Sekai.WordingManager.Get("WORD_DEFAULT_USER_NAME"));
				global::Sekai.UserResource resource = new global::Sekai.UserResource(data.CardId, "card", data.CardLevel, 1);
				global::Sekai.UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, faceThumbnailroot, global::Sekai.UIPartsThumbnail.Size.M);
				if (uIPartsThumbnail is not null)
				{
					_faceThumbnail = uIPartsThumbnail as global::Sekai.UIPartsCardThumbnail;
					if (uIPartsThumbnail is global::Sekai.UIPartsCardThumbnail)
					{
						global::Sekai.UIPartsCardThumbnail uIPartsCardThumbnail = uIPartsThumbnail as global::Sekai.UIPartsCardThumbnail;
					}
				}
				else
				{
					_faceThumbnail = null;
				}
				global::Sekai.CardThumbnailViewDataBase cardThumbnailViewDataBase = new global::Sekai.CardThumbnailViewDataBase(resource);
				cardThumbnailViewDataBase.ParamType = global::Sekai.CardThumbnailViewDataBase.DispParamType.Level;
				cardThumbnailViewDataBase.IsTraining = data.IsTranining;
				cardThumbnailViewDataBase.MasterLv = data.CardMRank;
				cardThumbnailViewDataBase.UserCard = new global::Sekai.UserCard();
				global::Sekai.UserCard userCard = cardThumbnailViewDataBase.UserCard;
				userCard.cardId = data.CardId;
				userCard.masterRank = data.CardMRank;
				userCard.defaultImage = data.DefaultImage;
				cardThumbnailViewDataBase.UserCard.specialTrainingStatus = (data.IsTranining ? "done" : "not_doing");
				cardThumbnailViewDataBase.UserCard.level = data.CardLevel;
				_faceThumbnail.Setup(cardThumbnailViewDataBase, null);
				global::Sekai.UI.CustomButton component = _faceThumbnail.GetComponent<global::Sekai.UI.CustomButton>();
				if (component != null)
				{
					UnityEngine.Object.DestroyImmediate(component);
					_faceThumbnail.SetSize(global::Sekai.UIPartsThumbnail.Size.M);
				}
				totalPowerText.text = data.TotalPower.ToString();
				if (flag)
				{
					SetupDefaultHonor();
				}
				else
				{
					SetupHonor(data);
				}
				muteButton.RemoveAllAndAddListener(OnClickMute);
				profButton.RemoveAllAndAddListener(OnClickPlayerDetail);
				kickoutButton.gameObject.SetActive(global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner());
				kickoutButton.RemoveAllAndAddListener(() =>
				{
					_kickoutService.ExecuteKickout(_userId);
				});
				global::UnityEngine.RectTransform bgRoot = _bgRoot;
				bool flag2 = global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner();
				global::UnityEngine.RectTransform bgRoot2 = _bgRoot;
				int num;
				float y;
				if (flag2)
				{
					num = _ownerViewBGSizeX;
					y = bgRoot2.sizeDelta.y;
				}
				else
				{
					num = _guestViewBGSizeX;
					y = bgRoot2.sizeDelta.y;
				}
				bgRoot.sizeDelta = new global::UnityEngine.Vector2
				{
					x = num,
					y = y
				};
				SetMute(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.IsMutedUserId(_userId));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void SetupHonor(global::Sekai.Mysekai.Multi.PlayerInfoData data)
		{
			global::Sekai.Mysekai.Multi.RoomUserHonorInfo mainHonor = data.MainHonor;
			_honorMain = ((mainHonor.Id == 0) ? global::Sekai.HonorUtility.InstantiateEmpty(false, string.Empty, global::Sekai.HonorSlot.main, honorMainParent, global::Sekai.UIPartsHonorImage.Size.M) : global::Sekai.HonorUtility.Instantiate(new global::Sekai.UserProfileHonor(mainHonor), data.MainHonor.HonorMissionProgress, global::Sekai.HonorSlot.main, honorMainParent, global::Sekai.UIPartsHonorImage.Size.M));
			global::Sekai.Mysekai.Multi.RoomUserHonorInfo roomUserHonorInfo = data.SubHonors[0];
			_honorSub1 = ((roomUserHonorInfo.Id == 0) ? global::Sekai.HonorUtility.InstantiateEmpty(false, string.Empty, global::Sekai.HonorSlot.sub1, honorSub1Parent, global::Sekai.UIPartsHonorImage.Size.M) : global::Sekai.HonorUtility.Instantiate(new global::Sekai.UserProfileHonor(roomUserHonorInfo), data.SubHonors[0].HonorMissionProgress, global::Sekai.HonorSlot.sub1, honorSub1Parent, global::Sekai.UIPartsHonorImage.Size.M));
			global::Sekai.Mysekai.Multi.RoomUserHonorInfo roomUserHonorInfo2 = data.SubHonors[1];
			_honorSub2 = ((roomUserHonorInfo2.Id == 0) ? global::Sekai.HonorUtility.InstantiateEmpty(false, string.Empty, global::Sekai.HonorSlot.sub2, honorSub2Parent, global::Sekai.UIPartsHonorImage.Size.M) : global::Sekai.HonorUtility.Instantiate(new global::Sekai.UserProfileHonor(roomUserHonorInfo2), data.SubHonors[1].HonorMissionProgress, global::Sekai.HonorSlot.sub2, honorSub2Parent, global::Sekai.UIPartsHonorImage.Size.M));
		}

		private void SetupDefaultHonor()
		{
			_honorMain = global::Sekai.HonorUtility.InstantiateEmpty(false, string.Empty, global::Sekai.HonorSlot.main, honorMainParent, global::Sekai.UIPartsHonorImage.Size.M);
			_honorSub1 = global::Sekai.HonorUtility.InstantiateEmpty(false, string.Empty, global::Sekai.HonorSlot.sub1, honorSub1Parent, global::Sekai.UIPartsHonorImage.Size.M);
			_honorSub2 = global::Sekai.HonorUtility.InstantiateEmpty(false, string.Empty, global::Sekai.HonorSlot.sub2, honorSub2Parent, global::Sekai.UIPartsHonorImage.Size.M);
		}

		private void OnCompleteOpen()
		{
			_staus = Staus.Open;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close()
		{
			_tweenerScale?.Kill();
			_tweenerPos?.Kill();
			_staus = Staus.Close;
			gameObject.SetActive(value: false);
		}

		public void OnClickPlayerDetail()
		{
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.OtherProfile);
			
			
		}

		

		public void OnClickMute()
		{
			SetMute(!_isMute);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SetMuteUserId(_userId, _isMute);
		}

		private void SetMute(bool isMute)
		{
			global::Sekai.UI.CustomImage customImage = muteIcon;
			_isMute = isMute;
			customImage.SpriteName = ((!isMute) ? "icon_voice_on_h34_wh" : "icon_voice_off_h34_wh");
		}

		private global::UnityEngine.Vector3 LobbyToUIPosition(global::UnityEngine.Vector3 worldPosition)
		{
			return global::Sekai.ScreenManager.Instance.GetUICamera().ScreenToWorldPoint(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.WorldToScreenPoint(worldPosition));
		}
	}
}
