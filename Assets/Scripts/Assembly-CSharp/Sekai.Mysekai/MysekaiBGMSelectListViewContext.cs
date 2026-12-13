namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectListViewContext
	{
		public float ViewportSize { get; private set; }

		public void Setup(float viewportSize)
		{
			ViewportSize = viewportSize;
		}
	}
}
