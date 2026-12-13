using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai.Mysekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiHarvestPoint
	{
		[global::MessagePack.KeyAttribute("playerExp")]
		public int PlayerExp { get; }

		[global::MessagePack.KeyAttribute("userEvents")]
		public global::System.Collections.Generic.List<global::Sekai.UserEvent> UserEvents { get; }

		[global::MessagePack.KeyAttribute("userEventItems")]
		public global::System.Collections.Generic.List<global::Sekai.UserEventItem> UserEventItems { get; }

		public MysekaiHarvestPoint(int playerExp, global::System.Collections.Generic.List<global::Sekai.UserEvent> userEvents, global::System.Collections.Generic.List<global::Sekai.UserEventItem> userEventItems)
		{
			PlayerExp = playerExp;
			UserEvents = userEvents;
			UserEventItems = userEventItems;
		}
	}
}
