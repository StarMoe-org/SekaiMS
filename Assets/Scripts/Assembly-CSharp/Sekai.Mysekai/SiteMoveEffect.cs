namespace Sekai.Mysekai
{
	public class SiteMoveEffect : ManagedEffect
	{
		public override void Emit(EffectModel model)
		{
			transform.position = model.Position;
			Play(model);
		}
	}
}
