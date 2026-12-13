using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugMysekaiCharacterTalkFixtureRequest
	{
		[global::MessagePack.KeyAttribute("characterUnitIds")]
		public global::System.Collections.Generic.List<int> characterUnitIds;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSeriesIds")]
		public global::System.Collections.Generic.List<int> mysekaiFixtureSeriesIds;

		public DebugMysekaiCharacterTalkFixtureRequest(global::System.Collections.Generic.List<int> characterUnitIds, global::System.Collections.Generic.List<int> mysekaiFixtureSeriesIds)
		{
			this.characterUnitIds = characterUnitIds;
			this.mysekaiFixtureSeriesIds = mysekaiFixtureSeriesIds;
		}
	}
}
