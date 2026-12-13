using System;
using System.Threading;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	public class MatchingController : global::UnityEngine.MonoBehaviour
	{
		private global::Sekai.Mysekai.MatchingRoom room;

		private global::Sekai.MultiplayCore core;

		private string roomId;

		private bool _onDestroyed;

		public global::System.Action OnError { get; set; }

		public static MatchingController Instance { get; protected set; }

		private bool DoMatchingCancel { get; set; }

		public global::System.Threading.CancellationToken Ctx { get; protected set; }

		public global::Sekai.Mysekai.MatchingRoom Room => room;

		public static bool Exsits => Instance != null;

		public virtual void BootInitialize()
		{
			core = global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance;
			core.DetachRoomModule();
			core.DetachGroupModuleAll();
			core.ClearListener();
			core.OnConnected = OnConnected;
			core.OnConnectFailed = OnConnectFailed;
			core.OnDisconnected = OnDisconnected;
			core.OnErrorDisconnected = OnErrorDisconnected;
			core.OnException = OnException;
			core.OnOffline = OnOffline;
			core.Initialize(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId.ToString(), 2u, global::Sekai.EnvironmentConfig.VersionData.MultiPlayVersion);
		}

		public void CancelMatching()
		{
			DoMatchingCancel = true;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ReadyConnection()
		{
			if (core.IsConnected)
			{
				core.Disconnect();
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !core.IsConnected, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, Ctx);
			}
			return global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable;
		}

		public static MatchingController GetOrCreateInstance()
		{
			if (Instance == null || Instance is null)
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.transform.SetParent(null);
				gameObject.name = "MysekaiMatchingController";
				Instance = gameObject.AddComponent<MatchingController>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return Instance;
		}

		public async global::Cysharp.Threading.Tasks.UniTask StartSelectRoomMatching(string roomId, bool isSolo, global::System.Action onJoined, global::System.Action onError, global::System.Threading.CancellationToken ctx)
		{
			Ctx = ctx;
			DoMatchingCancel = false;
			OnError = onError;
			if (((global::System.Threading.CancellationToken)Ctx).IsCancellationRequested)
			{
				core.Disconnect();
				Destroy();
			}
			else if (isSolo)
			{
				onJoined?.Invoke();
			}
			else if (await ReadyConnection())
			{
				this.roomId = roomId;
				room = new global::Sekai.Mysekai.MatchingRoom();
				room.AttachCancellationToken(Ctx);
				core.AttachRoomModule(room);
				room.SetupJoinMysekai(onJoined, JoinError);
				core.Connect(global::Sekai.MultiplayCore.ServerType.mysekai, OnAuthFinish, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("svl_connection_timeout"));
			}
			else
			{
				OnError?.Invoke();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask StartComeback(global::System.Action onJoined, global::System.Action onError)
		{
			DoMatchingCancel = false;
			OnError = onError;
			if (await ReadyConnection())
			{
				room = new global::Sekai.Mysekai.MatchingRoom();
				core.AttachRoomModule(room);
				core.Connect(global::Sekai.MultiplayCore.ServerType.mysekai, OnAuthFinish, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("svl_connection_timeout"));
			}
			else
			{
				OnError?.Invoke();
			}
		}

		protected void OnConnected()
		{
			if (!((global::System.Threading.CancellationToken)Ctx).IsCancellationRequested && !DoMatchingCancel)
			{
				global::Sekai.Mysekai.MatchingRoom matchingRoom = room;
				if (matchingRoom.CurrentStep == MultiplayConst.MatchingStep.SearchRoom)
				{
					matchingRoom.JoinOrCreateRoom(roomId);
				}
			}
		}

		protected void OnConnectFailed()
		{
			OnError?.Invoke();
		}

		protected void OnDisconnected()
		{
		}

		protected void OnErrorDisconnected()
		{
			OnError?.Invoke();
		}

		private void OnException(global::CP.Realtime.MultiplayCoreConst.ExceptionStatus status)
		{
			core.ForceShutdown();
			OnError?.Invoke();
		}

		protected void OnOffline()
		{
			core.Disconnect();
		}

		private void JoinError()
		{
			if (core.IsConnected)
			{
				core.Disconnect();
			}
			OnError?.Invoke();
		}

		public void Disconnect()
		{
			core.Disconnect();
		}

		private void OnAuthFinish(bool isSuccess)
		{
			if (!isSuccess)
			{
				OnError?.Invoke();
			}
			if (((global::System.Threading.CancellationToken)Ctx).IsCancellationRequested)
			{
				core.Disconnect();
				Destroy();
			}
		}

		public void Destroy()
		{
			if (!_onDestroyed && gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
