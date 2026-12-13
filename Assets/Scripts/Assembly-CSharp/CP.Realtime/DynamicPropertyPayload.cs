using System.Collections.Generic;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct DynamicPropertyPayload
	{
		[global::MessagePack.KeyAttribute("R")]
		public byte isRSend;

		[global::MessagePack.KeyAttribute("Values")]
		public global::System.Collections.Generic.Dictionary<int, byte[]> values;
	}
}
