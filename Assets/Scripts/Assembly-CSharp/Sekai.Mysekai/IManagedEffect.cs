namespace Sekai.Mysekai
{
	public interface IManagedEffect
	{
		void Emit(EffectModel model);

		void Finish();
	}
}
