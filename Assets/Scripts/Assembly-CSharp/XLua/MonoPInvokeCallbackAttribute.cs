using System;

namespace XLua
{
	public class MonoPInvokeCallbackAttribute : global::System.Attribute
	{
		private global::System.Type type;

		public MonoPInvokeCallbackAttribute(global::System.Type t)
		{
			type = t;
		}
	}
}
