using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiRankRelease : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiRank")]
		public int mysekaiRank;

		[global::MessagePack.KeyAttribute("mysekaiRankRelaseType")]
		public string mysekaiRankRelaseType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiRankReleaseType MysekaiRankReleaseType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiRankReleaseType = global::CP.TextUtility.StringToEnum(mysekaiRankRelaseType, global::Sekai.MysekaiRankReleaseType.mysekai_site_level);
		}
	}
}
