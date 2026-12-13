using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct UpdatedMysekaiSiteLayoutResponce
	{
		[global::MessagePack.KeyAttribute("MysekaiOwnerUserID")]
		public string mysekaiOwnerUserId;

		[global::MessagePack.KeyAttribute("MysekaiSiteID")]
		public int mysekaiSiteId;
	}
}
