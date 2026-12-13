using System;
using UnityEngine;

namespace CP.Realtime
{
	public class CommonMessage
	{
		private const uint ONLINE_STATUS_CMD = 300u;

		private const int INIT_USER_DATA_CMD = 301;

		protected global::UnityEngine.MonoBehaviour executor;

		protected string myUserId = string.Empty;

		private IProtocol protocol;

		protected byte[] emptyPayload = new byte[1] { 1 };

		public global::System.Action<bool> OnReceiveOnlineStatus { get; set; }

		public global::System.Action<bool> OnFinishedSendInitUserData { get; set; }

		public uint CmdVersion { get; protected set; }

		public void Setup(IProtocol protocol, string uid, global::UnityEngine.MonoBehaviour executor, uint cmdVersion)
		{
			this.executor = executor;
			this.protocol = protocol;
			CmdVersion = cmdVersion;
			myUserId = uid;
			ClearListeners();
		}

		public virtual void ClearListeners()
		{
			OnReceiveOnlineStatus = null;
		}

		public void GetOnlineStatus()
		{
			protocol.RSend(CmdVersion, 300u, emptyPayload);
		}

		public void SendUserEnvironment(string multiPlayVersion)
		{
			byte[] payload = global::CP.BinarySerializer.Serialize(new InitUserDataPayload
			{
				multiPlayVersion = multiPlayVersion
			});
			protocol.RSend(CmdVersion, 301u, payload);
		}

		public virtual void ExecuteResponse(uint ver, uint cmd, uint status, byte[] payload)
		{
			if (CmdVersion != ver)
			{
				return;
			}
			try
			{
				switch (cmd)
				{
				case 300u:
				{
					if (status == 1)
					{
						OnlineStatusPayload onlineStatusPayload = global::CP.BinarySerializer.Deserialize<OnlineStatusPayload>(payload);
						OnReceiveOnlineStatus?.Invoke(onlineStatusPayload.isOnline);
						break;
					}
					object[] array = new object[1];
					object obj = status;
					if (obj != null)
					{
						array[0] = obj;
						global::CP.LogUtility.LogError("ONLINE_STATUS_CMD Error Status:{0}", array);
					}
					else
					{
						array[0] = obj;
						global::CP.LogUtility.LogError("ONLINE_STATUS_CMD Error Status:{0}", array);
					}
					break;
				}
				case 301u:
					OnFinishedSendInitUserData?.Invoke(status == 1);
					break;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
