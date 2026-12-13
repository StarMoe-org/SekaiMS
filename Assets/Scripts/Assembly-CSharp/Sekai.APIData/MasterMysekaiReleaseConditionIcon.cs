using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiReleaseConditionIcon : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiReleaseConditionType")]
		public string mysekaiReleaseConditionType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiReleaseConditionType ConditionType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			ConditionType = global::CP.TextUtility.StringToEnum(mysekaiReleaseConditionType, global::Sekai.MysekaiReleaseConditionType.home_site_size_expand);
		}
	}
}
