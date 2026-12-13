using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public interface ISingleActionObject
	{
		void PlayDamageEffect();

		void PlaySE();

		void BoostOrEnhanceStaminaDamageEffect();

		void OnCollisionEnter();

		void OnCollisionExit();

		global::Cysharp.Threading.Tasks.UniTask PostStartAction();
	}
}
