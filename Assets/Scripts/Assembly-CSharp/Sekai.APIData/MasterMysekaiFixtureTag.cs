using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureTag : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagType")]
		public string mysekaiFixtureTagType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureTagType MysekaiFixtureTagType { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsSeries { get; set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			IsSeries = (MysekaiFixtureTagType = global::CP.TextUtility.StringToEnum(mysekaiFixtureTagType, global::Sekai.MysekaiFixtureTagType.game_character)) == global::Sekai.MysekaiFixtureTagType.series;
		}
	}
}
