using System.Collections.Generic;
using UnityEngine;

namespace CP.Realtime
{
	public class NetworkView : global::UnityEngine.MonoBehaviour
	{
		public delegate void PushReceiveHandler(INetworkObjectSyncData data);

		[global::UnityEngine.SerializeField]
		protected int viewId;

		protected internal NetworkObject nobj;

		public global::System.Collections.Generic.Dictionary<uint, global::CP.Realtime.NetworkView.PushReceiveHandler> OnReceive = new global::System.Collections.Generic.Dictionary<uint, global::CP.Realtime.NetworkView.PushReceiveHandler>();

		public int ViewId => viewId;

		public bool IsMine { get; private set; }

		public string OwnerUserId => nobj.ownerUserId;

		public global::System.Collections.Generic.List<string> ValidScenes => nobj.scenes;

		public byte OwnerType => nobj.type;

		public string PrefabName => nobj.prefab;

		public NetworkObject NetworkObject => nobj;

		public IProtocolProvider ProtocolProvider { get; private set; }

		public void Setup(NetworkObject networkObject, IProtocolProvider protocolProvider, bool isMine)
		{
			nobj = networkObject;
			int num = nobj.viewId;
			ProtocolProvider = protocolProvider;
			viewId = num;
			IsMine = isMine;
		}

		public void UpdateNetworkObjectPositions(global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot)
		{
			nobj.position.Set(pos);
			nobj.rotate.Set(rot);
		}

		public void UpdateProtocolProvider(IProtocolProvider protocolProvider)
		{
			ProtocolProvider = protocolProvider;
		}

		public void ClearListener()
		{
			OnReceive.Clear();
		}

		public void RegisterListener(uint cmd, PushReceiveHandler handler)
		{
			bool flag = OnReceive.ContainsKey(cmd);
			global::System.Collections.Generic.Dictionary<uint, global::CP.Realtime.NetworkView.PushReceiveHandler> onReceive = OnReceive;
			if (flag)
			{
				onReceive[cmd] = handler;
			}
			else
			{
				onReceive.Add(cmd, handler);
			}
		}

		public void RemoveListener(uint cmd)
		{
			if (OnReceive.ContainsKey(cmd))
			{
				OnReceive.Remove(cmd);
			}
		}

		public void Send(uint cmd, byte[] payload, bool reliable = false)
		{
			Send(cmd, payload, payload.Length, reliable);
		}

		public void Send(uint cmd, byte[] payload, int payloadLength, bool reliable = false)
		{
			IProtocolProvider protocolProvider = ProtocolProvider;
			if (protocolProvider != null && protocolProvider.IsValidProtocol())
			{
				IProtocol protocol = protocolProvider.Protocol;
				uint cmdVersion = protocolProvider.Protocol.CmdVersion;
				if (reliable)
				{
					protocol.RSend(cmdVersion, cmd, payload, payloadLength);
				}
				else
				{
					protocol.Send(cmdVersion, cmd, payload, payloadLength);
				}
			}
		}

		public void OnPush<T>(uint cmd, T data) where T : INetworkObjectSyncData
		{
			if (OnReceive.ContainsKey(cmd))
			{
				OnReceive[cmd](data);
			}
		}
	}
}
