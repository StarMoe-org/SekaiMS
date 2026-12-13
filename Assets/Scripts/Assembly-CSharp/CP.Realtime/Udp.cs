using Diarkis;

namespace CP.Realtime
{
	public class Udp : Diarkis.Udp, IProtocol
	{
		private uint cmdVersion;

		public ProtocolType ProtocolType => ProtocolType.Udp;

		public uint CmdVersion => cmdVersion;

		public Udp(int sendInterval = 200, int echoInterval = 5000, uint cmdVer = 2u)
			: base(sendInterval, echoInterval)
		{
			cmdVersion = cmdVer;
		}
	}
}
