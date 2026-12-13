using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct GroupIdPayload
	{
		[global::MessagePack.KeyAttribute("GroupID")]
		public string groupId;
	}
}
