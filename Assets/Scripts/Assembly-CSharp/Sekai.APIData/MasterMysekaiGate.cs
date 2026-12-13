using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGate : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("mysekaiGateType")]
		public string mysekaiGateType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UnitType UnitType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiGateType GateType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			UnitType = global::CP.TextUtility.StringToEnum(unit, global::Sekai.UnitType.none);
			GateType = global::CP.TextUtility.StringToEnum(mysekaiGateType, global::Sekai.MysekaiGateType.unit);
		}
	}
}
