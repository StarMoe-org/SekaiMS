using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkTweetGreeting : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetWithoutRelatedTalkId")]
		public int mysekaiCharacterTalkTweetWithoutRelatedTalkId;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkTweetGreetingConditionId")]
		public int mysekaiCharacterTalkTweetGreetingConditionId;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiCharacterTalkTweetGreetingConditionType MysekaiCharacterTalkTweetGreetingConditionType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiCharacterTalkTweetGreetingConditionType = (global::Sekai.MysekaiCharacterTalkTweetGreetingConditionType)mysekaiCharacterTalkTweetGreetingConditionId;
		}
	}
}
