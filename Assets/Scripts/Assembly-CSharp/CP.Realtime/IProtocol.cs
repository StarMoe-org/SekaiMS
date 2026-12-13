using System;

namespace CP.Realtime
{
	public interface IProtocol
	{
		ProtocolType ProtocolType { get; }

		uint CmdVersion { get; }

		void Update();

		void Disconnect();

		void Send(uint ver, uint cmd, byte[] payload);

		void Send(uint ver, uint cmd, byte[] payload, int payloadLength);

		void RSend(uint ver, uint cmd, byte[] payload);

		void RSend(uint ver, uint cmd, byte[] payload, int payloadLength);

		bool IsConnected();

		void CatchOnReconnect(global::System.Action<bool> action, uint ver, uint cmd, uint timeout);
	}
}
