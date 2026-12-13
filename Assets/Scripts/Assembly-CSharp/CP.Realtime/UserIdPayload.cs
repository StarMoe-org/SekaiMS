using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct UserIdPayload
	{
		[global::MessagePack.KeyAttribute("UserID")]
		public string userId;
	}
}
