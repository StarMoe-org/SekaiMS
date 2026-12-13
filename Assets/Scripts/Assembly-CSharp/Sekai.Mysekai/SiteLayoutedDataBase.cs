using System;

namespace Sekai.Mysekai
{
	public abstract class SiteLayoutedDataBase
	{
		public readonly int Id;

		public int LayoutedCount { get; private set; }

		public bool IsEmpty => LayoutedCount < 1;

		public SiteLayoutedDataBase(int id)
		{
			Id = id;
		}

		public virtual void IncrementLayoutedCount()
		{
			LayoutedCount++;
		}

		public virtual void DecrementLayoutedCount()
		{
			LayoutedCount = global::System.Math.Max(LayoutedCount + -1, 0);
		}
	}
}
