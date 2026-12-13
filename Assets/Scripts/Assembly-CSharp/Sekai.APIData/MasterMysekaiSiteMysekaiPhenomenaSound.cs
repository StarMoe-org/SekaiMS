using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteMysekaiPhenomenaSound : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaSoundConditionType")]
		public string mysekaiPhenomenaSoundConditionType;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaId")]
		public int mysekaiPhenomenaId;

		[global::MessagePack.KeyAttribute("cue")]
		public string cue;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiPhenomenaSoundConditionType MysekaiPhenomenaSoundConditionType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiPhenomenaSoundConditionType = global::CP.TextUtility.StringToEnum(mysekaiPhenomenaSoundConditionType, global::Sekai.MysekaiPhenomenaSoundConditionType.specific);
		}
	}
}
