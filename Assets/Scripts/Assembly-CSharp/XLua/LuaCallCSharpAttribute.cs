using System;

namespace XLua
{
	public class LuaCallCSharpAttribute : global::System.Attribute
	{
		private GenFlag flag;

		public GenFlag Flag => flag;

		public LuaCallCSharpAttribute(GenFlag flag = GenFlag.No)
		{
			this.flag = flag;
		}
	}
}
