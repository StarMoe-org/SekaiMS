namespace Sekai.Avatar
{
	public struct AvatarMotionData
	{
		public string assetbundleName;

		public bool syncMusicFlg;

		public AvatarMotionData(global::Sekai.MasterAvatarMotion motion)
		{
			assetbundleName = motion.assetbundleName;
			syncMusicFlg = motion.syncMusicFlg;
		}
	}
}
