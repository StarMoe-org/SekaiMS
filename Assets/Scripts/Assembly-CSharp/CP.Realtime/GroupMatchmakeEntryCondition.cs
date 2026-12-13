using System.Collections.Generic;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct GroupMatchmakeEntryCondition
	{
		[global::MessagePack.KeyAttribute("MatchingName")]
		public string matchingName;

		[global::MessagePack.KeyAttribute("MatchingTTL")]
		public int matchingTtl;

		[global::MessagePack.KeyAttribute("SearchProps")]
		public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> searchProps;
	}
}
