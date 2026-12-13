using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct AnnounceMysekaiKickoutResponce
	{
		[global::MessagePack.KeyAttribute("TargetUserId")]
		public string targetUserId;
	}
}
