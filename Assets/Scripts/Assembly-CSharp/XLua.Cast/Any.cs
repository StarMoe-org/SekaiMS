namespace XLua.Cast
{
	public class Any<T> : global::XLua.RawObject
	{
		private T mTarget;

		public object Target => mTarget;

		public Any(T i)
		{
			mTarget = i;
		}
	}
}
