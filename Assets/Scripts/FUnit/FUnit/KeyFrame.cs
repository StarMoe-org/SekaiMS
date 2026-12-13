namespace FUnit
{
	public class KeyFrame<TValue>
	{
		public int frame;

		public TValue value;

		public KeyFrame(int inFrame, TValue inValue)
		{
			value = inValue;
			frame = inFrame;
		}
	}
}
