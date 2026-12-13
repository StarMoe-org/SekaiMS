using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureSubGenre : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSubGenreType")]
		public string mysekaiFixtureSubGenreType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureSubGenreType SubGenreType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			SubGenreType = global::CP.TextUtility.StringToEnum(mysekaiFixtureSubGenreType, global::Sekai.MysekaiFixtureSubGenreType.custom_profile_resource_collection_all);
		}
	}
}
