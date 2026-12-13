using System.Collections.Generic;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct SearchJoinOrCreateData
	{
		[global::MessagePack.KeyAttribute("MatchingName")]
		public string matchingName;

		[global::MessagePack.KeyAttribute("SearchProp")]
		public global::System.Collections.Generic.Dictionary<string, int> searchProps;

		[global::MessagePack.KeyAttribute("RoomProperty")]
		public DynamicPropertyPayload roomProperty;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public DynamicPropertyPayload playerProperty;
	}
}
