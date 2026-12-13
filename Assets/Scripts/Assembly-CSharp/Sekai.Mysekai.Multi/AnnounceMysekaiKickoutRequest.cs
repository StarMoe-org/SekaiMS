using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct AnnounceMysekaiKickoutRequest
	{
		[global::MessagePack.KeyAttribute("TargetUserId")]
		public string targetUserId;
	}
}
