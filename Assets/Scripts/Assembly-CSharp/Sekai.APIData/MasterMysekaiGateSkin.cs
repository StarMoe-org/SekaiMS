using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateSkin : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiGateSkinType")]
		public string mysekaiGateSkinType;

		[global::MessagePack.KeyAttribute("mysekaiGateSkinTypeId")]
		public int mysekaiGateSkinTypeId;

		[global::MessagePack.KeyAttribute("mysekaiGateMaterialGroupId")]
		public int mysekaiGateMaterialGroupId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiGateSkinType GateSkinType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			GateSkinType = global::CP.TextUtility.StringToEnum(mysekaiGateSkinType, global::Sekai.MysekaiGateSkinType.common);
		}
	}
}
