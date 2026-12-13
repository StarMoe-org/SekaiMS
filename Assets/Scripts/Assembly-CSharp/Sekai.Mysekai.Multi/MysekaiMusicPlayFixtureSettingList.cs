using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MysekaiMusicPlayFixtureSettingList
	{
		[global::MessagePack.KeyAttribute("SettingList")]
		public global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.MysekaiMusicPlayFixtureSetting> SettingList;
	}
}
