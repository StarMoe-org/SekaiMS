using System;

namespace XLua
{
	[global::System.SerializableAttribute]
	public class LuaException : global::System.Exception
	{
		public LuaException(string message)
			: base(message)
		{
		}
	}
}
