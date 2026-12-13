using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class LobbyChatData
	{
		[global::MessagePack.KeyAttribute(0)]
		public string Message { get; set; }

		[global::MessagePack.KeyAttribute(1)]
		public long SpeakTime { get; set; }

		[global::MessagePack.KeyAttribute(2)]
		public string Nickname { get; set; }
	}
}
