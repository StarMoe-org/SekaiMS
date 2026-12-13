using System.Runtime.CompilerServices;
using System.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using XLua.LuaDLL;

namespace XLua
{
	public class LuaTable : LuaBase
	{
		[global::System.ObsoleteAttribute("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
		public object this[string field]
		{
			get
			{
				return GetInPath<object>(field);
			}
			set
			{
				SetInPath(field, value);
			}
		}

		[global::System.ObsoleteAttribute("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
		public object this[object field]
		{
			get
			{
				return Get<object>(field);
			}
			set
			{
				Set(field, value);
			}
		}

		public int Length
		{
			get
			{
				global::System.IntPtr l = luaEnv.L;
				int newTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
				global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
				uint result = global::XLua.LuaDLL.Lua.xlua_objlen(l, -1);
				global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
				return (int)result;
			}
		}

		public LuaTable(int reference, LuaEnv luaenv)
			: base(reference, luaenv)
		{
		}

		public void Get<TKey, TValue>(TKey key, out TValue value)
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int newTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, key);
			global::System.Exception ex2;
			if (global::XLua.LuaDLL.Lua.xlua_pgettable(l, -2) == 0)
			{
				LuaTypes luaTypes = global::XLua.LuaDLL.Lua.lua_type(l, -1);
				global::System.Type typeFromHandle = typeof(TValue);
				if (luaTypes != LuaTypes.LUA_TNIL || !typeFromHandle.IsValueType())
				{
					try
					{
						translator.Get(l, -1, out value);
						return;
					}
					catch (global::System.Exception ex)
					{
						throw ex;
					}
					finally
					{
						global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
					}
				}
				ex2 = new global::System.InvalidCastException("can not assign nil to " + typeFromHandle.GetFriendlyName());
			}
			else
			{
				string text = global::XLua.LuaDLL.Lua.lua_tostring(l, -1);
				global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
				ex2 = new global::System.Exception("get field [" + key?.ToString() + "] error:" + text);
			}
			throw ex2;
		}

		public bool ContainsKey<TKey>(TKey key)
		{
			TKey val = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int newTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			translator.PushByType(l, key);
			if (global::XLua.LuaDLL.Lua.xlua_pgettable(l, -2) == 0)
			{
				LuaTypes luaTypes = global::XLua.LuaDLL.Lua.lua_type(l, -1);
				global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
				return luaTypes != LuaTypes.LUA_TNIL;
			}
			string text = global::XLua.LuaDLL.Lua.lua_tostring(l, -1);
			global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
			throw new global::System.Exception("get field [" + ((TKey)key)?.ToString() + "] error:" + text);
		}

		public void Set<TKey, TValue>(TKey key, TValue value)
		{
			global::System.IntPtr l = base.luaEnv.L;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			LuaEnv luaEnv = base.luaEnv;
			int reference = luaReference;
			ObjectTranslator translator = luaEnv.translator;
			global::XLua.LuaDLL.Lua.lua_getref(l, reference);
			translator.PushByType(l, key);
			translator.PushByType(l, value);
			if (global::XLua.LuaDLL.Lua.xlua_psettable(l, -3) != 0)
			{
				base.luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public T GetInPath<T>(string path)
		{
			T v = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			if (global::XLua.LuaDLL.Lua.xlua_pgettable_bypath(l, -1, path) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
				throw null;
			}
			if (global::XLua.LuaDLL.Lua.lua_type(l, -1) == LuaTypes.LUA_TNIL && typeof(T).IsValueType())
			{
				throw new global::System.InvalidCastException("can not assign nil to " + typeof(T).GetFriendlyName());
			}
			try
			{
				translator.Get(l, -1, out v);
				return v;
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
			finally
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public void SetInPath<T>(string path, T val)
		{
			global::System.IntPtr l = luaEnv.L;
			int num = global::XLua.LuaDLL.Lua.lua_gettop(l);
			global::XLua.LuaDLL.Lua.lua_getref(l, luaReference);
			luaEnv.translator.PushByType(l, val);
			if (global::XLua.LuaDLL.Lua.xlua_psettable_bypath(l, -2, path) != 0)
			{
				luaEnv.ThrowExceptionFromError(num);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, num);
			}
		}

		public void ForEach<TKey, TValue>(global::System.Action<TKey, TValue> action)
		{
			TKey v = default;
			TValue v2 = default;
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			int newTop = global::XLua.LuaDLL.Lua.lua_gettop(l);
			int reference = luaReference;
			try
			{
				global::XLua.LuaDLL.Lua.lua_getref(l, reference);
				global::XLua.LuaDLL.Lua.lua_pushnil(l);
				while (true)
				{
					if (global::XLua.LuaDLL.Lua.lua_next(l, -2) == 0)
					{
						return;
					}
					if (translator.Assignable<TKey>(l, -2))
					{
						translator.Get(l, -2, out v);
						translator.Get(l, -1, out v2);
						if (action == null)
						{
							break;
						}
						action(v, v2);
					}
					global::XLua.LuaDLL.Lua.lua_pop(l, 1);
				}
				throw new global::System.NullReferenceException();
			}
			finally
			{
				global::XLua.LuaDLL.Lua.lua_settop(l, newTop);
			}
		}

		public global::System.Collections.IEnumerable GetKeys()
		{
			LuaTable luaTable = this;
			global::System.IntPtr L = luaTable.luaEnv.L;
			ObjectTranslator translator = luaTable.luaEnv.translator;
			int oldTop = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.lua_getref(L, luaTable.luaReference);
			global::XLua.LuaDLL.Lua.lua_pushnil(L);
			while (global::XLua.LuaDLL.Lua.lua_next(L, -2) != 0)
			{
				yield return translator.GetObject(L, -2);
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			}
			global::XLua.LuaDLL.Lua.lua_settop(L, oldTop);
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetKeys_003Ed__16<>))]
		public global::System.Collections.Generic.IEnumerable<T> GetKeys<T>()
		{
			_003CGetKeys_003Ed__16<T> obj = new _003CGetKeys_003Ed__16<T>(-2);
			obj._003C_003E4__this = this;
			return obj;
		}

		[global::System.ObsoleteAttribute("use no boxing version: Get<TKey, TValue> !")]
		public T Get<T>(object key)
		{
			Get<object, T>(key, out var value);
			return value;
		}

		public TValue Get<TKey, TValue>(TKey key)
		{
			TValue value = default;
			Get<TKey, TValue>(key, out value);
			return value;
		}

		public TValue Get<TValue>(string key)
		{
			Get<string, TValue>(key, out var value);
			return value;
		}

		public void SetMetaTable(LuaTable metaTable)
		{
			push(luaEnv.L);
			metaTable.push(luaEnv.L);
			int num = global::XLua.LuaDLL.Lua.lua_setmetatable(luaEnv.L, -2);
			global::XLua.LuaDLL.Lua.lua_pop(luaEnv.L, 1);
		}

		public T Cast<T>()
		{
			global::System.IntPtr l = luaEnv.L;
			ObjectTranslator translator = luaEnv.translator;
			push(l);
			T result = (T)translator.GetObject(l, -1, typeof(T));
			global::XLua.LuaDLL.Lua.lua_pop(luaEnv.L, 1);
			return result;
		}

		internal override void push(global::System.IntPtr L)
		{
			global::XLua.LuaDLL.Lua.lua_getref(L, luaReference);
		}

		public override string ToString()
		{
			return "table :" + luaReference;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetKeys_003Ed__16<T> : global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<T>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal T _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public LuaTable _003C_003E4__this;

			internal global::System.IntPtr _003CL_003E5__2;

			internal ObjectTranslator _003Ctranslator_003E5__3;

			internal int _003ColdTop_003E5__4;

			T global::System.Collections.Generic.IEnumerator<T>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CGetKeys_003Ed__16(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				T v = default;
				int num = _003C_003E1__state;
				ref LuaTable reference = ref _003C_003E4__this;
				if (num != 1)
				{
					if (num != 0)
					{
						return false;
					}
					LuaTable luaTable = reference;
					_003C_003E1__state = -1;
					global::System.IntPtr l = luaTable.luaEnv.L;
					_003CL_003E5__2 = l;
					ObjectTranslator translator = luaTable.luaEnv.translator;
					_003Ctranslator_003E5__3 = translator;
					int num2 = global::XLua.LuaDLL.Lua.lua_gettop(_003CL_003E5__2);
					_003ColdTop_003E5__4 = num2;
					global::XLua.LuaDLL.Lua.lua_getref(_003CL_003E5__2, luaTable.luaReference);
					global::XLua.LuaDLL.Lua.lua_pushnil(_003CL_003E5__2);
				}
				else
				{
					_003C_003E1__state = -1;
					goto IL_01c0;
				}
				IL_01eb:
				if (global::XLua.LuaDLL.Lua.lua_next(_003CL_003E5__2, -2) == 0)
				{
					global::XLua.LuaDLL.Lua.lua_settop(_003CL_003E5__2, _003ColdTop_003E5__4);
					return false;
				}
				ObjectTranslator objectTranslator = _003Ctranslator_003E5__3;
				ref global::System.IntPtr reference2 = ref _003CL_003E5__2;
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (objectTranslator.Assignable<T>(reference2, -2))
				{
					ObjectTranslator objectTranslator2 = _003Ctranslator_003E5__3;
					ref global::System.IntPtr reference3 = ref _003CL_003E5__2;
					if (objectTranslator2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					objectTranslator2.Get(reference3, -2, out v);
					_003C_003E2__current = v;
					_003C_003E1__state = 1;
					return true;
				}
				IL_01c0:
				global::XLua.LuaDLL.Lua.lua_pop(_003CL_003E5__2, 1);
				goto IL_01eb;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<T> global::System.Collections.Generic.IEnumerable<T>.GetEnumerator()
			{
				_003CGetKeys_003Ed__16<T> obj;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == global::System.Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					obj = this;
				}
				else
				{
					obj = new _003CGetKeys_003Ed__16<T>(0);
					LuaTable luaTable = _003C_003E4__this;
					obj._003C_003E4__this = luaTable;
				}
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<T>)this).GetEnumerator();
			}
		}
	}
}
