using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct InitUserDataPayload
	{
		[global::MessagePack.KeyAttribute("MultiPlayVersion")]
		public string multiPlayVersion;
	}
}
