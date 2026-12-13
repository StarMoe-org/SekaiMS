using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct GroupCreateOption
	{
		[global::MessagePack.KeyAttribute("AllowEmpty")]
		public bool allowEmpty;

		[global::MessagePack.KeyAttribute("GroupTTL")]
		public int groupTtl;

		[global::MessagePack.KeyAttribute("MatchingTTL")]
		public int matchingTtl;

		[global::MessagePack.KeyAttribute("Interval")]
		public int interval;

		public void SetupDefault()
		{
			allowEmpty = false;
			interval = 200;
			groupTtl = 30;
			matchingTtl = 120;
		}
	}
}
