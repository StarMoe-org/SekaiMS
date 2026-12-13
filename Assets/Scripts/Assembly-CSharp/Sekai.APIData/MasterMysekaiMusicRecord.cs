using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiMusicRecord : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiMusicTrackType")]
		public string mysekaiMusicTrackType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiMusicTrackType MusicTrackType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MusicTrackType = global::CP.TextUtility.StringToEnum(mysekaiMusicTrackType, global::Sekai.MysekaiMusicTrackType.music);
		}
	}
}
