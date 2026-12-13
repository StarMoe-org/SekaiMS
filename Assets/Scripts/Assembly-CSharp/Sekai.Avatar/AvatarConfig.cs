using System;
using System.Collections.Generic;
using CP;

namespace Sekai.Avatar
{
	public class AvatarConfig
	{
		public static readonly global::Sekai.MasterAvatarMotion IdleMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(1);

		public static readonly global::Sekai.MasterAvatarMotion WalkMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(36);

		public static readonly global::Sekai.MasterAvatarMotion RunMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(37);

		public static readonly global::Sekai.MasterAvatarMotion ClapMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(38);

		public static readonly global::Sekai.MasterAvatarMotion MysekaiIdleMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(42);

		public static readonly global::Sekai.MasterAvatarMotion MysekaiDashMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(43);

		public static readonly global::Sekai.MasterAvatarMotion MysekaiWalkMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(44);

		public static readonly AvatarMotionData GestureIdleMotion;

		public static readonly AvatarMotionData GestureSwingMotion;

		public static readonly AvatarMotionData GestureSwingMineMotion;

		public static readonly AvatarMotionData GestureSasageMotion;

		public static readonly AvatarMotionData GestureWaveMotion;

		public static readonly AvatarMotionData SitMotion;

		public const int ANIMATION_LAYER_BASE = 0;

		public const int ANIMATION_LAYER_PENLIGHT = 1;

		public const string LeftPenlightRootName = "Penlight_01_L";

		public const string RightPenlightRootName = "Penlight_01_R";

		public const string HeadRootName = "Head";

		public const string AccessoryRootName = "Accessory_face";

		public static readonly global::System.Collections.Generic.Dictionary<int, float> PLAYABLE_UPDATE_LEVEL_TABLE;

		public static readonly global::System.Collections.Generic.Dictionary<int, float> AnimationSkipTimeTable;

		public const int PLAYABLE_UPDATE_CHECK_SKIP_FRAME = 2;

		public const float PLAYABLE_UPDATE_JITTER = 1f / 15f;

		public static AvatarMotionData GetGestureMotion(GestureType type)
		{
			string assetbundleName;
			bool syncMusicFlg;
			if ((uint)(type + -1) <= 3u)
			{
				switch (type + -1)
				{
				case GestureType.Sasage:
					assetbundleName = GestureWaveMotion.assetbundleName;
					syncMusicFlg = GestureWaveMotion.syncMusicFlg;
					break;
				case GestureType.SwingMine:
					assetbundleName = GestureSasageMotion.assetbundleName;
					syncMusicFlg = GestureSasageMotion.syncMusicFlg;
					break;
				case GestureType.Swing:
					assetbundleName = GestureSwingMineMotion.assetbundleName;
					syncMusicFlg = GestureSwingMineMotion.syncMusicFlg;
					break;
				default:
					assetbundleName = GestureSwingMotion.assetbundleName;
					syncMusicFlg = GestureSwingMotion.syncMusicFlg;
					break;
				}
			}
			else
			{
				assetbundleName = GestureIdleMotion.assetbundleName;
				syncMusicFlg = GestureIdleMotion.syncMusicFlg;
			}
			return new AvatarMotionData
			{
				assetbundleName = assetbundleName,
				syncMusicFlg = syncMusicFlg
			};
		}

		static AvatarConfig()
		{
			global::Sekai.MasterAvatarMotion idleMotion = IdleMotion;
			AvatarMotionData avatarMotionData = default;
			GestureIdleMotion = new AvatarMotionData(idleMotion);
			GestureSwingMotion = new AvatarMotionData
			{
				assetbundleName = "gesture_avatar_swing"
			};
			GestureSwingMineMotion = new AvatarMotionData
			{
				assetbundleName = "gesture_avatar_swing_mine"
			};
			GestureSasageMotion = new AvatarMotionData
			{
				assetbundleName = "gesture_avatar_sasage"
			};
			GestureWaveMotion = new AvatarMotionData
			{
				assetbundleName = "gesture_avatar_wave"
			};
			SitMotion = new AvatarMotionData
			{
				assetbundleName = "motion_avatar_sit"
			};
			PLAYABLE_UPDATE_LEVEL_TABLE = new global::System.Collections.Generic.Dictionary<int, float>
			{
				{ 0, 25f },
				{ 1, 121f },
				{ 2, 256f }
			};
			AnimationSkipTimeTable = new global::System.Collections.Generic.Dictionary<int, float>
			{
				{ 0, 0f },
				{
					1,
					71f / (226f * (float)3.141592653589793)
				},
				{ 2, 0.20000002f },
				{
					3,
					2f / 3f
				}
			};
		}
	}
}
