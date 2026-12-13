using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteBgm : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaBrightnessType")]
		public string mysekaiPhenomenaBrightnessType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("cue")]
		public string cue;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiPhenomenaBrightnessType PhenomenaBrightnessType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			PhenomenaBrightnessType = global::CP.TextUtility.StringToEnum(mysekaiPhenomenaBrightnessType, global::Sekai.MysekaiPhenomenaBrightnessType.normal);
		}
	}
}
