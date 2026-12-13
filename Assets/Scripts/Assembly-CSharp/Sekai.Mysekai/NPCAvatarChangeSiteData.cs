namespace Sekai.Mysekai
{
	public struct NPCAvatarChangeSiteData
	{
		public NPCAvatarChangeSiteType ChangeSiteType;

		public global::Sekai.MysekaiSiteType TargetSiteType;

		public NPCAvatarPresenter NpcAvatarPresenter;

		public NPCAvatarChangeSiteData(NPCAvatarPresenter npcAvatarPresenter, global::Sekai.MysekaiSiteType targetSiteType, NPCAvatarChangeSiteType changeSiteType)
		{
			this.ChangeSiteType = changeSiteType;
			this.TargetSiteType = targetSiteType;
			this.NpcAvatarPresenter = npcAvatarPresenter;
		}
	}
}
