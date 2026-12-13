using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MatchingMoveOrScaleUpPayload
	{
		[global::MessagePack.KeyAttribute("IsMoved")]
		public bool isMoved;

		[global::MessagePack.KeyAttribute("JoinPayload")]
		public JoinRoomPayload joinPayload;
	}
}
