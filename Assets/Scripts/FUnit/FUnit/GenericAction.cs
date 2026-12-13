using System;

namespace FUnit
{
	public class GenericAction : GameAction
	{
		private readonly global::System.Action onActivate;

		public GenericAction(global::System.Action inOnActivate)
		{
			onActivate = inOnActivate;
		}

		public override void Activate()
		{
			onActivate();
		}
	}
}
