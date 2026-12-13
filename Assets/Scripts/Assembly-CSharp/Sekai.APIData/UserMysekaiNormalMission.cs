using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiNormalMission : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiNormalMissionId")]
		public int mysekaiNormalMissionId;

		[global::MessagePack.KeyAttribute("progress")]
		public int progress;

		[global::MessagePack.KeyAttribute("mysekaiMissionStatus")]
		public string mysekaiMissionStatus;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiMissionStatus MissionStatus { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MissionStatus = global::CP.TextUtility.StringToEnum(mysekaiMissionStatus, global::Sekai.MysekaiMissionStatus.not_achieved);
		}

		public UserMysekaiNormalMission(int mysekaiNormalMissionId, int progress, global::Sekai.MysekaiMissionStatus mysekaiMissionStatus)
		{
			this.mysekaiNormalMissionId = mysekaiNormalMissionId;
			this.progress = progress;
			MissionStatus = mysekaiMissionStatus;
			this.mysekaiMissionStatus = mysekaiMissionStatus.ToString();
		}

		public UserMysekaiNormalMission()
		{
		}
	}
}
