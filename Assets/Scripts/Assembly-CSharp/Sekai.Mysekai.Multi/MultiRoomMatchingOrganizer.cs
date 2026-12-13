using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	public class MultiRoomMatchingOrganizer
	{
		public enum Status
		{
			Ready,
			Matching,
			Canceled,
			Joined,
			Failed
		}

		public enum RejoinStatus
		{
			None,
			Start,
			Connecting,
			Joining,
			Joined,
			Failed
		}

		public enum ErrorReasons
		{
			NotDefines = 0,
			MatchingFailed = 100,
			RoomFull = 101,
			RoomNotFound = 102,
			AuthFailed = 103,
			NotConnectedOrOutOfRoom = 104,
			Dissolution = 105,
			Interrupt = 301,
			Disconnected = 400,
			DataNotSatisfied = 401,
			NetworkUnreachable = 402,
			ForbiddenToVisit = 403,
			UpdateRuleAgreementRequired = 406,
			CountdownExpired = 407
		}

		public enum Mode
		{
			Multi,
			Solo
		}

		private global::System.Action OnCompleteAction;

		private global::System.Action OnFailedAction;

		private float enableForceCancelTime = 3f;

		protected global::System.Threading.CancellationTokenSource Cts;

		public ErrorReasons ErrorReason { get; protected set; }

		public MatchingController MatchingController { get; protected set; }

		public Status MatchingStatus { get; protected set; }

		public bool IsJoining
		{
			get
			{
				if (MatchingStatus != Status.Joined)
				{
					if (MatchingController != null)
					{
						global::Sekai.Mysekai.MatchingRoom room = MatchingController.Room;
						if (room == null)
						{
							return false;
						}
						if (room.CurrentJoinStatus == global::CP.Realtime.Room.JoinStatus.Joined)
						{
							return true;
						}
						return room.IsJoining;
					}
					return false;
				}
				return true;
			}
		}

		public Mode PlayMode { get; private set; }

		private void Setup()
		{
			MatchingController = MatchingController.GetOrCreateInstance();
			MatchingController.BootInitialize();
			MatchingStatus = Status.Ready;
			ErrorReason = ErrorReasons.NotDefines;
		}

		public void StartSelectRoomMatching(long mysekaiOwnerUserId, global::System.Action onJoinComplete, global::System.Action onMatchingFailed, Mode mode = Mode.Solo)
		{
			Cts = new global::System.Threading.CancellationTokenSource();
			OnCompleteAction = onJoinComplete;
			OnFailedAction = onMatchingFailed;
			if (mode == Mode.Solo)
			{
				Setup();
				MatchingStatus = Status.Matching;
				Mode mode2 = mode;
				MatchingController matchingController = MatchingController;
				PlayMode = mode2;
				matchingController.StartSelectRoomMatching(null, mode2 == Mode.Solo, OnComplete, OnFailed, Cts.Token).Forget();
				return;
			}
			global::System.Threading.CancellationToken token = Cts.Token;
			global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			global::Sekai.Api.GetUserMysekaiRoomApi caller = new global::Sekai.Api.GetUserMysekaiRoomApi(instance.Information.userGamedata.userId, mysekaiOwnerUserId, this.GetUserMysekaiRoomRequest());
			global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse> core) =>
			{
				if (token.IsCancellationRequested)
				{
					MultiRoomMatchingOrganizer multiRoomMatchingOrganizer = this;
					multiRoomMatchingOrganizer.Disconnect();
					multiRoomMatchingOrganizer.Destroy();
					multiRoomMatchingOrganizer.MatchingStatus = Status.Canceled;
				}
				else
				{
					global::Sekai.APIState currentState = core.CurrentState;
					MultiRoomMatchingOrganizer multiRoomMatchingOrganizer2 = this;
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						multiRoomMatchingOrganizer2.Setup();
						MultiRoomMatchingOrganizer multiRoomMatchingOrganizer3 = this;
						multiRoomMatchingOrganizer3.MatchingStatus = Status.Matching;
						multiRoomMatchingOrganizer3.PlayMode = mode;
						bool flag = multiRoomMatchingOrganizer3.MatchingController == null;
						multiRoomMatchingOrganizer2 = this;
						if (!flag)
						{
							global::Sekai.ApiData.UserMysekaiRoomResponse response = core.Response;
							multiRoomMatchingOrganizer2.MatchingController.StartSelectRoomMatching(response.roomId, multiRoomMatchingOrganizer2.PlayMode == Mode.Solo, multiRoomMatchingOrganizer2.OnComplete, OnFailed, token).Forget();
							return;
						}
						multiRoomMatchingOrganizer2.ErrorReason = (ErrorReasons)core.HttpInfo.ResultInfo.StatusCode;
					}
					else
					{
						multiRoomMatchingOrganizer2.ErrorReason = (ErrorReasons)core.HttpInfo.ResultInfo.StatusCode;
					}
					multiRoomMatchingOrganizer2.OnFailed();
				}
			}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
		}

		public void StartRandomRoomMatching(global::System.Action onJoinComplete, global::System.Action onMatchingFailed, Mode mode = Mode.Solo)
		{
			Cts = new global::System.Threading.CancellationTokenSource();
			OnCompleteAction = onJoinComplete;
			OnFailedAction = onMatchingFailed;
			if (mode == Mode.Solo)
			{
				Setup();
				MatchingStatus = Status.Matching;
				Mode mode2 = mode;
				MatchingController matchingController = MatchingController;
				PlayMode = mode2;
				matchingController.StartSelectRoomMatching(null, mode2 == Mode.Solo, OnComplete, OnFailed, Cts.Token).Forget();
				return;
			}
			global::System.Threading.CancellationToken token = Cts.Token;
			global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			global::Sekai.Api.PostUserMysekaiRoomRandomVisitApi caller = new global::Sekai.Api.PostUserMysekaiRoomRandomVisitApi(instance.Information.userGamedata.userId, this.GetUserMysekaiRoomRequest());
			global::Sekai.APICoreParam aPICoreParam = global::Sekai.APIExecutor.Instance.Execute(caller, (global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiRoomRequest, global::Sekai.ApiData.UserMysekaiRoomResponse> core) =>
			{
				if (token.IsCancellationRequested)
				{
					MultiRoomMatchingOrganizer multiRoomMatchingOrganizer = this;
					multiRoomMatchingOrganizer.Disconnect();
					multiRoomMatchingOrganizer.Destroy();
					multiRoomMatchingOrganizer.MatchingStatus = Status.Canceled;
				}
				else
				{
					global::Sekai.APIState currentState = core.CurrentState;
					MultiRoomMatchingOrganizer multiRoomMatchingOrganizer2 = this;
					if (currentState == global::Sekai.APIState.SuccessComplete)
					{
						multiRoomMatchingOrganizer2.Setup();
						MultiRoomMatchingOrganizer multiRoomMatchingOrganizer3 = this;
						multiRoomMatchingOrganizer3.MatchingStatus = Status.Matching;
						Mode mode3 = (multiRoomMatchingOrganizer3.PlayMode = mode);
						global::Sekai.ApiData.UserMysekaiRoomResponse response = core.Response;
						multiRoomMatchingOrganizer3.MatchingController.StartSelectRoomMatching(response.roomId, mode3 == Mode.Solo, multiRoomMatchingOrganizer3.OnComplete, OnFailed, token).Forget();
					}
					else
					{
						multiRoomMatchingOrganizer2.ErrorReason = (ErrorReasons)core.HttpInfo.ResultInfo.StatusCode;
						multiRoomMatchingOrganizer2.OnFailed();
					}
				}
			}, null, global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
		}

		private global::Sekai.ApiData.UserMysekaiRoomRequest GetUserMysekaiRoomRequest()
		{
			global::Sekai.ApiData.UserMysekaiRoomRequest userMysekaiRoomRequest = new global::Sekai.ApiData.UserMysekaiRoomRequest();
			global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> dictionary = new global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta>();
			global::CP.Realtime.RoomProperty roomProperty = new global::CP.Realtime.RoomProperty();
			global::CP.Realtime.SyncProperty.Meta meta = default;
			dictionary.Add("mysekaiMusicPlayList", new global::CP.Realtime.SyncProperty.Meta(1, 7));
			roomProperty.ImportKeyMap(dictionary);
			global::Sekai.ApiData.DiarkisDynamicProperty diarkisDynamicProperty = new global::Sekai.ApiData.DiarkisDynamicProperty();
			diarkisDynamicProperty.isRSend = roomProperty.PackToObject().isRSend;
			diarkisDynamicProperty.values = roomProperty.PackToObject().values;
			userMysekaiRoomRequest.roomProperty = diarkisDynamicProperty;
			roomProperty.AddSendData("mysekaiMusicPlayList", global::Sekai.Mysekai.MysekaiBGMSelectUtility.ConvertMusicPlaySettingsToFixtureSettingList());
			return userMysekaiRoomRequest;
		}

		public void Disconnect()
		{
			if (MatchingController != null)
			{
				MatchingController.Disconnect();
			}
		}

		protected virtual void OnComplete()
		{
			global::System.Action onCompleteAction = OnCompleteAction;
			MatchingStatus = Status.Joined;
			onCompleteAction?.Invoke();
		}

		protected void OnFailed()
		{
			global::CP.LogUtility.LogError("[* Organizer *]OnError Matching");
			MatchingStatus = Status.Failed;
			Disconnect();
			global::Sekai.ScreenManager.Instance.FadeIn(0f, 0f);
			global::Sekai.ScreenManager.Instance.EnableTapScreenForce();
			ErrorReasons errorReasons = ErrorReason;
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			if (errorReasons == ErrorReasons.ForbiddenToVisit)
			{
				global::Sekai.SubWindowDialog subWindowDialog = instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_ID_NOT_FOUND"), null, allowCloseExternal: false, global::Sekai.DialogType.SubWindowDialog, global::Sekai.DisplayLayerType.Layer_Overlay);
				OnFailedAction?.Invoke();
			}
			else
			{
				global::Sekai.Common1ButtonDialog common1ButtonDialog = instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_MYSEKAI_JOIN_ERROR", "WORD_OK", () =>
				{
					OnFailedAction?.Invoke();
				}, global::Sekai.DisplayLayerType.Layer_Overlay);
			}
		}

		public bool CancelMatching()
		{
			global::System.Threading.CancellationTokenSource cts = Cts;
			if (cts != null)
			{
				if (cts.Token.IsCancellationRequested)
				{
					return true;
				}
				Cts.Cancel();
				Cts.Dispose();
				Cts = null;
				return true;
			}
			if (MatchingStatus != Status.Joined)
			{
				if (!(MatchingController == null))
				{
					global::Sekai.Mysekai.MatchingRoom room = MatchingController.Room;
					if (room == null)
					{
						MatchingStatus = Status.Canceled;
						Destroy();
						return true;
					}
					if (room.CurrentJoinStatus == global::CP.Realtime.Room.JoinStatus.Joined)
					{
						return false;
					}
					MatchingController matchingController;
					if (room.IsJoining)
					{
						float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
						matchingController = MatchingController;
						if (realtimeSinceStartup - matchingController.Room.JoinStartTme < enableForceCancelTime)
						{
							return false;
						}
					}
					else
					{
						matchingController = MatchingController;
					}
					matchingController.CancelMatching();
					Disconnect();
					Destroy();
					MatchingStatus = Status.Canceled;
					return true;
				}
				MatchingStatus = Status.Canceled;
				Destroy();
				return true;
			}
			return false;
		}

		protected void CancelCore()
		{
			Disconnect();
			Destroy();
			MatchingStatus = Status.Canceled;
		}

		public void Destroy()
		{
			if (MatchingController != null && MatchingController.Exsits)
			{
				MatchingController.Destroy();
				MatchingController = null;
			}
		}
	}
}
