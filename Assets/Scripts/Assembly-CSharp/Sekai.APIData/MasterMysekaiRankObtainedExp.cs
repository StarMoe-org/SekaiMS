using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiRankObtainedExp : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiRankObtainedExpType")]
		public string mysekaiRankObtainedExpType;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiRankObtainedExpType MysekaiRankObtainedExpType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiRankObtainedExpType = global::CP.TextUtility.StringToEnum(mysekaiRankObtainedExpType, global::Sekai.MysekaiRankObtainedExpType.craft_mysekai_fixture_first_bonus);
		}
	}
}
