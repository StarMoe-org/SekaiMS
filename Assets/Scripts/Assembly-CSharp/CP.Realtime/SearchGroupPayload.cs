using System.Collections.Generic;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct SearchGroupPayload
	{
		[global::MessagePack.KeyAttribute("MatchingName")]
		public string matchingName;

		[global::MessagePack.KeyAttribute("SearchProps")]
		public global::System.Collections.Generic.Dictionary<string, int> searchProps;
	}
}
