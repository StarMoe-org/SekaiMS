using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureMainGenre : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMainGenreType")]
		public string mysekaiFixtureMainGenreType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureMainGenreType MainGenreType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MainGenreType = global::CP.TextUtility.StringToEnum(mysekaiFixtureMainGenreType, global::Sekai.MysekaiFixtureMainGenreType.home);
		}
	}
}
