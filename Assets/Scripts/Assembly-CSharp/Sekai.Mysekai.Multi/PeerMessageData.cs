using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct PeerMessageData
	{
		public enum MessageType
		{
			None,
			UpdateFriend,
			CheckFriend
		}

		[global::MessagePack.KeyAttribute(0)]
		public MessageType messageType;

		[global::MessagePack.KeyAttribute(1)]
		public string targetUserId;
	}
}
