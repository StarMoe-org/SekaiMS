using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiConvertItemObtainMysekaiBlueprint : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiBlueprintType")]
		public string mysekaiConvertItemObtainMysekaiBlueprintType;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType ObtainMysekaiBlueprintType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			ObtainMysekaiBlueprintType = global::CP.TextUtility.StringToEnum(mysekaiConvertItemObtainMysekaiBlueprintType, global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.random);
		}
	}
}
