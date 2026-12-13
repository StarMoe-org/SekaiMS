using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiReleaseElement : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiReleaseElementType")]
		public string mysekaiReleaseElementType;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiReleaseElementType MysekaiReleaseElementType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiReleaseElementType = mysekaiReleaseElementType.TryGetEnum(ignoreCase: true, global::Sekai.MysekaiReleaseElementType.mysekai_random_visit);
		}
	}
}
