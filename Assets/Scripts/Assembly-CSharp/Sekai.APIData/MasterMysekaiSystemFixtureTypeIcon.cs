using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSystemFixtureTypeIcon : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSystemFixtureType")]
		public string mysekaiSystemFixtureType;

		[global::MessagePack.KeyAttribute("assetBundleName")]
		public string assetBundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiSystemFixtureType MysekaiSystemFixtureType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiSystemFixtureType = global::CP.TextUtility.StringToEnum(mysekaiSystemFixtureType, global::Sekai.MysekaiSystemFixtureType.craft_tool);
		}
	}
}
