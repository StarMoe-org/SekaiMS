using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct UpdatedMysekaiSiteLayoutRequest
	{
		[global::MessagePack.KeyAttribute("MysekaiSiteID")]
		public int mysekaiSiteId;
	}
}
