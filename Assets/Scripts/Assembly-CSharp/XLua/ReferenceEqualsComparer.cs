using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace XLua
{
	internal class ReferenceEqualsComparer : global::System.Collections.Generic.IEqualityComparer<object>
	{
		public new bool Equals(object o1, object o2)
		{
			return o1 == o2;
		}

		public int GetHashCode(object obj)
		{
			return global::System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
		}
	}
}
