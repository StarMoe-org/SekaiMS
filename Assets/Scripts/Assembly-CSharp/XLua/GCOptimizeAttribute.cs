using System;

namespace XLua
{
	public class GCOptimizeAttribute : global::System.Attribute
	{
		private OptimizeFlag flag;

		public OptimizeFlag Flag => flag;

		public GCOptimizeAttribute(OptimizeFlag flag = OptimizeFlag.Default)
		{
			this.flag = flag;
		}
	}
}
