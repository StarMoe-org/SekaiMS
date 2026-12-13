using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct JoinVerifyPayload
	{
		[global::MessagePack.KeyAttribute("IsJoin")]
		public bool isJoin;

		[global::MessagePack.KeyAttribute("GroupID")]
		public string groupId;
	}
}
