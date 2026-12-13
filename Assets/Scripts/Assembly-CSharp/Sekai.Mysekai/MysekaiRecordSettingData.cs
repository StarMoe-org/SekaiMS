using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiRecordSettingData
	{
		[global::MessagePack.KeyAttribute("VocalId")]
		public int VocalId { get; set; }
	}
}
