using System;
using XLua.LuaDLL;

namespace XLua
{
	public abstract class LuaBase : global::System.IDisposable
	{
		protected bool disposed;

		protected readonly int luaReference;

		protected readonly LuaEnv luaEnv;

		public LuaBase(int reference, LuaEnv luaenv)
		{
			luaEnv = luaenv;
			luaReference = reference;
		}

		~LuaBase()
		{
			Dispose(disposeManagedResources: false);
		}

		public void Dispose()
		{
			Dispose(disposeManagedResources: true);
			global::System.GC.SuppressFinalize(this);
		}

		public virtual void Dispose(bool disposeManagedResources)
		{
			if (disposed)
			{
				return;
			}
			int num = luaReference;
			if (num != 0)
			{
				bool flag = this is DelegateBridgeBase;
				bool is_delegate;
				int num2;
				if (!flag)
				{
					is_delegate = false;
					num2 = 0;
				}
				else
				{
					DelegateBridgeBase delegateBridgeBase = this as DelegateBridgeBase;
					bool flag2 = flag;
					num2 = (flag ? 1 : 0) & 1;
					is_delegate = flag2;
				}
				LuaEnv luaEnv = this.luaEnv;
				if (disposeManagedResources)
				{
					luaEnv.translator.ReleaseLuaBase(luaEnv.L, luaReference, is_delegate);
				}
				else
				{
					luaEnv.equeueGCAction(new LuaEnv.GCAction
					{
						Reference = num,
						IsDelegate = (num2 != 0)
					});
				}
			}
			disposed = true;
		}

		public override bool Equals(object o)
		{
			if (o != null)
			{
				if (!(GetType() == o.GetType()))
				{
					return false;
				}
				if (!(o is LuaBase))
				{
					throw new global::System.InvalidCastException();
				}
				LuaBase luaBase = o as LuaBase;
				global::System.IntPtr l = luaEnv.L;
				if (l != luaBase.luaEnv.L)
				{
					return false;
				}
				int newTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
				global::XLua.LuaDLL.Lua.lua_getref(l, luaBase.luaReference);
				global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
				int num = global::XLua.LuaDLL.Lua.lua_rawequal(l, -1, -2);
				global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
				return num != 0;
			}
			return false;
		}

		public override int GetHashCode()
		{
			global::XLua.LuaDLL.Lua.lua_getref(luaEnv.L, luaReference);
			global::System.IntPtr intPtr = global::XLua.LuaDLL.Lua.lua_topointer(luaEnv.L, -1);
			global::XLua.LuaDLL.Lua.lua_pop(luaEnv.L, 1);
			return intPtr.ToInt32();
		}

		internal virtual void push(global::System.IntPtr L)
		{
			global::XLua.LuaDLL.Lua.lua_getref(L, luaReference);
		}
	}
}
