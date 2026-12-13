using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct GroupIdListPayload
	{
		[global::MessagePack.KeyAttribute("GroupIDs")]
		public string[] groupIDs;
	}
}
