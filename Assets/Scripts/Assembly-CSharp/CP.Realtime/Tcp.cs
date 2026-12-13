using Diarkis;

namespace CP.Realtime
{
	public class Tcp : Diarkis.Tcp, IProtocol
	{
		private uint cmdVersion;

		public ProtocolType ProtocolType => ProtocolType.Tcp;

		public uint CmdVersion => cmdVersion;

		public Tcp(int heartbeatInterval = 5000, uint cmdVer = 2u)
			: base(heartbeatInterval)
		{
			cmdVersion = cmdVer;
		}

		public void RSend(uint ver, uint cmd, byte[] payload)
		{
			Send(ver, cmd, payload);
		}

		public void RSend(uint ver, uint cmd, byte[] payload, int payloadLength)
		{
			Send(ver, cmd, payload, payloadLength);
		}
	}
}
