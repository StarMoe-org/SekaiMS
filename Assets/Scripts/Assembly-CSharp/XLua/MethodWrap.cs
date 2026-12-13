using System;
using System.Collections.Generic;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua
{
	public class MethodWrap
	{
		private string methodName;

		private global::System.Collections.Generic.List<global::XLua.OverloadMethodWrap> overloads = new global::System.Collections.Generic.List<global::XLua.OverloadMethodWrap>();

		private bool forceCheck;

		public MethodWrap(string methodName, global::System.Collections.Generic.List<global::XLua.OverloadMethodWrap> overloads, bool forceCheck)
		{
			this.methodName = methodName;
			this.overloads = overloads;
			this.forceCheck = forceCheck;
		}

		public int Call(global::System.IntPtr L)
		{
			try
			{
				global::System.Collections.Generic.List<global::XLua.OverloadMethodWrap> list = overloads;
				global::System.Collections.Generic.List<global::XLua.OverloadMethodWrap> list2;
				int num;
				if (list.Count == 1)
				{
					if (list[0].HasDefalutValue)
					{
						list2 = overloads;
						num = 0;
					}
					else
					{
						if (!forceCheck)
						{
							return overloads[0].Call(L);
						}
						list2 = overloads;
						num = 0;
					}
				}
				else
				{
					list2 = overloads;
					num = 0;
				}
				while (num < list2.Count)
				{
					OverloadMethodWrap overloadMethodWrap = list2[num];
					if (!overloadMethodWrap.Check(L))
					{
						list2 = overloads;
						num++;
						continue;
					}
					return overloadMethodWrap.Call(L);
				}
				return global::XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to " + methodName);
			}
			catch (global::System.Exception ex)
			{
				string message;
				string stackTrace;
				if (ex is global::System.Reflection.TargetInvocationException)
				{
					message = ((global::System.Reflection.TargetInvocationException)ex).InnerException.Message;
					stackTrace = ((global::System.Reflection.TargetInvocationException)ex).InnerException.StackTrace;
				}
				else
				{
					message = ex.Message;
					stackTrace = ex.StackTrace;
				}
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + message + ",stack:" + stackTrace);
			}
		}
	}
}
