namespace Sekai.Mysekai
{
	public abstract class MysekaiContextBase
	{
		protected MysekaiContextParamBase _param;

		public abstract MysekaiContextType MysekaiContextType { get; }

		protected MysekaiContextBase(MysekaiContextParamBase param = null)
		{
			_param = param;
		}

		public abstract void OnEnter();

		public abstract void OnExit();
	}
}
