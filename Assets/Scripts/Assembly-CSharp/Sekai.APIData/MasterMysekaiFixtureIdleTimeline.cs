using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixtureIdleTimeline : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureIdleTimelineType")]
		public string mysekaiFixtureIdleTimelineType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("lotteryWeight")]
		public int lotteryWeight;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureIdleTimelineType FixtureIdleTimelineType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			FixtureIdleTimelineType = global::CP.TextUtility.StringToEnum(mysekaiFixtureIdleTimelineType, global::Sekai.MysekaiFixtureIdleTimelineType.initial);
		}
	}
}
