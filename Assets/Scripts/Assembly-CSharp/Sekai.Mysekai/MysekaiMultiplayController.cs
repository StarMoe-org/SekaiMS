using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Avatar;
using Sekai.Mysekai.Multi;

using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMultiplayController : MysekaiSingletonMonoBehaviour<MysekaiMultiplayController>
	{
		public static int ALL_LAYOUT_SYNC_ID = -1;

		

		private MysekaiOtherPlayerRoomEntryModel _mysekaiOtherPlayerRoomEntryModel;

		private bool _layoutSyncStarted;

		private global::System.Collections.IEnumerator _postChatLogEveryTenSeconds;

		private int SEND_CHAT_LOG_INTERVAL = 10;

		private const float TRANSITION_SAFE_DESTROY_DELAY_TIME = 120f;

		private global::Sekai.ConnectingSubWindowDialog _changeLayoutSubWindowDialog;

		private readonly global::System.Collections.Generic.Queue<global::System.Func<global::Cysharp.Threading.Tasks.UniTask>> _layoutUpdateTaskQueue = new global::System.Collections.Generic.Queue<global::System.Func<global::Cysharp.Threading.Tasks.UniTask>>();

		private bool _isProcessingLayoutUpdateTasks;

		private PostHousingExhibitionService _postHousingExhibitionService = new PostHousingExhibitionService();

		public MysekaiOtherPlayerRoomEntryModel MysekaiOtherPlayerRoomEntryModel => _mysekaiOtherPlayerRoomEntryModel;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout> UserMysekaiSiteHousingLayouts => _mysekaiOtherPlayerRoomEntryModel?.UserMysekaiSiteHousingLayouts;

		public int MysekaiRank => _mysekaiOtherPlayerRoomEntryModel?.MysekaiRank ?? 0;

		public string MysekaiUserName => _mysekaiOtherPlayerRoomEntryModel?.MysekaiUserName;

		public global::Sekai.ApiData.UserMysekaiGate UserMysekaiGateData => _mysekaiOtherPlayerRoomEntryModel?.UserMysekaiGateData;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> UserMysekaiMusicPlayFixtureSettings => _mysekaiOtherPlayerRoomEntryModel?.UserMysekaiMusicPlayFixtureSettings;

		public int MysekaiHousingExhibitionId => _mysekaiOtherPlayerRoomEntryModel.MysekaiHousingExhibitionId;

		

		public bool LayoutSyncStarted
		{
			get
			{
				return _layoutSyncStarted;
			}
			set
			{
				_layoutSyncStarted = value;
			}
		}

		public static bool IsExhibitionMode()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance == null)
			{
				return false;
			}
			global::Sekai.MysekaiBootData bootData = SceneMysekai.BootData;
			if (bootData == null)
			{
				return false;
			}
			if (bootData.IsExhibitionMode)
			{
				return true;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasUserMysekaiReleaseElement(global::Sekai.MysekaiReleaseElementType.mysekai_random_visit))
			{
				return false;
			}
			return SceneMysekai.BootData.VisitType == global::Sekai.MysekaiVisitType.random;
		}

		

		public void Setup(bool isOffline = false)
		{
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Setup(isOffline);
			SetupRoom();
			SetupHUDCallBack();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OnRejoinCompleted = OnRejoinCompleted;
			StartStatusKeeper();
		}

		

		public void SetupRoom()
		{
			global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
			global::Sekai.Mysekai.Multi.RoomBase roomBase = ((room == null) ? null : (room as global::Sekai.Mysekai.Multi.RoomBase));
			roomBase.OnPlayerChangeActionState = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnPlayerChangeActionState;
			roomBase.OnPlayerChangeActionSubState = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnPlayerChangeActionSubState;
			roomBase.OnChangePlayerStatusIconType = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnChangePlayerStatusIconType;
			roomBase.OnPlayerChangePlace = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnPlayerChangePlace;
			roomBase.OnPlayerChangeAvatar = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnPlayerChangeAvatar;
			roomBase.OnUpdateAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnUpdateAvatarMotion;
			roomBase.OnAvatarInstantiated = OnAvatarInstantiate;
			roomBase.OnPlayerDestroyed = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnDestroyedPlayer;
			roomBase.OnPlayerRestored = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnRestorePlayer;
			roomBase.OnReceiveStamp = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnReceiveStamp;
			roomBase.OnReceiveNPCStateChanges = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReveiveNPCStateChanges;
			roomBase.OnReceiveNPCTalkDataChanges = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReceiveNPCTalkDataChanges;
			roomBase.OnReceiveNPCAITalkData = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReceiveNPCAITalkData;
			roomBase.OnReceiveNPCFixtureTimelineOcuured = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReceiveNPCFixtureTimelineOccured;
			roomBase.OnReceiveNPCFixtureTimelineEndOcuured = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReceiveNPCFixtureTimelineEndOccured;
			roomBase.OnReceivePlayerFixtureTimelineOcuured = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnReceivePlayerFixtureTimelineOccured;
			roomBase.OnReceivePlayerFixtureTimelineEndOcuured = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnReceivePlayerFixtureTimelineEndOccured;
			roomBase.OnReceivePlayerFixtureGimmickOcuured = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnReceivePlayerFixtureGimmickOccured;
			roomBase.OnReceivePhotoModeTripodSyncData = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnReceiveMysekaiPhotoModeTripodSyncData;
			roomBase.OnReceiveChat = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnReceiveChat;
			roomBase.OnUpdatedMysekaiSiteLayout = OnUpdatedMysekaiSiteLayout;
			roomBase.OnBGMChange = OnBGMChange;
			roomBase.OnReceiveNpcSpawnFlagsPayload = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReceiveNpcSpawnFlagsPayload;
			roomBase.OnNPCTalkRequest = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnMessageReceiveNPCTalkRequest;
			roomBase.OnNPCTalkEndRequest = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnMessageReceiveNPCTalkEndRequest;
			roomBase.OnNPCTalkResponse = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnMessageReceiveNPCTalkResponse;
			roomBase.OnUseRoomDoor = OnUseRoomDoor;
			roomBase.OnNPCFixtureTimelineCancelOccured = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnReceiveNPCFixtureTimelineCancelOccured;
			roomBase.OnVisibleAvatarChange = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnVisibleAvatarChange;
		}

		public void SetupMultiUI(global::Sekai.ScreenLayerMysekaiMultiplayUI layerUI)
		{
			layerUI.OnEmoteAction = SetEmote;
			layerUI.OnStampAction = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SendStamp;
			layerUI.OnSpeak = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SendChat;
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				_postChatLogEveryTenSeconds = PostChatLogEveryTenSeconds();
				StartCoroutine(_postChatLogEveryTenSeconds);
			}
		}

		public void SetupHUDCallBack()
		{
			global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).OnUpdateBlockList = ChangeBlockStatus;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> CreatePlayerAsync(global::System.Threading.CancellationToken ct)
		{
			return await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.CreatePlayerAsync(ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdatedMysekaiSiteLayout(int mysekaiSiteId, global::System.Action OnFinish = null)
		{
			bool finished = false;
			if (await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _layoutSyncStarted, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow() || global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId == long.Parse(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId))
			{
				return;
			}
			global::System.Action action2 = default;
			global::Sekai.ColorFader colorFader = global::Sekai.UIUtility.PlayMysekaiTransition(() =>
			{
				global::System.Action action = action2;
				MysekaiMultiplayController mysekaiMultiplayController = this;
				int mysekaiSiteId2 = mysekaiSiteId;
				if (action == null)
				{
					action = (action2 = () =>
					{
						global::System.Action action3 = OnFinish;
						finished = true;
						action3?.Invoke();
					});
				}
				mysekaiMultiplayController.UpdatedMysekaiSiteLayoutInternal(mysekaiSiteId2, action).Forget();
			}, 120f);
			if (_changeLayoutSubWindowDialog != null)
			{
				_changeLayoutSubWindowDialog.Close();
				_changeLayoutSubWindowDialog = null;
			}
			_changeLayoutSubWindowDialog = global::Sekai.ScreenManager.Instance.InstantiateDialog<global::Sekai.ConnectingSubWindowDialog>(global::Sekai.DialogType.ConnectingSubWindowDialog, colorFader.transform);
			_changeLayoutSubWindowDialog.Initialize(global::Sekai.WordingManager.Get("MSG_LAYOUT_UPDATE"), null, allowCloseExternal: false);
			_changeLayoutSubWindowDialog.Setup(null);
			_changeLayoutSubWindowDialog.Open();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => finished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		private void OnUpdatedMysekaiSiteLayout(int mysekaiSiteId)
		{
			_layoutUpdateTaskQueue.Enqueue(() => UpdatedMysekaiSiteLayout(mysekaiSiteId));
			if (!_isProcessingLayoutUpdateTasks)
			{
				ProcessLayoutUpdateTasksSequentially().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid ProcessLayoutUpdateTasksSequentially()
		{
			_isProcessingLayoutUpdateTasks = true;
			if (!(await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _layoutSyncStarted, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow()))
			{
				while (true)
				{
					global::System.Collections.Generic.Queue<global::System.Func<global::Cysharp.Threading.Tasks.UniTask>> layoutUpdateTaskQueue = _layoutUpdateTaskQueue;
					if (layoutUpdateTaskQueue.Count <= 0)
					{
						break;
					}
					await layoutUpdateTaskQueue.Dequeue()();
				}
			}
			_isProcessingLayoutUpdateTasks = false;
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdatedMysekaiSiteLayoutInternal(int mysekaiSiteId, global::System.Action onFinish)
		{
			await ExecutePostUserMysekaiRoomApi();
			if (mysekaiSiteId == ALL_LAYOUT_SYNC_ID)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ISiteController> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.ISiteController>)global::Sekai.Mysekai.Site.SiteManager.Instance.GetSiteControllerAll();
				foreach (ISiteController item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.ISiteController>)list)
				{
					item.SiteView.RemoveFixtureAll();
					item.SiteModel.ClearAllTileData();
				}
				foreach (ISiteController item2 in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.ISiteController>)list)
				{
					await item2.UpdateSite();
				}
			}
			else
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(mysekaiSiteId);
				if (!global::CP.GameObjectUtility.IsNull(site))
				{
					await site.UpdateSite();
				}
			}
			if (_changeLayoutSubWindowDialog != null)
			{
				_changeLayoutSubWindowDialog.Close();
				_changeLayoutSubWindowDialog = null;
			}
			MysekaiTransitioner.SafeFinish(onFinish, 0f);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteEntryMysekaiRoomApi()
		{
			if (IsExhibitionMode())
			{
				await ExecutePostHousingExhibitionVisitApi();
			}
			else
			{
				await ExecutePostUserMysekaiRoomApi();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecutePostUserMysekaiRoomApi()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			global::Sekai.Api.PostUserMysekaiRoomApi caller = new global::Sekai.Api.PostUserMysekaiRoomApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, long.Parse(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId), SceneMysekai.BootData.VisitType.ToString());
			global::Sekai.APICoreParam param = global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiRoomEntryResponse> res) =>
			{
				if (res.Result.State == global::Sekai.APIState.SuccessComplete)
				{
					MysekaiMissionUtility.SetNoticeWait(isWait: true);
					_mysekaiOtherPlayerRoomEntryModel = new MysekaiOtherPlayerRoomEntryModel(res.Response);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendChangeRoomBGM();
					global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(res.Response.updatedResources);
				}
			}, () =>
			{
				global::Sekai.UIUtility.DestroyLiveTransition();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Disconnect();
				SceneMysekai.BootData = null;
				
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OpenErrorDialog();
			}, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingAPI(param.ApiID), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecutePostHousingExhibitionVisitApi()
		{
			global::Sekai.MysekaiBootData bootData = SceneMysekai.BootData;
			switch (bootData.VisitType)
			{
			case global::Sekai.MysekaiVisitType.id_search:
			{
				int housingExhibitionId = bootData.HousingExhibitionId;
				await _postHousingExhibitionService.SendIdSearchVisitApi(housingExhibitionId, OnFinishHousingExhibitionEntryApi, OnInterruptionHousingExhibitionEntryApi);
				break;
			}
			case global::Sekai.MysekaiVisitType.random:
				await _postHousingExhibitionService.SendRandomVisitApi(OnFinishHousingExhibitionEntryApi, OnInterruptionHousingExhibitionEntryApi);
				break;
			}
		}

		private void OnFinishHousingExhibitionEntryApi(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse> apicore)
		{
			if (apicore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				MysekaiMissionUtility.SetNoticeWait(isWait: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apicore.Response.updatedResources);
				_mysekaiOtherPlayerRoomEntryModel = new MysekaiOtherPlayerRoomEntryModel(apicore.Response);
			}
			else
			{
				global::Sekai.UIUtility.DestroyLiveTransition();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OpenErrorDialog();
			}
		}

		private void OnInterruptionHousingExhibitionEntryApi()
		{
			SceneMysekai.BootData = null;
			
			global::Sekai.UIUtility.DestroyLiveTransition();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.OpenErrorDialog();
		}

		public void SetEmote(int actionId)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == PlayerActionState.Idle)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerActionState(PlayerActionState.Emote);
				global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(actionId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.AvatarMotion.Set(masterAvatarMotion);
			}
		}

		public void SetIdleEmote()
		{
			global::Sekai.MasterAvatarMotion mysekaiIdleMotion = global::Sekai.Avatar.AvatarConfig.MysekaiIdleMotion;
			if (mysekaiIdleMotion != null)
			{
				SetEmote(mysekaiIdleMotion.id);
			}
		}

		public void OnAvatarInstantiate(global::CP.Realtime.NetworkObject nobj, global::UnityEngine.GameObject go)
		{
			if (nobj.objectType != 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.OnInstantiateNPC(nobj, go).Forget();
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.InstantiatePlayer(nobj, go).Forget();
			}
		}

		public void ChangeBlockStatus(long userId)
		{
			PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(((long)userId).ToString());
			if (!global::CP.GameObjectUtility.IsNull(playerAvatarPresenter))
			{
				playerAvatarPresenter.UpdatePlayerNameText();
			}
			global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI).ChatWindow.UpdateContent();
		}

		private void StartStatusKeeper()
		{
			bool flag = global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner();
			
		}

		protected override void OnDestroy()
		{
			
			global::System.Collections.IEnumerator postChatLogEveryTenSeconds = _postChatLogEveryTenSeconds;
			if (postChatLogEveryTenSeconds != null)
			{
				StopCoroutine(postChatLogEveryTenSeconds);
			}
		}

		private void OnRejoinCompleted()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.ExistsPlayer())
			{
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value);
				if (masterMysekaiSite != null)
				{
					UpdatedMysekaiSiteLayout(masterMysekaiSite.id, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SyncOtherPlayerFixtureTimelineOccured).Forget();
				}
				else
				{
					global::CP.LogUtility.LogError($"サイトマスタが取得できませんでした。SiteType={(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value)}");
				}
			}
			else
			{
				CreatePlayerAsync(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		private global::System.Collections.IEnumerator PostChatLogEveryTenSeconds()
		{
			int sendedChatIndex = 0;
			while (true)
			{
				yield return new global::UnityEngine.WaitForSeconds(SEND_CHAT_LOG_INTERVAL);
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> logsFromIndexToEnd = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.ChatLogManager>.Instance.GetLogsFromIndexToEnd(sendedChatIndex);
				int count = logsFromIndexToEnd.Count;
				if (count == 0)
				{
					continue;
				}
				int num = sendedChatIndex;
				if (count + -1 >= num)
				{
					sendedChatIndex = num + (count + -1);
					if (this is null)
					{
						break;
					}
					yield return PostUserMysekaiRoomChatApi(logsFromIndexToEnd);
				}
			}
			throw new global::System.NullReferenceException();
		}

		private global::System.Collections.IEnumerator PostUserMysekaiRoomChatApi(global::System.Collections.Generic.List<global::Sekai.ApiData.UserReportChat> chatLog)
		{
			long userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			long mysekaiOwnerUserId = long.Parse(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId);
			global::Sekai.ApiData.UserMysekaiChatLogRequest userMysekaiChatLogRequest = new global::Sekai.ApiData.UserMysekaiChatLogRequest();
			userMysekaiChatLogRequest.roomId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.RoomId;
			userMysekaiChatLogRequest.userMysekaiChatMessages = chatLog.Select((global::Sekai.ApiData.UserReportChat c) => new global::Sekai.ApiData.UserMysekaiChatMessage
			{
				postedUserId = c.postedUserId,
				postedUserName = c.postedUserName,
				postedMessage = c.postedMessage,
				postedAt = c.postedAt
			}).ToList();
			global::Sekai.Api.PostUserMysekaiRoomChatApi caller = new global::Sekai.Api.PostUserMysekaiRoomChatApi(userId, mysekaiOwnerUserId, userMysekaiChatLogRequest);
			global::Sekai.APICoreParam param = global::Sekai.APIExecutor.Instance.Execute(caller, null, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			yield return new global::UnityEngine.WaitWhile(() => global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.IsExecutingAPI(param.ApiID));
		}

		private void OnBGMChange(global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSettingList mysekaiMusicPlayFixtureSettingList)
		{
			if (mysekaiMusicPlayFixtureSettingList.SettingList != null)
			{
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
				MysekaiBGMManager mysekaiBGMManager = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance;
				int id = masterMysekaiSite.id;
				mysekaiBGMManager.PlayBGMAsync(id, SiteEnvironmentUtility.GetSiteEnvironmentId(id)).Forget();
				SetMusicPlayFixtureSettingList(mysekaiMusicPlayFixtureSettingList.SettingList);
			}
		}

		private void SetMusicPlayFixtureSettingList(global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting> mysekaiMusicPlayFixtureSettings)
		{
			MysekaiOtherPlayerRoomEntryModel mysekaiOtherPlayerRoomEntryModel = _mysekaiOtherPlayerRoomEntryModel;
			if (mysekaiOtherPlayerRoomEntryModel != null && mysekaiOtherPlayerRoomEntryModel.UserMysekaiMusicPlayFixtureSettings != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> userMysekaiMusicPlayFixtureSettings = mysekaiMusicPlayFixtureSettings.Select((global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting m) => new global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting
				{
					mysekaiMusicRecordId = m.mysekaiMusicRecordId,
					musicVocalId = m.musicVocalId,
					mysekaiSiteId = m.mysekaiSiteId,
					isInstrumental = m.isInstrumental
				}).ToList();
				_mysekaiOtherPlayerRoomEntryModel.SetUserMysekaiMusicPlayFixtureSettings(userMysekaiMusicPlayFixtureSettings);
			}
		}

		public void ChangeVisitType(global::Sekai.MysekaiRoomAcceptUserType mysekaiRoomAcceptUserType)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiRoomAcceptUserType() != mysekaiRoomAcceptUserType)
			{
				global::Sekai.ApiData.UserMysekaiVisitSettingRequest userMysekaiVisitSettingRequest = new global::Sekai.ApiData.UserMysekaiVisitSettingRequest();
				userMysekaiVisitSettingRequest.mysekaiRoomAcceptUserType = mysekaiRoomAcceptUserType.ToString();
				userMysekaiVisitSettingRequest.roomId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.RoomId;
				userMysekaiVisitSettingRequest.kickoutTargetUserIds = GetKickoutTargetUserIds(mysekaiRoomAcceptUserType);
				global::Sekai.Api.PostUserMysekaiVisitSettingApi caller = new global::Sekai.Api.PostUserMysekaiVisitSettingApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, userMysekaiVisitSettingRequest);
				global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, null, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Restart);
			}
		}

		public void OnUseRoomDoor(global::Sekai.Mysekai.Multi.UseRoomDoorPayload payload)
		{
			string text = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId.ToString();
			if (!(payload.userId == text))
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(payload.siteId);
				if (site != null && site.SiteModel.SiteType == global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)
				{
					RoomController room = site.SiteView.Room;
					(payload.isOpen ? room.OpenDoorAsync(default) : room.CloseDoorAsync()).Forget();
				}
			}
		}

		private global::System.Collections.Generic.List<long> GetKickoutTargetUserIds(global::Sekai.MysekaiRoomAcceptUserType mysekaiRoomAcceptUserType)
		{
			global::System.Collections.Generic.List<long> kickoutTargetUserIds = new global::System.Collections.Generic.List<long>();
			(from p in (global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList
				where !p.AudienceAvatarInfo.IsMine
				select p.UserId).ToList().ForEach((string userId) =>
			{
				bool flag = long.TryParse(userId, out var result);
				if (result != 0L)
				{
					switch (mysekaiRoomAcceptUserType)
					{
					case global::Sekai.MysekaiRoomAcceptUserType.friend_only:
						// SekaiMS: no friend list, so nobody else counts as a friend.
						kickoutTargetUserIds.Add(result);
						break;
					case global::Sekai.MysekaiRoomAcceptUserType.reject:
						kickoutTargetUserIds.Add(result);
						break;
					}
				}
			});
			return kickoutTargetUserIds;
		}

		public static bool IsVisiting()
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.ExistsInstance;
			if (flag)
			{
				flag = !global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner();
			}
			return flag;
		}

		public void Dispose()
		{
			global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
			if (room != null)
			{
				if (!(room is global::Sekai.Mysekai.Multi.RoomBase))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.RemoveContext(MysekaiContextType.HousingCompetition);
					return;
				}
				(room as global::Sekai.Mysekai.Multi.RoomBase).ClearCallbacks();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.RemoveContext(MysekaiContextType.HousingCompetition);
		}
	}
}
