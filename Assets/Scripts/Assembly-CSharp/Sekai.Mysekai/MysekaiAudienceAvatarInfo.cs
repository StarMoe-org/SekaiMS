using Sekai.Avatar;
using Sekai.Mysekai.Multi;

namespace Sekai.Mysekai
{
	public class MysekaiAudienceAvatarInfo : global::Sekai.Avatar.AvatarInfoBase
	{
		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType> PlayerStatusIconType { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MysekaiSiteType> Place { get; set; }
	}
}
