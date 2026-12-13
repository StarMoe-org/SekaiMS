using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkCondition : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditionType")]
		public string mysekaiCharacterTalkConditionType;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkConditionTypeValue")]
		public int mysekaiCharacterTalkConditionTypeValue;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiCharacterTalkConditionType CharacterTalkConditionType { get; private set; }

		public MasterMysekaiFixture GetMasterFixture()
		{
			if (CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(mysekaiCharacterTalkConditionTypeValue);
			}
			global::CP.LogUtility.LogError($"家具の指定がないタイプで家具取得をしようとしています。 MasterMysekaiCharacterTalkConditionId:{id} type:{CharacterTalkConditionType}");
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			CharacterTalkConditionType = global::CP.TextUtility.StringToEnum(mysekaiCharacterTalkConditionType, global::Sekai.MysekaiCharacterTalkConditionType.read_event_story_episode_id);
		}
	}
}
