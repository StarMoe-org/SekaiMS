using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureTabView : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTabViewType")]
		public string mysekaiFixtureTabViewType;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMainGenreId")]
		public int mysekaiFixtureMainGenreId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSubGenreId")]
		public int mysekaiFixtureSubGenreId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTabParentSeq")]
		public int mysekaiFixtureTabParentSeq;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTabChildSeq")]
		public int mysekaiFixtureTabChildSeq;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasSubGenre => mysekaiFixtureSubGenreId > 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureTabViewType FixtureTabViewType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			FixtureTabViewType = global::CP.TextUtility.StringToEnum(mysekaiFixtureTabViewType, global::Sekai.MysekaiFixtureTabViewType.edit_layout_home);
		}
	}
}
