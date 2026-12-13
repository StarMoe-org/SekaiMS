namespace Sekai.Mysekai
{
	public class OnShotEffect : ManagedEffect
	{
		public override void Emit(EffectModel model)
		{
			transform.position = model.Position;
			Play(model);
		}

		private void Update()
		{
			if (IsActive && !_particleSystem.isPlaying)
			{
				Stop();
				Finish();
			}
		}
	}
}
