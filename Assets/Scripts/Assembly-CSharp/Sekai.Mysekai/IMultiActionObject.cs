namespace Sekai.Mysekai
{
	public interface IMultiActionObject
	{
		void PlayDamageNormalEffect(int effectID);

		void PlayHitSE();

		void PlayDamageLastAttackEffect();

		void BoostOrEnhanceStaminaDamageEffect(int effectId);

		void PlayLastAttackSE();

		void PlayRareObjectBreakSE();

		void OnHarvestAreaEnter();

		void OnHarvestAreaExit();

		void PostStartAction();
	}
}
