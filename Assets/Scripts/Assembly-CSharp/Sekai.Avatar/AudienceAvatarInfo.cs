
namespace Sekai.Avatar
{
	public class AudienceAvatarInfo : AvatarInfoBase
	{
		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.SuperVirtualLive.PlayerPropertyConst.Place> Place { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.SuperVirtualLive.PlayerPropertyConst.LobbyStatus> LobbyStatus { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.SuperVirtualLive.NavigationPropertyConst.AreaType> CurrentArea { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<int> SittingBench { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<int> SittingSwing { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<bool> SittingSlide { get; set; }
	}
}
