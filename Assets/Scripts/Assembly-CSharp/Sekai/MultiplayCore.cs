using System;
using CP;
using CP.Realtime;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class MultiplayCore : global::CP.Realtime.MultiplayCore<global::Sekai.MultiplayCore>
	{
		public enum ServerType
		{
			udp,
			multi,
			cheerful,
			virtual_live,
			streaming_live,
			rank_match,
			mysekai,
			custom_multi
		}

		private const int SEND_INTERVAL = 16;

		private const int SEND_ECHO_INTERVAL = 5000;

		private const int HEARTBEAT_INTERVAL = 5000;

		public string Host { get; private set; }

		public int Port { get; private set; }

		public override void OnInitialize()
		{
			base.OnInitialize();
		}

		public void Connect(ServerType serverType, global::System.Action<bool> callback, int clientTimeout = 60000)
		{
			authCallback = callback;
			Initialize();
			connectRetry = 0;
			Authentication(serverType);
			base.clientTimeout = ((clientTimeout <= 0) ? 60000 : clientTimeout);
		}

		public string CreateMatchingId(string matchingIdName)
		{
			return $"{matchingIdName}_{EnvironmentConfig.VersionData.MultiPlayVersion}";
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> ReadyConnection()
		{
			if (IsConnected)
			{
				Disconnect();
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !IsConnected);
			}
			return global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable;
		}

		private void Authentication(ServerType serverType = ServerType.multi)
		{
			ServerType serverType2 = serverType;
			GetUserDiarkisAuth caller = new GetUserDiarkisAuth(serverType.ToString());
			APICoreParam aPICoreParam = APIExecutor.Instance.Execute(caller, (APICore<EmptyRequest, UserDiarkisAuthResponse> apiCore) =>
			{
				OnFinishAuthentication(serverType2, apiCore);
			}, () =>
			{
				authCallback?.Invoke(obj: false);
			}, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Stay);
		}

		private void OnFinishAuthentication(ServerType serverType, APICore<EmptyRequest, UserDiarkisAuthResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.UpdateRuleAgreementRequired)
			{
			}
			else if (apiCore.CurrentState == APIState.SuccessComplete)
			{
				clientKey = apiCore.Response.clientKey;
				SetupProtocol(serverType, apiCore.Response);
				authCallback?.Invoke(obj: true);
			}
			else
			{
				authCallback?.Invoke(obj: false);
			}
		}

		protected void SetupProtocol(ServerType serverType, UserDiarkisAuthResponse info)
		{
			if (cancelSetuplProtocol)
			{
				return;
			}
			try
			{
				connectionStatus = global::CP.Realtime.MultiplayCoreConst.ConnectionStatus.ConnectToProtocol;
				if (info.IsValidUDP)
				{
					base.udp = CreateUdp(16);
					currentProtocol = base.udp;
					base.udp.SetClientKey(clientKey);
					base.udp.SetEchoTimeout(clientTimeout);
					base.udp.SetEncryptionKeys(ConvertHexToBytes(info.sid), ConvertHexToBytes(info.encryptionKey), ConvertHexToBytes(info.encryptionIv), ConvertHexToBytes(info.encryptionMacKey));
					base.udp.OnResponse += OnProtocolResponse;
					base.udp.OnPush += OnProtocolPush;
					base.udp.OnException += OnProtocolException;
					base.udp.OnConnect += OnProtocolConnected;
					base.udp.OnDisconnect += OnProtocolDisconnected;
					base.udp.OnOffline += OnProtocolOffline;
					base.udp.ConnectDualMode(info.udpHost, info.udpPort);
					Host = info.udpHost;
					int udpPort = info.udpPort;
					global::CP.Realtime.Udp udp = base.udp;
					Port = udpPort;
					udp.EnableGracefulDisconnect(serverType == ServerType.cheerful && ClientConfig.CheerfulCarnival.CheerfulUdpOptionsEnabled);
					base.udp.EnableSplitPacketLegacyCode(serverType != ServerType.cheerful || !ClientConfig.CheerfulCarnival.CheerfulUdpOptionsEnabled);
					SetupCommon();
					SetupRoom();
					SetupGroup();
				}
				else if (info.IsValidTCP)
				{
					tcp = new global::CP.Realtime.Tcp();
					currentProtocol = tcp;
					tcp.SetClientKey(clientKey);
					tcp.SetEncryptionKeys(ConvertHexToBytes(info.sid), ConvertHexToBytes(info.encryptionKey), ConvertHexToBytes(info.encryptionIv), ConvertHexToBytes(info.encryptionMacKey));
					tcp.OnResponse += OnProtocolResponse;
					tcp.OnPush += OnProtocolPush;
					tcp.OnException += OnProtocolException;
					tcp.OnConnect += OnProtocolConnected;
					tcp.OnDisconnect += OnProtocolDisconnected;
					tcp.OnOffline += OnProtocolOffline;
					tcp.ConnectDualMode(info.tcpHost, info.tcpPort);
					Host = info.tcpHost;
					Port = info.tcpPort;
					SetupCommon();
					SetupRoom();
					SetupGroup();
				}
				else
				{
					global::CP.LogUtility.LogErrorNoPrefix(global::CP.LogReportType.Diarkis, "Protocol is not valid.");
					authCallback?.Invoke(obj: false);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				authCallback?.Invoke(obj: false);
			}
		}

		private global::CP.Realtime.Udp CreateUdp(int sendInterval = 200, int echoInterval = 5000, uint cmdVer = 2u)
		{
			return new global::CP.Realtime.Udp(sendInterval, echoInterval, cmdVer);
		}
	}
}
