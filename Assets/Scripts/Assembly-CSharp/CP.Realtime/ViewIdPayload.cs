using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct ViewIdPayload
	{
		[global::MessagePack.KeyAttribute("ViewID")]
		public int viewId;
	}
}
