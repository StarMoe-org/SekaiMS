using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class CreateHarvestLogEventData : MysekaiEventDataBase
	{
		public MysekaiUniqueID TargetObjectUid { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiTool MasterMysekaiTool { get; private set; }

		public StaminaData UseStamina { get; private set; }

		public int TargetObjectDamage { get; private set; }

		public bool IsLastAttack { get; private set; }

		public CreateHarvestLogEventData(MysekaiUniqueID targetObjectUid, StaminaData useStamina, global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool, int damage, bool isLastAttack)
			: base(MysekaiEventType.CreateHarvestLogData)
		{
			MasterMysekaiTool = masterMysekaiTool;
			TargetObjectUid = targetObjectUid;
			UseStamina = useStamina;
			TargetObjectDamage = damage;
			IsLastAttack = isLastAttack;
		}
	}
}
