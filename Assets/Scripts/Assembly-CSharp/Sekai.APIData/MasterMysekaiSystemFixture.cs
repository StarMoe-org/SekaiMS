using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSystemFixture : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiSystemFixtureType")]
		public string mysekaiSystemFixtureType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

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
