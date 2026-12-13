using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct GroupPlayerPayload
	{
		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;

		[global::MessagePack.KeyAttribute("GroupID")]
		public string groupId;
	}
}
