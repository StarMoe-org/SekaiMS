using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct GroupNamePayload
	{
		[global::MessagePack.KeyAttribute("GroupName")]
		public string groupName;
	}
}
