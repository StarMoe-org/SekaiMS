namespace FUnit
{
	public class GameAction
	{
		public virtual void Activate()
		{
		}

		public virtual bool Update()
		{
			return false;
		}

		public virtual void Kill()
		{
		}
	}
}
