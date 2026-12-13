using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiOptionSettingData
	{
		[global::MessagePack.KeyAttribute("MysekaiImageQualityType")]
		public MysekaiImageQualityType MysekaiImageQualityType { get; set; } = MysekaiImageQualityType.normal;

		[global::MessagePack.KeyAttribute("MysekaiFpsQualityType")]
		public MysekaiFpsQualityType MysekaiFpsQualityType { get; set; }

		[global::MessagePack.KeyAttribute("MysekaiConvertFxitureNotificationType")]
		public MysekaiConvertFxitureNotificationType MysekaiConvertFixtureNotificationType { get; set; }

		[global::MessagePack.KeyAttribute("BulkHarvestCheckedTargetIds")]
		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> BulkHarvestCheckedTargetIds { get; set; } = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();
	}
}
