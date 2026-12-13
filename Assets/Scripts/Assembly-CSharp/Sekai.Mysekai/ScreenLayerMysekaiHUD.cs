using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiHUD : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _rootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _tweetRootObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _navigateIconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _nameRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _infoRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _chatRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _stampRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _chatCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _stampCanvasGroup;

		[global::UnityEngine.SerializeField]
		private TweetHeadUpDisplay _TweetHeadUpDisplay;

		[global::UnityEngine.SerializeField]
		private HarvestPlayerHeadUpDisplay _harvestPlayerHeadUpDisplay;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _mysekaiPlayerHUDPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _mysekaiPlayerInfoPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject stampPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject chatBalloonPrefab;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_navigateIcon")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("mysekaiTutorialNavigateIcon")]
		private MysekaiNavigateHeadUpDisplay mysekaiNavigateIcon;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_navigateArrawIcon")]
		[global::UnityEngine.SerializeField]
		private MysekaiTutorialNavigateArrow mysekaiTutorialNavigateArrowIcon;

		[global::UnityEngine.SerializeField]
		private MysekaFixtureHeadUpDisplayController _fixtureHeadUpDisplayController;

		[global::UnityEngine.SerializeField]
		private MysekaObjectHeadUpDisplayController _objectHeadUpDisplayController;

		private MysekaiPlayerInfo _playerInfo;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.TweetHeadUpDisplay> _TweetHUDDictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.TweetHeadUpDisplay>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay> _tutorialCharacterSelectIconDictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay> _characterSelectIconDictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay> _tutorialFixtureSelectDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay>();

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		private global::System.Threading.CancellationTokenSource _fadeCancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiPlayerHUD> _playerHuds = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiPlayerHUD>();

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiStamp> _stampMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiStamp>();

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiChatBalloon> _chatBalloonMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiChatBalloon>();

		private MysekaiTutorialNavigateArrow _tutorialArrow;

		public HarvestPlayerHeadUpDisplay HarvestPlayerHeadUpDisplay => _harvestPlayerHeadUpDisplay;

		public global::System.Action<long> OnUpdateBlockList { get; set; }

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.TweetUI, OnReceiveTweetEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ShowTweets, OnReceiveShowTweetsEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.HideTweets, OnReceiveHideTweetsEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.OnUIScreenShotMode, OnUIScreenShotMode);
		}

		private void Update()
		{
			DeleteTweetIfNPCHiding();
			SetSiblingTweetHUD();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiPlayerHUD> playerHuds = _playerHuds;
			for (int num = 0; num < playerHuds.Count; num++)
			{
				playerHuds[num].UpdateHud();
				playerHuds = _playerHuds;
			}
			_fixtureHeadUpDisplayController.Refresh();
			_objectHeadUpDisplayController.Refresh();
		}

		private void DeleteTweetIfNPCHiding()
		{
			foreach (NPCAvatarPresenter item in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => !npc.IsVisible))
			{
				if (_TweetHUDDictionary.TryGetValue(item.CharacterUnitId, out var value))
				{
					value.Hide();
					bool flag = _TweetHUDDictionary.Remove(item.CharacterUnitId);
				}
			}
		}

		public MysekaiPlayerHUD SetupPlayerName(MysekaiAudienceAvatarInfo info, PlayerAvatarView playerView)
		{
			MysekaiPlayerHUD mysekaiPlayerHUD = global::CP.GameObjectUtility.Instantiate<MysekaiPlayerHUD>(_mysekaiPlayerHUDPrefab, _nameRoot.transform, info.UserId);
			if (mysekaiPlayerHUD != null)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(info.UserId);
				MysekaiAudienceAvatarInfo mysekaiAudienceAvatarInfo = info;
				string userId = mysekaiAudienceAvatarInfo.UserId;
				string nickName = mysekaiAudienceAvatarInfo.NickName;
				PlayerAvatarView playerAvatarView = playerView;
				PlayerAvatar avatar = playerAvatarView.Avatar;
				mysekaiPlayerHUD.Setup(followTarget: playerAvatarView.AvatarRoot, userId: userId, nickName: nickName, useTimelineFixtureFollowTarget: avatar.AccessoryRoot, followTargetIsVisible: () => playerView.IsVisible && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera != null && ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).Count > 1, targetHudScale: () => info.HudScale, isInSamePlace: () =>
				{
					global::Sekai.MysekaiSiteType value = info.Place.Value;
					PlayerAvatarPresenter player2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
					bool flag;
					global::Sekai.MysekaiSiteType mysekaiSiteType;
					if (player2 == null)
					{
						flag = false;
						mysekaiSiteType = global::Sekai.MysekaiSiteType.home_site;
					}
					else
					{
						global::Sekai.MysekaiSiteType value2 = player2.AudienceAvatarInfo.Place.Value;
						global::Sekai.MysekaiSiteType? mysekaiSiteType2 = null;
						mysekaiSiteType2 = value2;
						bool hasValue = mysekaiSiteType2.HasValue;
						mysekaiSiteType = mysekaiSiteType2.GetValueOrDefault();
						flag = hasValue;
					}
					return flag && value == mysekaiSiteType;
				}, useTimelineFixture: () => player.CurrentState == PlayerActionState.UseTimelineFixture, isMine: info.IsMine);
				mysekaiPlayerHUD.SetupBusy(info.PlayerStatusIconType.Value);
			}
			return mysekaiPlayerHUD;
		}

		public void ShowStamp(PlayerAvatarPresenter player, PlayerAvatarView playerView, int stampId)
		{
			MysekaiStamp mysekaiStamp;
			if (_stampMap.ContainsKey(player.UserId))
			{
				mysekaiStamp = _stampMap[player.UserId];
				if (mysekaiStamp == null)
				{
					bool flag = _stampMap.Remove(player.UserId);
				}
			}
			else
			{
				mysekaiStamp = null;
			}
			if (mysekaiStamp == null)
			{
				mysekaiStamp = global::CP.GameObjectUtility.Instantiate<MysekaiStamp>(stampPrefab, _stampRoot, player.UserId);
				_stampMap.Add(player.UserId, mysekaiStamp);
			}
			global::UnityEngine.Camera uICamera = global::Sekai.ScreenManager.Instance.GetUICamera();
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			PlayerAvatar avatar = playerView.Avatar;
			mysekaiStamp.Setup(lobbyCamera: fieldCamera.ViewCamera, normalfollowTarget: playerView.AvatarRoot, useTimelineFixtureFollowTarget: avatar.AccessoryRoot, userId: player.UserId, stampId: stampId, uiCamera: uICamera, useTimelineFixture: player.CurrentState == PlayerActionState.UseTimelineFixture);
			mysekaiStamp.OnFinished = (MysekaiStamp s) =>
			{
				if (_stampMap.ContainsKey(s.UserId))
				{
					_stampMap.Remove(s.UserId);
				}
			};
		}

		public void ShowChatBalloon(PlayerAvatarPresenter player, PlayerAvatarView playerView, string message)
		{
			if (global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(player.UserId))
			{
				return;
			}
			MysekaiChatBalloon mysekaiChatBalloon;
			if (_chatBalloonMap.ContainsKey(player.UserId))
			{
				mysekaiChatBalloon = _chatBalloonMap[player.UserId];
				if (mysekaiChatBalloon == null)
				{
					bool flag = _chatBalloonMap.Remove(player.UserId);
				}
			}
			else
			{
				mysekaiChatBalloon = null;
			}
			if (mysekaiChatBalloon == null)
			{
				mysekaiChatBalloon = global::CP.GameObjectUtility.Instantiate<MysekaiChatBalloon>(chatBalloonPrefab, _chatRoot, player.UserId);
				_chatBalloonMap.Add(player.UserId, mysekaiChatBalloon);
			}
			global::UnityEngine.Camera uICamera = global::Sekai.ScreenManager.Instance.GetUICamera();
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			PlayerAvatar avatar = playerView.Avatar;
			mysekaiChatBalloon.Setup(lobbyCamera: fieldCamera.ViewCamera, normalfollowTarget: playerView.AvatarRoot, useTimelineFixtureFollowTarget: avatar.AccessoryRoot, userId: player.UserId, text: message, uiCamera: uICamera, useTimelineFixture: player.CurrentState == PlayerActionState.UseTimelineFixture);
			mysekaiChatBalloon.OnFinished = (MysekaiChatBalloon s) =>
			{
				if (_chatBalloonMap.ContainsKey(s.UserId))
				{
					_chatBalloonMap.Remove(s.UserId);
				}
			};
		}

		public void ShowPlayerInfo(MysekaiAudienceAvatarInfo info, PlayerAvatarView player)
		{
			if (_playerInfo == null)
			{
				_playerInfo = global::CP.GameObjectUtility.Instantiate<MysekaiPlayerInfo>(_mysekaiPlayerInfoPrefab, _infoRoot.transform, info.UserId);
			}
			if (!(_playerInfo != null))
			{
				return;
			}
			PlayerAvatarPresenter owner = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(info.UserId);
			global::Sekai.Mysekai.Multi.PlayerInfoData infoData = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.GetPlayerInfo(owner);
			_playerInfo.OnUpdateBlockList = (long userId) =>
			{
				ScreenLayerMysekaiHUD screenLayerMysekaiHUD = this;
				global::System.Action<long> action = screenLayerMysekaiHUD.OnUpdateBlockList;
				if (action != null)
				{
					action(userId);
					screenLayerMysekaiHUD = this;
				}
				screenLayerMysekaiHUD._playerInfo.Setup(owner, infoData);
			};
			_playerInfo.Open(player, owner);
		}

		public void HidePlayerInfo()
		{
			if (_playerInfo != null)
			{
				_playerInfo.Close();
			}
		}

		public void HidePlayerInfo(string userId)
		{
			if (!(_playerInfo == null) && _playerInfo.UserId == userId)
			{
				_playerInfo.Close();
			}
		}

		public void AddMysekaiPlayerHUD(MysekaiPlayerHUD hud)
		{
			if (!_playerHuds.Contains(hud))
			{
				_playerHuds.Add(hud);
			}
		}

		public void RemoveMysekaiPlayerHUD(MysekaiPlayerHUD hud)
		{
			if (_playerHuds.Contains(hud))
			{
				_playerHuds.Remove(hud);
			}
		}

		private void OnReceiveShowTweetsEvent(MysekaiEventDataBase eventDataBase)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.TweetHeadUpDisplay> item in _TweetHUDDictionary)
			{
				item.Value.Show();
			}
		}

		private void OnReceiveHideTweetsEvent(MysekaiEventDataBase eventDataBase)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.TweetHeadUpDisplay> item in _TweetHUDDictionary)
			{
				item.Value.Hide();
			}
		}

		private void OnUIScreenShotMode(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is OnUIScreenShotModeEventData)
			{
				OnUIScreenShotModeEventData onUIScreenShotModeEventData = eventData as OnUIScreenShotModeEventData;
				global::UnityEngine.CanvasGroup chatCanvasGroup = _chatCanvasGroup;
				global::UnityEngine.CanvasGroup stampCanvasGroup;
				bool ignoreParentGroups;
				if ((uint)onUIScreenShotModeEventData.Situation >> 1 << 1 == 2)
				{
					chatCanvasGroup.ignoreParentGroups = true;
					stampCanvasGroup = _stampCanvasGroup;
					ignoreParentGroups = true;
				}
				else
				{
					chatCanvasGroup.ignoreParentGroups = false;
					stampCanvasGroup = _stampCanvasGroup;
					ignoreParentGroups = false;
				}
				stampCanvasGroup.ignoreParentGroups = ignoreParentGroups;
			}
		}

		private void SetSiblingTweetHUD()
		{
			if (_TweetHUDDictionary.Count < 2)
			{
				return;
			}
			FieldCamera camera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.TweetHeadUpDisplay>> list = _TweetHUDDictionary.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.TweetHeadUpDisplay> hud) => !global::CP.GameObjectUtility.IsNull(hud.Value) && !global::CP.GameObjectUtility.IsNull(hud.Value.TargetTransform)).ToList();
			list.Sort((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.TweetHeadUpDisplay> hud1, global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.TweetHeadUpDisplay> hud2) =>
			{
				global::UnityEngine.Vector3 position = hud2.Value.TargetTransform.position;
				global::UnityEngine.Vector3 position2 = camera.transform.position;
				global::UnityEngine.Vector3 position3 = hud1.Value.TargetTransform.position;
				global::UnityEngine.Vector3 position4 = camera.transform.position;
				return ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))).CompareTo((float)global::System.Math.Sqrt((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + (position3.y - position4.y) * (position3.y - position4.y))));
			});
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Mysekai.TweetHeadUpDisplay>>.Enumerator enumerator = list.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.transform.SetSiblingIndex(num);
					num++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void OnReceiveTweetEvent(MysekaiEventDataBase dataBase)
		{
			if (dataBase == null || !(dataBase is TweetHUDEvent) || !(dataBase is TweetHUDEvent { State: var flag } tweetHUDEvent))
			{
				return;
			}
			if (flag)
			{
				if (!ShowTweet(tweetHUDEvent))
				{
					DeleteTweet(tweetHUDEvent);
				}
			}
			else
			{
				DeleteTweet(tweetHUDEvent);
			}
		}

		private bool ShowTweet(TweetHUDEvent eventData)
		{
			bool flag = _TweetHUDDictionary.ContainsKey(eventData.CharacterUnitId);
			if (!flag)
			{
				TweetHeadUpDisplay tweetHeadUpDisplay = UnityEngine.Object.Instantiate(original: _TweetHeadUpDisplay, parent: _tweetRootObj.transform, worldPositionStays: false);
				tweetHeadUpDisplay.Initialize(eventData);
				_TweetHUDDictionary.Add(eventData.CharacterUnitId, tweetHeadUpDisplay);
			}
			return !flag;
		}

		private void DeleteTweet(TweetHUDEvent eventData)
		{
			if (_TweetHUDDictionary.TryGetValue(eventData.CharacterUnitId, out var value))
			{
				if (eventData.DestroyParent)
				{
					UnityEngine.Object.Destroy(value.transform.parent);
				}
				value.Dispose();
				bool flag = _TweetHUDDictionary.Remove(eventData.CharacterUnitId);
			}
		}

		public override void OnWillExit()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null && !cancellationTokenSource.IsCancellationRequested)
			{
				_cancellationTokenSource.Cancel();
				_cancellationTokenSource.Dispose();
			}
			_cancellationTokenSource = null;
			_TweetHUDDictionary.Clear();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.TweetUI, OnReceiveTweetEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ShowTweets, OnReceiveShowTweetsEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.HideTweets, OnReceiveHideTweetsEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.OnUIScreenShotMode, OnUIScreenShotMode);
			ScreenWillExitDone();
		}

		protected override void OnExited()
		{
			_fixtureHeadUpDisplayController.Dispose();
			_objectHeadUpDisplayController.Dispose();
			base.OnExited();
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiPlayerHUD> GetPlayerHUDLayers()
		{
			return _playerHuds;
		}

		public void SetEnableTutorialTalkIcon(NPCAvatarPresenter npcAvatarPresenter, bool enable)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay> tutorialCharacterSelectIconDictionary = _tutorialCharacterSelectIconDictionary;
			int characterUnitId = npcAvatarPresenter.CharacterUnitId;
			MysekaiNavigateHeadUpDisplay value2;
			if (enable)
			{
				if (tutorialCharacterSelectIconDictionary.TryGetValue(characterUnitId, out var value))
				{
					value.gameObject.SetActive(value: true);
					global::Sekai.MysekaiSiteType currentSiteType = npcAvatarPresenter.CurrentSiteType;
					value.SetSiteType(currentSiteType);
					value.SetVisible(visible: true);
				}
				else
				{
					MysekaiNavigateHeadUpDisplay mysekaiNavigateHeadUpDisplay = UnityEngine.Object.Instantiate(original: mysekaiNavigateIcon, parent: _navigateIconRoot.transform, worldPositionStays: false);
					mysekaiNavigateHeadUpDisplay.Initialize(npcAvatarPresenter.GetViewTransform(), 1f, global::Sekai.ScreenManager.Instance.ContentSize, MysekaiNavigateHeadUpDisplay.ContentViewType.Character, npcAvatarPresenter.CurrentSiteType);
					mysekaiNavigateHeadUpDisplay.gameObject.SetActive(value: true);
					_tutorialCharacterSelectIconDictionary.Add(npcAvatarPresenter.CharacterUnitId, mysekaiNavigateHeadUpDisplay);
				}
			}
			else if (tutorialCharacterSelectIconDictionary.TryGetValue(characterUnitId, out value2))
			{
				value2.gameObject.SetActive(value: false);
			}
		}

		public void SetEnableTalkIcon(NPCAvatarPresenter npcAvatarPresenter, bool enable)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiNavigateHeadUpDisplay> characterSelectIconDictionary = _characterSelectIconDictionary;
			int characterUnitId = npcAvatarPresenter.CharacterUnitId;
			MysekaiNavigateHeadUpDisplay value2;
			if (enable)
			{
				if (characterSelectIconDictionary.TryGetValue(characterUnitId, out var value))
				{
					value.gameObject.SetActive(value: true);
					global::Sekai.MysekaiSiteType currentSiteType = npcAvatarPresenter.CurrentSiteType;
					value.SetSiteType(currentSiteType);
					value.SetVisible(visible: true);
					global::UnityEngine.Transform viewTransform = npcAvatarPresenter.GetViewTransform();
					value.SetFollowTarget(viewTransform);
				}
				else
				{
					MysekaiNavigateHeadUpDisplay mysekaiNavigateHeadUpDisplay = UnityEngine.Object.Instantiate(original: mysekaiNavigateIcon, parent: _navigateIconRoot.transform, worldPositionStays: false);
					mysekaiNavigateHeadUpDisplay.Initialize(npcAvatarPresenter.GetViewTransform(), 1f, global::Sekai.ScreenManager.Instance.ContentSize, MysekaiNavigateHeadUpDisplay.ContentViewType.Character, npcAvatarPresenter.CurrentSiteType);
					mysekaiNavigateHeadUpDisplay.gameObject.SetActive(value: true);
					_characterSelectIconDictionary.Add(npcAvatarPresenter.CharacterUnitId, mysekaiNavigateHeadUpDisplay);
				}
			}
			else if (characterSelectIconDictionary.TryGetValue(characterUnitId, out value2))
			{
				value2.gameObject.SetActive(value: false);
			}
		}

		public void RemoveTalkIcon(NPCAvatarPresenter npcAvatarPresenter)
		{
			if (_tutorialCharacterSelectIconDictionary.ContainsKey(npcAvatarPresenter.CharacterUnitId))
			{
				MysekaiNavigateHeadUpDisplay mysekaiNavigateHeadUpDisplay = _tutorialCharacterSelectIconDictionary[npcAvatarPresenter.CharacterUnitId];
				if (mysekaiNavigateHeadUpDisplay != null)
				{
					mysekaiNavigateHeadUpDisplay.gameObject.SetActive(value: false);
				}
				_tutorialCharacterSelectIconDictionary.Remove(npcAvatarPresenter.CharacterUnitId);
			}
		}

		public void VisibleAllNavigateIcon()
		{
			foreach (MysekaiNavigateHeadUpDisplay value in _tutorialFixtureSelectDictionary.Values)
			{
				value.SetVisible(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == value.SiteType);
			}
			foreach (MysekaiNavigateHeadUpDisplay value2 in _tutorialCharacterSelectIconDictionary.Values)
			{
				value2.SetVisible(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == value2.SiteType);
			}
			foreach (MysekaiNavigateHeadUpDisplay value3 in _characterSelectIconDictionary.Values)
			{
				value3.SetVisible(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == value3.SiteType);
			}
		}

		public void InvisibleAllNavigateIcon()
		{
			foreach (MysekaiNavigateHeadUpDisplay value in _tutorialFixtureSelectDictionary.Values)
			{
				value.SetVisible(visible: false);
			}
			foreach (MysekaiNavigateHeadUpDisplay value2 in _tutorialCharacterSelectIconDictionary.Values)
			{
				value2.SetVisible(visible: false);
			}
		}

		public void InvisibleTalkIcon(NPCAvatarPresenter npcAvatarPresente)
		{
			VisibleAllNavigateIcon();
			if (_tutorialCharacterSelectIconDictionary.TryGetValue(npcAvatarPresente.CharacterUnitId, out var value))
			{
				value.SetVisible(visible: false);
			}
			if (_characterSelectIconDictionary.TryGetValue(npcAvatarPresente.CharacterUnitId, out var value2))
			{
				value2.SetVisible(visible: false);
			}
		}

		public void InvisibleNavigateIcon(MysekaiUniqueID uid)
		{
			VisibleAllNavigateIcon();
			if (_tutorialFixtureSelectDictionary.TryGetValue(uid, out var value))
			{
				value.SetVisible(visible: false);
			}
		}

		public bool GetEnableTalkIcon(NPCAvatarPresenter npcAvatarPresenter)
		{
			if (!_tutorialCharacterSelectIconDictionary.TryGetValue(npcAvatarPresenter.CharacterUnitId, out var value))
			{
				if (_characterSelectIconDictionary.TryGetValue(npcAvatarPresenter.CharacterUnitId, out var value2))
				{
					return value2.gameObject.activeSelf;
				}
				return false;
			}
			return value.gameObject.activeSelf;
		}

		public bool GetEnableNavigateIcon(MysekaiUniqueID uid)
		{
			return _tutorialFixtureSelectDictionary.ContainsKey(uid);
		}

		public MysekaiNavigateHeadUpDisplay CreateTutorialNavigateIcon(MysekaiUniqueID uid, global::UnityEngine.Transform target, global::UnityEngine.Vector3 offset, global::Sekai.MysekaiSiteType siteType)
		{
			if (!_tutorialFixtureSelectDictionary.ContainsKey(uid))
			{
				MysekaiNavigateHeadUpDisplay value = UnityEngine.Object.Instantiate(original: mysekaiNavigateIcon, parent: _navigateIconRoot.transform, worldPositionStays: false);
				_tutorialFixtureSelectDictionary.Add(uid, value);
			}
			MysekaiNavigateHeadUpDisplay mysekaiNavigateHeadUpDisplay = _tutorialFixtureSelectDictionary[uid];
			mysekaiNavigateHeadUpDisplay.Initialize(target, offset, global::Sekai.ScreenManager.Instance.ContentSize, MysekaiNavigateHeadUpDisplay.ContentViewType.Other, siteType);
			mysekaiNavigateHeadUpDisplay.SetupUid(uid);
			mysekaiNavigateHeadUpDisplay.gameObject.SetActive(value: true);
			return mysekaiNavigateHeadUpDisplay;
		}

		public void DestroyTutorialNavigateIcon(MysekaiNavigateHeadUpDisplay icon)
		{
			if (!(icon == null) && _tutorialFixtureSelectDictionary.ContainsKey(icon.UId))
			{
				bool flag = _tutorialFixtureSelectDictionary.Remove(icon.UId);
				icon.Dispose();
			}
		}

		public void FilterTutorialNavigateIconBy(global::Sekai.MysekaiSiteType siteType)
		{
			foreach (MysekaiNavigateHeadUpDisplay value in _tutorialCharacterSelectIconDictionary.Values)
			{
				value.SetVisible(value.SiteType == siteType);
			}
			foreach (MysekaiNavigateHeadUpDisplay value2 in _tutorialFixtureSelectDictionary.Values)
			{
				value2.SetVisible(value2.SiteType == siteType);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowAsync(float duration)
		{
			if (_rootCanvasGroup == null)
			{
				return;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _fadeCancellationTokenSource);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _fadeCancellationTokenSource);
			global::System.Threading.CancellationTokenSource linkedTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_fadeCancellationTokenSource.Token, this.GetCancellationTokenOnDestroy());
			global::UnityEngine.CanvasGroup rootCanvasGroup = _rootCanvasGroup;
			try
			{
				await rootCanvasGroup.DOFade(1f, duration).ToAwaiter(linkedTokenSource.Token);
				_rootCanvasGroup.interactable = true;
				_rootCanvasGroup.blocksRaycasts = true;
			}
			finally
			{
				((global::System.IDisposable)linkedTokenSource)?.Dispose();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideAsync(float duration)
		{
			if (_rootCanvasGroup == null)
			{
				return;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _fadeCancellationTokenSource);
			_rootCanvasGroup.interactable = false;
			_rootCanvasGroup.blocksRaycasts = false;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _fadeCancellationTokenSource);
			global::System.Threading.CancellationTokenSource linkedTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_fadeCancellationTokenSource.Token, this.GetCancellationTokenOnDestroy());
			global::UnityEngine.CanvasGroup rootCanvasGroup = _rootCanvasGroup;
			try
			{
				await rootCanvasGroup.DOFade(0f, duration).ToAwaiter(linkedTokenSource.Token);
			}
			finally
			{
				((global::System.IDisposable)linkedTokenSource)?.Dispose();
			}
		}

		public MysekaiTutorialNavigateArrow CreateTutorialNavigateArrow(global::UnityEngine.Transform target, float offsetY)
		{
			DestroyTutorialNavigateArrow();
			_tutorialArrow = UnityEngine.Object.Instantiate(original: mysekaiTutorialNavigateArrowIcon, parent: _navigateIconRoot.transform, worldPositionStays: false);
			_tutorialArrow.Setup(target, offsetY);
			_tutorialArrow.gameObject.SetActive(value: true);
			return _tutorialArrow;
		}

		public void DestroyTutorialNavigateArrow()
		{
			if (!(_tutorialArrow == null))
			{
				UnityEngine.Object.Destroy(_tutorialArrow.gameObject);
				_tutorialArrow = null;
			}
		}

		public void VisibleTutorialNavigation(bool isVisible)
		{
			if (!(_navigateIconRoot == null))
			{
				_navigateIconRoot.SetActive(isVisible);
			}
		}

		public ObjectAttentionHeadUpDisplay CreateObjectHeadUpDisplayIcon(MysekaiUniqueID uid, global::UnityEngine.Transform target, global::UnityEngine.Vector3 offset, global::Sekai.MysekaiSiteType siteType)
		{
			return _objectHeadUpDisplayController.CreateObjectAttentionIcon(uid, target, offset, siteType);
		}

		public void RemoveObjectHeadUpDisplayIcon(ObjectAttentionHeadUpDisplay hud)
		{
			_objectHeadUpDisplayController.RemoveObjectAttentionIcon(hud.UId);
		}
	}
}
