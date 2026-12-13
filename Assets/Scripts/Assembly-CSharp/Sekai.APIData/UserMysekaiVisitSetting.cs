using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiVisitSetting : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiRoomAcceptUserType")]
		public string mysekaiRoomAcceptUserType;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiRoomAcceptUserType MysekaiRoomAcceptType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiRoomAcceptType = mysekaiRoomAcceptUserType.TryGetEnum(ignoreCase: true, global::Sekai.MysekaiRoomAcceptUserType.all);
		}
	}
}
