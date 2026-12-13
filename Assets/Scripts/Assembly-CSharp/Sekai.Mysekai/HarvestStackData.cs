using CP;
using Sekai.ApiData;
using Sekai.Mysekai.Site;

namespace Sekai.Mysekai
{
	public class HarvestStackData : IHarvestActionStack
	{
		public MysekaiConstants.HarvestActionStackType ActionStackType => MysekaiConstants.HarvestActionStackType.Harvest;

		public HarvestObjectModel HarvestObjectModel { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiTool MasterMysekaiTool { get; private set; }

		public StaminaData UseStamina { get; private set; }

		public int SiteId { get; private set; }

		public int TargetObjectDamage { get; private set; }

		public bool IsLastAttack { get; private set; }

		public HarvestStackData(HarvestObjectModel harvestObjectModel, global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool, StaminaData useStamina, int damage, bool isLastAttack)
		{
			HarvestObjectModel = harvestObjectModel.Copy();
			MasterMysekaiTool = masterMysekaiTool;
			int id = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType).id;
			UseStamina = useStamina;
			SiteId = id;
			TargetObjectDamage = damage;
			IsLastAttack = isLastAttack;
		}
	}
}
