using System;
using System.Linq;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Extensions;

using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	public class MysekaiMultiplayRoomController : global::Sekai.Mysekai.MysekaiSingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>
	{
		private const float SUSPEND_TERMINATE_CHECK_TIME = 30f;

		private const int TERMINATE_RECONNECT_COUNT = 3;

		private const float TERMINATE_RECONNECT_INTERVAL = 2f;

		private const float TimeoutSec = 120f;

		private RoomBase room;

		private global::Sekai.MultiplayCore core;

		private global::Sekai.ReconnectSubWindowDialog reconnectSubWindowDialog;

		public global::System.Threading.CancellationTokenSource rejoinCancellationToken;

		private global::System.Threading.CancellationTokenSource _repeatMysekaiOwnerCheckCancellationToken;

		private bool _hasDisconnectedMyself;

		private bool _startedRoomMigrationAPI;

		private MultiRoomMatchingOrganizer.RejoinStatus rejoinStatus;

		private readonly float[] _forceTerminateTimes = new float[3];

		private int _terminateListIndex;

		private float _foregroundTime = -30f;

		public global::System.Action OnError { get; set; }

		public global::System.Action OnRejoinCompleted { get; set; }

		public static bool Exsits => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance != null;

		public global::Sekai.MultiplayCore Core => core;

		public IMysekaiRoom Room
		{
			get
			{
				RoomBase roomBase = room;
				IMysekaiRoom mysekaiRoom;
				if (roomBase != null)
				{
					mysekaiRoom = roomBase as IMysekaiRoom;
					if (mysekaiRoom == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					mysekaiRoom = null;
				}
				return mysekaiRoom;
			}
		}

		public void Setup(bool isOffline = false)
		{
			_hasDisconnectedMyself = false;
			rejoinStatus = MultiRoomMatchingOrganizer.RejoinStatus.None;
			SetupForceTermination();
			SetCoreCallback();
			CreateRoom(isOffline);
		}

		private void SetCoreCallback()
		{
			core = global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance;
			core.OnConnected = OnConnected;
			core.OnConnectFailed = OnConnectFailed;
			core.OnDisconnected = OnDisconnected;
			core.OnErrorDisconnected = OnErrorDisconnected;
			core.OnException = OnException;
			core.OnOffline = OnOffline;
			core.OnErrorForceTermination = OnErrorForceTermination;
		}

		private void SetupForceTermination()
		{
			float[] forceTerminateTimes = _forceTerminateTimes;
			int num = forceTerminateTimes.Length;
			if ((long)((ulong)(uint)num << 32) < 1L)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				forceTerminateTimes[(nint)num2] = float.MaxValue;
				if (num2 + 1L >= num)
				{
					break;
				}
				num2++;
			}
		}

		private void CreateRoom(bool isOffline)
		{
			if (isOffline)
			{
				OfflineMysekaiRoom offlineMysekaiRoom = new OfflineMysekaiRoom();
				offlineMysekaiRoom.SetupMysekaiOwnerId(GetMysekaiOwnerId());
				room = offlineMysekaiRoom;
			}
			else
			{
				OnlineMysekaiRoom nextRoom = (OnlineMysekaiRoom)(room = new OnlineMysekaiRoom());
				core.TakeOverRoomModule(nextRoom);
				room.EnableNetworkObjectInstantiated = true;
			}
		}

		private string GetMysekaiOwnerId()
		{
			RoomBase roomBase = room;
			if (roomBase != null && !roomBase.MysekaiOwnerId.IsNullOrEmpty())
			{
				return room.MysekaiOwnerId;
			}
			{
				if (!global::Sekai.Mysekai.MysekaiMultiplayController.IsExhibitionMode())
				{
					bool isTutorial = global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial;
					global::Sekai.UserDataManager userDataManager = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
					if (!isTutorial)
					{
						if (!userDataManager.MysekaiOwnerIdWhenEnabled)
						{
							return string.Empty;
						}
						return global::Sekai.Mysekai.SceneMysekai.BootData.EnabledMysekaiOwnerId.ToString();
					}
					return userDataManager.Information.UserId.ToString();
				}
				return string.Empty;
			}
			
		}

		private void OnConnected()
		{
			MultiRoomMatchingOrganizer.RejoinStatus rejoinStatus = this.rejoinStatus;
			if (rejoinStatus == MultiRoomMatchingOrganizer.RejoinStatus.None)
			{
				CancelRepeatMysekaiOwnerJoinCheck();
				ShowLoading(showsLoading: false);
				rejoinStatus = this.rejoinStatus;
			}
			if (rejoinStatus == MultiRoomMatchingOrganizer.RejoinStatus.Connecting)
			{
				RoomBase roomBase = room;
				this.rejoinStatus = MultiRoomMatchingOrganizer.RejoinStatus.Joining;
				roomBase.Rejoin();
			}
		}

		private void OnConnectFailed()
		{
			CancelRepeatMysekaiOwnerJoinCheck();
			DisconnectAndShowsErrorDialog();
			ShowLoading(showsLoading: false);
		}

		private void OnDisconnected()
		{
			if (_hasDisconnectedMyself)
			{
				CancelRepeatMysekaiOwnerJoinCheck();
				return;
			}
			ShowLoading(showsLoading: false);
			StartRejoin();
		}

		private void OnErrorDisconnected()
		{
			OnError?.Invoke();
			ShowLoading(showsLoading: false);
			StartRejoin();
		}

		private void OnException(global::CP.Realtime.MultiplayCoreConst.ExceptionStatus status)
		{
			if (status != global::CP.Realtime.MultiplayCoreConst.ExceptionStatus.NetworkError)
			{
				CancelRepeatMysekaiOwnerJoinCheck();
			}
			core.ForceShutdown();
			OnErrorDisconnected();
			ShowLoading(showsLoading: false);
		}

		private void OnOffline()
		{
			CancelRepeatMysekaiOwnerJoinCheck();
			if (room.MyPlayer.IsMasterClient && !room.IsRoomMigration && !_startedRoomMigrationAPI)
			{
				ExecuteRoomMigration();
			}
		}

		private void OnErrorForceTermination()
		{
			MultiRoomMatchingOrganizer.RejoinStatus rejoinStatus = this.rejoinStatus;
			if (rejoinStatus != MultiRoomMatchingOrganizer.RejoinStatus.Failed && rejoinStatus != MultiRoomMatchingOrganizer.RejoinStatus.None)
			{
				return;
			}
			if (global::UnityEngine.Time.realtimeSinceStartup - _foregroundTime > 30f)
			{
				bool flag = TryDisconnectCore();
				Room.DestroySpawnedNetworkObjectByOtherUser();
				CreateRoom(isOffline: true);
				ShowLoading(showsLoading: false);
				return;
			}
			_forceTerminateTimes[_terminateListIndex] = global::UnityEngine.Time.realtimeSinceStartup;
			int terminateListIndex = _terminateListIndex;
			int num = terminateListIndex + 1;
			num -= ((int)((ulong)(num * 1431655766L) >> 32) + (int)((ulong)(num * 1431655766L) >> 63)) * 3;
			float[] forceTerminateTimes = _forceTerminateTimes;
			_terminateListIndex = num;
			int num2 = forceTerminateTimes.Length;
			float num14;
			if (num2 + -1 >= 1)
			{
				sbyte b = 0;
				int num3 = 0;
				float num4 = 0f;
				float num12;
				float num13;
				while (true)
				{
					int num5 = terminateListIndex + 1;
					long num6 = num5 * 1431655766L;
					long num7 = (long)((ulong)num6 >> 32);
					num6 = (long)((ulong)num6 >> 63);
					int num8 = num5 - ((int)num7 + (int)num6) * 3 + num3;
					long num9 = num8 * 1431655766L;
					long num10 = (long)((ulong)num9 >> 32);
					num9 = (long)((ulong)num9 >> 63);
					num8 -= ((int)num10 + (int)num9) * 3;
					long num11 = (sbyte)(byte)((byte)((byte)((byte)((byte)((byte)(terminateListIndex & 0xFF) + (byte)1) - (byte)((byte)((byte)(num7 & 0xFFL) + (byte)num6) * (byte)3)) + (byte)b) - (byte)((byte)((byte)(num10 & 0xFFL) + (byte)num9) * (byte)3)) + (byte)1) * 1431655766L;
					if ((uint)(sbyte)(byte)((byte)((byte)((byte)((byte)((byte)((byte)(terminateListIndex & 0xFF) + (byte)1) - (byte)((byte)((byte)(num7 & 0xFFL) + (byte)num6) * (byte)3)) + (byte)b) - (byte)((byte)((byte)(num10 & 0xFFL) + (byte)num9) * (byte)3)) + (byte)1) - (byte)((byte)((byte)(((ulong)num11 >> 32) & 0xFFL) + (byte)((ulong)num11 >> 63)) * (byte)3)) >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num8 >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num12 = forceTerminateTimes[(sbyte)(byte)((byte)((byte)((byte)((byte)((byte)((byte)(terminateListIndex & 0xFF) + (byte)1) - (byte)((byte)((byte)(num7 & 0xFFL) + (byte)num6) * (byte)3)) + (byte)b) - (byte)((byte)((byte)(num10 & 0xFFL) + (byte)num9) * (byte)3)) + (byte)1) - (byte)((byte)((byte)(((ulong)num11 >> 32) & 0xFFL) + (byte)((ulong)num11 >> 63)) * (byte)3))];
					num13 = forceTerminateTimes[num8];
					if (num3 + 1 >= num2 + -1)
					{
						break;
					}
					b = (sbyte)((byte)b + (byte)1);
					num3++;
					num4 += num12 - num13;
				}
				num14 = num4 + (num12 - num13);
			}
			else
			{
				num14 = 0f;
			}
			if (!(num14 < 0f) && num14 <= 2f)
			{
				global::CP.LogUtility.LogError(global::CP.LogReportType.Diarkis, "Terminate復帰処理:一定期間内のForceTerminate By Server回数が規定に達したため、再接続を行う");
				bool flag2 = TryDisconnectCore();
				ShowLoading(showsLoading: false);
				StartRejoin();
			}
		}

		private void ExecuteRoomMigration()
		{
			RoomBase roomBase = room;
			_startedRoomMigrationAPI = true;
			if (!roomBase.MyPlayer.IsMasterClient)
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiRoomMigrateRequest userMysekaiRoomMigrateRequest = new global::Sekai.ApiData.UserMysekaiRoomMigrateRequest();
			userMysekaiRoomMigrateRequest.roomId = room.RoomId;
			global::Sekai.Api.PostUserMysekaiRoomMigrateApi caller = new global::Sekai.Api.PostUserMysekaiRoomMigrateApi(mysekaiOwnerUserId: long.Parse(room.MysekaiOwnerId), userId: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, userMysekaiRoomMigrateRequest: userMysekaiRoomMigrateRequest);
			global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomMigrateRequest, global::Sekai.ApiData.UserMysekaiRoomMigrateResponse> res) =>
			{
				if (res.Result.State == global::Sekai.APIState.SuccessComplete)
				{
					_startedRoomMigrationAPI = false;
					Room.SendMysekaiRoomMigrate(res.Response.roomId);
				}
			}, () =>
			{
				Disconnect();
				OpenErrorDialog();
			}, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
		}

		public void Disconnect(global::System.Action onLeave = null)
		{
			_hasDisconnectedMyself = true;
			StopRejoin();
			CancelRepeatMysekaiOwnerJoinCheck();
			bool flag = TryDisconnectCore();
			if (onLeave != null && flag)
			{
				onLeave();
			}
		}

		private bool TryDisconnectCore()
		{
			bool flag = core == null;
			if (!flag)
			{
				core.Disconnect();
			}
			return !flag;
		}

		private void StartRejoin()
		{
			if (!(this == null) && !(gameObject == null) && !_hasDisconnectedMyself)
			{
				StopRejoin();
				rejoinCancellationToken = new global::System.Threading.CancellationTokenSource();
				Rejoin().Forget();
			}
		}

		private void StopRejoin()
		{
			if (!(this == null) && !(gameObject == null))
			{
				rejoinCancellationToken?.Cancel();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Rejoin()
		{
			if (CP.Realtime.Room.RoomIdIsValid(room.LastRoomId))
			{
				room.OnRejoin = OnRejoinRoom;
				room.OnRejoinFailed = OnRejoinRoomFailed;
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.5), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, rejoinCancellationToken.Token);
				global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable);
				if (await global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(120.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, rejoinCancellationToken.Token)) != 0)
				{
					rejoinStatus = MultiRoomMatchingOrganizer.RejoinStatus.None;
					Room.DestroySpawnedNetworkObjectByOtherUser();
					StopRejoin();
					CreateRoom(isOffline: true);
					return;
				}
				ShowLoading(showsLoading: true);
				global::Sekai.Mysekai.PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player != null && player.CurrentState == global::Sekai.Mysekai.PlayerActionState.UseTimelineFixture)
				{
					player.ActionData.SetInterceptFlag(flag: true);
					player.ChangeState(global::Sekai.Mysekai.PlayerActionState.Idle);
				}
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, rejoinCancellationToken.Token);
				rejoinStatus = MultiRoomMatchingOrganizer.RejoinStatus.Connecting;
				core.Connect(global::Sekai.MultiplayCore.ServerType.mysekai, (bool isSuccess) =>
				{
					if (!isSuccess)
					{
						rejoinStatus = MultiRoomMatchingOrganizer.RejoinStatus.Failed;
					}
				}, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("svl_connection_timeout"));
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)rejoinStatus >> 1 << 1 == 4, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, rejoinCancellationToken.Token);
				if (core.InRoom && rejoinStatus == MultiRoomMatchingOrganizer.RejoinStatus.Joined)
				{
					StopRejoin();
					global::Sekai.Mysekai.PlayerAvatarPresenter player2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
					if (player2 != null)
					{
						global::Sekai.Mysekai.MysekaiAudienceAvatarInfo audienceAvatarInfo = player2.AudienceAvatarInfo;
						if (audienceAvatarInfo != null && audienceAvatarInfo.PlayerStatusIconType != null)
						{
							Room.SendPlayerStatusIconType(player2.AudienceAvatarInfo.PlayerStatusIconType.Value);
						}
					}
					if (room.Players.Keys.All((string id) => id != room.MysekaiOwnerId))
					{
						JoinMysekai().Forget();
					}
				}
				else
				{
					ShowLoading(showsLoading: false);
					StopRejoin();
					Room.DestroySpawnedNetworkObjectByOtherUser();
					CreateRoom(isOffline: true);
				}
			}
			else
			{
				DisconnectAndShowsErrorDialog();
			}
		}

		private void OnRejoinRoom()
		{
			ShowLoading(showsLoading: false);
			RoomBase roomBase = room;
			rejoinStatus = MultiRoomMatchingOrganizer.RejoinStatus.Joined;
			roomBase.EnableNetworkObjectInstantiated = true;
			OnRejoinCompleted?.Invoke();
		}

		private void OnRejoinRoomFailed()
		{
			ShowLoading(showsLoading: false);
			rejoinStatus = MultiRoomMatchingOrganizer.RejoinStatus.Failed;
		}

		private void DisconnectAndShowsErrorDialog()
		{
			StopRejoin();
			Disconnect();
			OpenErrorDialog();
		}

		private void ShowLoading(bool showsLoading)
		{
			global::Sekai.Mysekai.MysekaiUtility.EnableGestureLayer(!showsLoading);
			global::Sekai.Mysekai.MysekaiUtility.EnableJoyStick(!showsLoading);
			global::Sekai.ScreenManager screenManager = global::Sekai.ScreenManager.Instance;
			if (showsLoading)
			{
				screenManager.DisableTapScreen(this);
				global::Sekai.ScreenManager.Instance.ShowNetworkIndicatorScreen(this);
			}
			else
			{
				screenManager.EnableTapScreen(this);
				global::Sekai.ScreenManager.Instance.ReleaseNetworkIndicatorScreen(this);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask RepeatMysekaiOwnerJoinCheckWithInterval()
		{
			_repeatMysekaiOwnerCheckCancellationToken = new global::System.Threading.CancellationTokenSource();
			global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => room.Players.Keys.Contains(room.MysekaiOwnerId), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _repeatMysekaiOwnerCheckCancellationToken.Token);
			if (await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(global::Sekai.ClientConfig.Mysekai.GuestLeaveTimer), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _repeatMysekaiOwnerCheckCancellationToken.Token), uniTask) == 0)
			{
				JoinMysekai().Forget();
			}
		}

		private void CancelRepeatMysekaiOwnerJoinCheck()
		{
			global::System.Threading.CancellationTokenSource repeatMysekaiOwnerCheckCancellationToken = _repeatMysekaiOwnerCheckCancellationToken;
			if (repeatMysekaiOwnerCheckCancellationToken != null)
			{
				repeatMysekaiOwnerCheckCancellationToken.Cancel();
				global::System.Threading.CancellationTokenSource repeatMysekaiOwnerCheckCancellationToken2 = _repeatMysekaiOwnerCheckCancellationToken;
				if (repeatMysekaiOwnerCheckCancellationToken2 == null)
				{
					_repeatMysekaiOwnerCheckCancellationToken = null;
					return;
				}
				repeatMysekaiOwnerCheckCancellationToken2.Dispose();
			}
			_repeatMysekaiOwnerCheckCancellationToken = null;
		}

		public async global::Cysharp.Threading.Tasks.UniTask JoinMysekai()
		{
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				await global::Sekai.Mysekai.MysekaiUtility.JoinSelectMysekai(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, null, OpenErrorDialog, MultiRoomMatchingOrganizer.Mode.Multi, global::Sekai.MysekaiVisitType.id_search);
			}
			else
			{
				OpenErrorDialog();
			}
		}

		public void OpenErrorDialog()
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_ERROR_TO_HOME", "WORD_OK", global::Sekai.Mysekai.MysekaiUtility.TransitionToOutGame, global::Sekai.DisplayLayerType.Layer_Overlay);
		}

		protected override void OnDestroy()
		{
			CancelRepeatMysekaiOwnerJoinCheck();
			base.OnDestroy();
		}

		public static bool IsOwner()
		{
			if (!(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance == null))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance == null)
				{
					global::CP.LogUtility.LogError("解放済みのマルチルームInstanceを参照しました");
					return false;
				}
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room == null)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId.ToString() == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId;
			}
			global::CP.LogUtility.LogError("解放済みのUserAccountManager.Instanceを参照しました");
			return false;
		}

		public async global::Cysharp.Threading.Tasks.UniTaskVoid DestroySpawnedNPC(global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.ShowAllNPCWarpEffect(token);
			if (token.IsCancellationRequested)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((global::Sekai.Mysekai.NPCAvatarPresenter x) =>
				{
					x.Show();
				});
			}
			else
			{
				DestroySpawnedNpcImmediately();
			}
		}

		public void DestroySpawnedNpcImmediately()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.CurrentState == global::Sekai.Mysekai.PlayerActionState.Talk && global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiTalk))
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.Mysekai.ScreenLayerMysekaiTalk>(global::Sekai.MenuScreenType.MysekaiTalk).SkipEvent?.Invoke();
			}
			Room.SendNpcSpawnFlagsPayload(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Select((global::Sekai.Mysekai.NPCAvatarPresenter npc) => npc.CharacterUnitId).ToArray(), npcSpawnFlag: false, showsEffect: false);
			Room.DestroySpawnedNetworkNPCObject();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.ActionButtonRefresh, new global::Sekai.Mysekai.ActionButtonEventData());
		}

		public void SetSyncPlayerEnabled(bool enabled)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SetPlayerStateSyncEnabled(enabled);
			if (enabled)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SyncOtherPlayerFixtureTimelineOccured();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.SyncMysekaiPhotoModeTripod();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerPlace(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowOtherPlayers(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				bool flag = TryDisconnectCore();
				float[] forceTerminateTimes = _forceTerminateTimes;
				_terminateListIndex = 0;
				int num = forceTerminateTimes.Length;
				if ((long)((ulong)(uint)num << 32) < 1L)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					forceTerminateTimes[(nint)num2] = float.MaxValue;
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
				}
			}
			else
			{
				_foregroundTime = global::UnityEngine.Time.realtimeSinceStartup;
			}
		}
	}
}
