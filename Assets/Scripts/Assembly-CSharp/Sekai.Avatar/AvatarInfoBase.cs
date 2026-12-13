using CP;
using CP.Realtime;
using Sekai.Core.VirtualLive;
using Sekai.Utility;

namespace Sekai.Avatar
{
	public class AvatarInfoBase
	{
		private string nickName;

		public string UserId { get; private set; }

		public string NickName
		{
			get
			{
				if (global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(UserId))
				{
					return global::Sekai.WordingManager.Get("WORD_DEFAULT_USER_NAME");
				}
				return nickName;
			}
			private set
			{
				nickName = value;
			}
		}

		public bool IsMine { get; private set; }

		public float SqrDistance { get; set; }

		public bool IsVisible { get; set; }

		public float HudScale { get; set; } = 1f;

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Avatar.AvatarData> AvatarData { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.MasterAvatarMotion> AvatarMotion { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float> AnimationSpeed { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Core.VirtualLive.PenlightColorData> RightPenlightColor { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Core.VirtualLive.PenlightColorData> LeftPenlightColor { get; set; }

		public global::Sekai.SuperVirtualLive.PlayerNotifyProperty<float> Alpha { get; set; }

		public void Setup(global::CP.Realtime.NetworkView networkView, global::CP.Realtime.Player player)
		{
			bool flag = (IsMine = networkView.IsMine);
			int num;
			if (player == null)
			{
				num = (flag ? 1 : 0);
			}
			else
			{
				nickName = player.NickName;
				UserId = player.UserId;
				num = (IsMine ? 1 : 0);
			}
			if (num != 0)
			{
				IsVisible = true;
			}
		}

		public void Setup()
		{
			IsMine = true;
			nickName = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.name;
			UserId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId.ToString();
			if (IsMine)
			{
				IsVisible = true;
			}
		}

		public void DebugSetup()
		{
			IsMine = true;
			nickName = "プレイヤー";
			UserId = "1";
			IsVisible = true;
		}
	}
}
