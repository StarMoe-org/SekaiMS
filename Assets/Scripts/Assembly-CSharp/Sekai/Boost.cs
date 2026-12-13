using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class Boost
	{
		[global::MessagePack.KeyAttribute("current")]
		public int current;

		[global::MessagePack.KeyAttribute("recoveryAt")]
		public ulong recoveryAt;
	}
}
