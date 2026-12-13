using System;
using System.Collections.Generic;
using XLua.LuaDLL;

namespace XLua
{
	public class ObjectCheckers
	{
		private global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectCheck> checkersMap = new global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectCheck>();

		private ObjectTranslator translator;

		public ObjectCheckers(ObjectTranslator translator)
		{
			this.translator = translator;
			checkersMap[typeof(sbyte)] = numberCheck;
			checkersMap[typeof(byte)] = numberCheck;
			checkersMap[typeof(short)] = numberCheck;
			checkersMap[typeof(ushort)] = numberCheck;
			checkersMap[typeof(int)] = numberCheck;
			checkersMap[typeof(uint)] = numberCheck;
			checkersMap[typeof(long)] = int64Check;
			checkersMap[typeof(ulong)] = uint64Check;
			checkersMap[typeof(double)] = numberCheck;
			checkersMap[typeof(char)] = numberCheck;
			checkersMap[typeof(float)] = numberCheck;
			checkersMap[typeof(decimal)] = decimalCheck;
			checkersMap[typeof(bool)] = boolCheck;
			checkersMap[typeof(string)] = strCheck;
			checkersMap[typeof(object)] = objectCheck;
			checkersMap[typeof(byte[])] = bytesCheck;
			checkersMap[typeof(global::System.IntPtr)] = intptrCheck;
			checkersMap[typeof(LuaTable)] = luaTableCheck;
			checkersMap[typeof(LuaFunction)] = luaFunctionCheck;
		}

		private static bool objectCheck(global::System.IntPtr L, int idx)
		{
			return true;
		}

		private bool luaTableCheck(global::System.IntPtr L, int idx)
		{
			if (!global::XLua.LuaDLL.Lua.lua_isnil(L, idx))
			{
				if (global::XLua.LuaDLL.Lua.lua_istable(L, idx))
				{
					return true;
				}
				if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
				{
					object obj = translator.SafeGetCSObj(L, idx);
					if (obj == null)
					{
						return false;
					}
					bool flag = obj is LuaTable;
					if (!flag)
					{
						return false;
					}
					LuaTable luaTable = obj as LuaTable;
					return flag;
				}
				return false;
			}
			return true;
		}

		private bool numberCheck(global::System.IntPtr L, int idx)
		{
			return global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TNUMBER;
		}

		private bool decimalCheck(global::System.IntPtr L, int idx)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TNUMBER)
			{
				return true;
			}
			return translator.IsDecimal(L, idx);
		}

		private bool strCheck(global::System.IntPtr L, int idx)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TSTRING)
			{
				return true;
			}
			return global::XLua.LuaDLL.Lua.lua_isnil(L, idx);
		}

		private bool bytesCheck(global::System.IntPtr L, int idx)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) != LuaTypes.LUA_TSTRING)
			{
				if (global::XLua.LuaDLL.Lua.lua_isnil(L, idx))
				{
					return true;
				}
				if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
				{
					return translator.SafeGetCSObj(L, idx) is byte[];
				}
				return false;
			}
			return true;
		}

		private bool boolCheck(global::System.IntPtr L, int idx)
		{
			return global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TBOOLEAN;
		}

		private bool int64Check(global::System.IntPtr L, int idx)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TNUMBER)
			{
				return true;
			}
			return global::XLua.LuaDLL.Lua.lua_isint64(L, idx);
		}

		private bool uint64Check(global::System.IntPtr L, int idx)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TNUMBER)
			{
				return true;
			}
			return global::XLua.LuaDLL.Lua.lua_isuint64(L, idx);
		}

		private bool luaFunctionCheck(global::System.IntPtr L, int idx)
		{
			if (!global::XLua.LuaDLL.Lua.lua_isnil(L, idx))
			{
				if (global::XLua.LuaDLL.Lua.lua_isfunction(L, idx))
				{
					return true;
				}
				if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
				{
					object obj = translator.SafeGetCSObj(L, idx);
					if (obj == null)
					{
						return false;
					}
					bool flag = obj is LuaFunction;
					if (!flag)
					{
						return false;
					}
					LuaFunction luaFunction = obj as LuaFunction;
					return flag;
				}
				return false;
			}
			return true;
		}

		private bool intptrCheck(global::System.IntPtr L, int idx)
		{
			return global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TLIGHTUSERDATA;
		}

		private ObjectCheck genChecker(global::System.Type type)
		{
			ObjectCheck fixTypeCheck = (global::System.IntPtr L, int idx) =>
			{
				if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
				{
					object obj = translator.SafeGetCSObj(L, idx);
					if (obj != null)
					{
						return type.IsAssignableFrom(obj.GetType());
					}
					global::System.Type typeOf = translator.GetTypeOf(L, idx);
					if (!(typeOf != null))
					{
						return false;
					}
					return type.IsAssignableFrom(typeOf);
				}
				return false;
			};
			if (!type.IsAbstract && typeof(global::System.Delegate).IsAssignableFrom(type))
			{
				return (global::System.IntPtr L, int idx) => global::XLua.LuaDLL.Lua.lua_isnil(L, idx) || global::XLua.LuaDLL.Lua.lua_isfunction(L, idx) || fixTypeCheck(L, idx);
			}
			if (type.IsEnum)
			{
				return fixTypeCheck;
			}
			if (type.IsInterface)
			{
				return (global::System.IntPtr L, int idx) => global::XLua.LuaDLL.Lua.lua_isnil(L, idx) || global::XLua.LuaDLL.Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
			}
			if (type.IsClass && type.GetConstructor(global::System.Type.EmptyTypes) != null)
			{
				return (global::System.IntPtr L, int idx) => global::XLua.LuaDLL.Lua.lua_isnil(L, idx) || global::XLua.LuaDLL.Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
			}
			if (type.IsValueType)
			{
				return (global::System.IntPtr L, int idx) => global::XLua.LuaDLL.Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
			}
			if (type.IsArray)
			{
				return (global::System.IntPtr L, int idx) => global::XLua.LuaDLL.Lua.lua_isnil(L, idx) || global::XLua.LuaDLL.Lua.lua_istable(L, idx) || fixTypeCheck(L, idx);
			}
			return (global::System.IntPtr L, int idx) => global::XLua.LuaDLL.Lua.lua_isnil(L, idx) || fixTypeCheck(L, idx);
		}

		public ObjectCheck genNullableChecker(ObjectCheck oc)
		{
			return (global::System.IntPtr L, int idx) => global::XLua.LuaDLL.Lua.lua_isnil(L, idx) || oc(L, idx);
		}

		public ObjectCheck GetChecker(global::System.Type type)
		{
			global::System.Type type2 = (type.IsByRef ? type.GetElementType() : type);
			global::System.Type underlyingType = global::System.Nullable.GetUnderlyingType(type2);
			ObjectCheck objectCheck;
			ObjectCheck value;
			if (underlyingType != null)
			{
				objectCheck = genNullableChecker(GetChecker(underlyingType));
			}
			else if (checkersMap.TryGetValue(type2, out value))
			{
				objectCheck = value;
			}
			else
			{
				objectCheck = genChecker(type2);
				checkersMap.Add(type2, objectCheck);
			}
			return objectCheck;
		}
	}
}
