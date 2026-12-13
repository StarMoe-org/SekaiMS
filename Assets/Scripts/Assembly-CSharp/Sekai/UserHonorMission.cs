using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserHonorMission : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("honorMissionType")]
		public string honorMissionType;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("achievedMissionIds")]
		public int[] achievedMissionIds;

		[global::MessagePack.IgnoreMemberAttribute]
		public HonorMissionType Type { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			Type = honorMissionType.TryGetEnum(HonorMissionType.undefined);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
