using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiConvertItemObtainMysekaiMusicRecord : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainMysekaiMusicRecordType")]
		public string mysekaiConvertItemObtainMysekaiMusicRecordType;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType ObtainMysekaiMusicRecordType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			ObtainMysekaiMusicRecordType = global::CP.TextUtility.StringToEnum(mysekaiConvertItemObtainMysekaiMusicRecordType, global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.random);
		}
	}
}
