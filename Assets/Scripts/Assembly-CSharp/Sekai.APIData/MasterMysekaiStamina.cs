using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiStamina : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiStaminaType")]
		public string mysekaiStaminaType;

		[global::MessagePack.KeyAttribute("maxStamina")]
		public int maxStamina;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiStaminaType StaminaType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			StaminaType = global::CP.TextUtility.StringToEnum(mysekaiStaminaType, global::Sekai.MysekaiStaminaType.normal);
		}
	}
}
