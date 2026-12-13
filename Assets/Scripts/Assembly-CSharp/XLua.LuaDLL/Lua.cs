using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace XLua.LuaDLL
{
	public class Lua
	{
		private const string LUADLL = "xlua";

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr lua_tothread(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_get_lib_version();

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_gc(global::System.IntPtr L, global::XLua.LuaGCOptions what, int data);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr lua_getupvalue(global::System.IntPtr L, int funcindex, int n);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr lua_setupvalue(global::System.IntPtr L, int funcindex, int n);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_pushthread(global::System.IntPtr L);

		public static bool lua_isfunction(global::System.IntPtr L, int stackPos)
		{
			return lua_type(L, stackPos) == global::XLua.LuaTypes.LUA_TFUNCTION;
		}

		public static bool lua_islightuserdata(global::System.IntPtr L, int stackPos)
		{
			return lua_type(L, stackPos) == global::XLua.LuaTypes.LUA_TLIGHTUSERDATA;
		}

		public static bool lua_istable(global::System.IntPtr L, int stackPos)
		{
			return lua_type(L, stackPos) == global::XLua.LuaTypes.LUA_TTABLE;
		}

		public static bool lua_isthread(global::System.IntPtr L, int stackPos)
		{
			return lua_type(L, stackPos) == global::XLua.LuaTypes.LUA_TTHREAD;
		}

		public static int luaL_error(global::System.IntPtr L, string message)
		{
			int num = xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_setfenv(global::System.IntPtr L, int stackPos);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr luaL_newstate();

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_close(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void luaopen_xlua(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void luaL_openlibs(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern uint xlua_objlen(global::System.IntPtr L, int stackPos);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_createtable(global::System.IntPtr L, int narr, int nrec);

		public static void lua_newtable(global::System.IntPtr L)
		{
			lua_createtable(L, 0, 0);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_getglobal(global::System.IntPtr L, string name);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_setglobal(global::System.IntPtr L, string name);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_getloaders(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_settop(global::System.IntPtr L, int newTop);

		public static void lua_pop(global::System.IntPtr L, int amount)
		{
			lua_settop(L, ~amount);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_insert(global::System.IntPtr L, int newTop);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_remove(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_rawget(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_rawset(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_setmetatable(global::System.IntPtr L, int objIndex);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_rawequal(global::System.IntPtr L, int index1, int index2);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushvalue(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushcclosure(global::System.IntPtr L, global::System.IntPtr fn, int n);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_replace(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_gettop(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::XLua.LuaTypes lua_type(global::System.IntPtr L, int index);

		public static bool lua_isnil(global::System.IntPtr L, int index)
		{
			return lua_type(L, index) == global::XLua.LuaTypes.LUA_TNIL;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool lua_isnumber(global::System.IntPtr L, int index);

		public static bool lua_isboolean(global::System.IntPtr L, int index)
		{
			return lua_type(L, index) == global::XLua.LuaTypes.LUA_TBOOLEAN;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int luaL_ref(global::System.IntPtr L, int registryIndex);

		public static int luaL_ref(global::System.IntPtr L)
		{
			return luaL_ref(L, global::XLua.LuaIndexes.LUA_REGISTRYINDEX);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_rawgeti(global::System.IntPtr L, int tableIndex, long index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_rawseti(global::System.IntPtr L, int tableIndex, long index);

		public static void lua_getref(global::System.IntPtr L, int reference)
		{
			xlua_rawgeti(L, global::XLua.LuaIndexes.LUA_REGISTRYINDEX, reference);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int pcall_prepare(global::System.IntPtr L, int error_func_ref, int func_ref);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void luaL_unref(global::System.IntPtr L, int registryIndex, int reference);

		public static void lua_unref(global::System.IntPtr L, int reference)
		{
			luaL_unref(L, global::XLua.LuaIndexes.LUA_REGISTRYINDEX, reference);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool lua_isstring(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool lua_isinteger(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushnil(global::System.IntPtr L);

		public static void lua_pushstdcallcfunction(global::System.IntPtr L, lua_CSFunction function, int n = 0)
		{
			xlua_push_csharp_function(L, global::System.Runtime.InteropServices.Marshal.GetFunctionPointerForDelegate(function), n);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_upvalueindex(int n);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_pcall(global::System.IntPtr L, int nArgs, int nResults, int errfunc);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern double lua_tonumber(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_tointeger(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern uint xlua_touint(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool lua_toboolean(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr lua_topointer(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr lua_tolstring(global::System.IntPtr L, int index, out global::System.IntPtr strLen);

		public static string lua_tostring(global::System.IntPtr L, int index)
		{
			global::System.IntPtr intPtr = lua_tolstring(L, index, out var strLen);
			if (!(intPtr != (nint)0))
			{
				return null;
			}
			global::System.IntPtr intPtr2 = strLen;
			string text = global::System.Runtime.InteropServices.Marshal.PtrToStringAnsi(intPtr, intPtr2.ToInt32());
			if (text != null)
			{
				return text;
			}
			int num = intPtr2.ToInt32();
			byte[] array = new byte[num];
			global::System.Runtime.InteropServices.Marshal.Copy(intPtr, array, 0, num);
			return global::System.Text.Encoding.UTF8.GetString(array);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr lua_atpanic(global::System.IntPtr L, lua_CSFunction panicf);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushnumber(global::System.IntPtr L, double number);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushboolean(global::System.IntPtr L, bool value);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_pushinteger(global::System.IntPtr L, int value);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_pushuint(global::System.IntPtr L, uint value);

		public static void lua_pushstring(global::System.IntPtr L, string str)
		{
			if (str != null)
			{
				int byteCount = global::System.Text.Encoding.UTF8.GetByteCount(str);
				int num = global::XLua.InternalGlobals.strBuff.Length;
				global::System.Text.Encoding uTF = global::System.Text.Encoding.UTF8;
				byte[] array;
				int size;
				if (byteCount > num)
				{
					array = uTF.GetBytes(str);
					size = array.Length;
				}
				else
				{
					int length = str.Length;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::XLua.InternalGlobals).TypeHandle);
					size = uTF.GetBytes(str, 0, length, global::XLua.InternalGlobals.strBuff, 0);
					array = global::XLua.InternalGlobals.strBuff;
				}
				xlua_pushlstring(L, array, size);
			}
			else
			{
				lua_pushnil(L);
			}
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_pushlstring(global::System.IntPtr L, byte[] str, int size);

		public static void xlua_pushasciistring(global::System.IntPtr L, string str)
		{
			if (str != null)
			{
				int length = str.Length;
				if (length > global::XLua.InternalGlobals.strBuff.Length)
				{
					global::XLua.InternalGlobals.strBuff = new byte[length];
				}
				global::System.Text.Encoding uTF = global::System.Text.Encoding.UTF8;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::XLua.InternalGlobals).TypeHandle);
				xlua_pushlstring(size: uTF.GetBytes(str, 0, length, global::XLua.InternalGlobals.strBuff, 0), L: L, str: global::XLua.InternalGlobals.strBuff);
			}
			else
			{
				lua_pushnil(L);
			}
		}

		public static void lua_pushstring(global::System.IntPtr L, byte[] str)
		{
			if (str != null)
			{
				xlua_pushlstring(L, str, str.Length);
			}
			else
			{
				lua_pushnil(L);
			}
		}

		public static byte[] lua_tobytes(global::System.IntPtr L, int index)
		{
			byte[] array;
			if (lua_type(L, index) != global::XLua.LuaTypes.LUA_TSTRING)
			{
				array = null;
			}
			else
			{
				global::System.IntPtr intPtr = lua_tolstring(L, index, out var strLen);
				if (!(intPtr != (nint)0))
				{
					return null;
				}
				int num = ((global::System.IntPtr)strLen).ToInt32();
				array = new byte[num];
				global::System.Runtime.InteropServices.Marshal.Copy(intPtr, array, 0, num);
			}
			return array;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int luaL_newmetatable(global::System.IntPtr L, string meta);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_pgettable(global::System.IntPtr L, int idx);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_psettable(global::System.IntPtr L, int idx);

		public static void luaL_getmetatable(global::System.IntPtr L, string meta)
		{
			xlua_pushasciistring(L, meta);
			lua_rawget(L, global::XLua.LuaIndexes.LUA_REGISTRYINDEX);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xluaL_loadbuffer(global::System.IntPtr L, byte[] buff, int size, string name);

		public static int luaL_loadbuffer(global::System.IntPtr L, string buff, string name)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(buff);
			return xluaL_loadbuffer(L, bytes, bytes.Length, name);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_tocsobj_safe(global::System.IntPtr L, int obj);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_tocsobj_fast(global::System.IntPtr L, int obj);

		public static int lua_error(global::System.IntPtr L)
		{
			int num = xlua_csharp_error(L);
			return 0;
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool lua_checkstack(global::System.IntPtr L, int extra);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int lua_next(global::System.IntPtr L, int index);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushlightuserdata(global::System.IntPtr L, global::System.IntPtr udata);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr xlua_tag();

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void luaL_where(global::System.IntPtr L, int level);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_tryget_cachedud(global::System.IntPtr L, int key, int cache_ref);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_pushcsobj(global::System.IntPtr L, int key, int meta_ref, bool need_cache, int cache_ref);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int gen_obj_indexer(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int gen_obj_newindexer(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int gen_cls_indexer(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int gen_cls_newindexer(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int get_error_func_ref(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int load_error_func(global::System.IntPtr L, int Ref);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int luaopen_i64lib(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int luaopen_socket_core(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushint64(global::System.IntPtr L, long n);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void lua_pushuint64(global::System.IntPtr L, ulong n);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool lua_isint64(global::System.IntPtr L, int idx);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool lua_isuint64(global::System.IntPtr L, int idx);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern long lua_toint64(global::System.IntPtr L, int idx);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern ulong lua_touint64(global::System.IntPtr L, int idx);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_push_csharp_function(global::System.IntPtr L, global::System.IntPtr fn, int n);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_csharp_str_error(global::System.IntPtr L, string message);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_csharp_error(global::System.IntPtr L);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_int8_t(global::System.IntPtr buff, int offset, byte field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_int8_t(global::System.IntPtr buff, int offset, out byte field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_int16_t(global::System.IntPtr buff, int offset, short field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_int16_t(global::System.IntPtr buff, int offset, out short field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_int32_t(global::System.IntPtr buff, int offset, int field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_int32_t(global::System.IntPtr buff, int offset, out int field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_int64_t(global::System.IntPtr buff, int offset, long field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_int64_t(global::System.IntPtr buff, int offset, out long field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_float(global::System.IntPtr buff, int offset, float field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_float(global::System.IntPtr buff, int offset, out float field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_double(global::System.IntPtr buff, int offset, double field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_double(global::System.IntPtr buff, int offset, out double field);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr xlua_pushstruct(global::System.IntPtr L, uint size, int meta_ref);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern void xlua_pushcstable(global::System.IntPtr L, uint field_count, int meta_ref);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr lua_touserdata(global::System.IntPtr L, int idx);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_gettypeid(global::System.IntPtr L, int idx);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_get_registry_index();

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_pgettable_bypath(global::System.IntPtr L, int idx, string path);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern int xlua_psettable_bypath(global::System.IntPtr L, int idx, string path);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_float2(global::System.IntPtr buff, int offset, float f1, float f2);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_float2(global::System.IntPtr buff, int offset, out float f1, out float f2);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_float3(global::System.IntPtr buff, int offset, float f1, float f2, float f3);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_float3(global::System.IntPtr buff, int offset, out float f1, out float f2, out float f3);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_float4(global::System.IntPtr buff, int offset, float f1, float f2, float f3, float f4);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_float4(global::System.IntPtr buff, int offset, out float f1, out float f2, out float f3, out float f4);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_float5(global::System.IntPtr buff, int offset, float f1, float f2, float f3, float f4, float f5);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_float5(global::System.IntPtr buff, int offset, out float f1, out float f2, out float f3, out float f4, out float f5);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_float6(global::System.IntPtr buff, int offset, float f1, float f2, float f3, float f4, float f5, float f6);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_float6(global::System.IntPtr buff, int offset, out float f1, out float f2, out float f3, out float f4, out float f5, out float f6);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_pack_decimal(global::System.IntPtr buff, int offset, ref decimal dec);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_unpack_decimal(global::System.IntPtr buff, int offset, out byte scale, out byte sign, out int hi32, out ulong lo64);

		public static bool xlua_is_eq_str(global::System.IntPtr L, int index, string str)
		{
			return xlua_is_eq_str(L, index, str, str.Length);
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern bool xlua_is_eq_str(global::System.IntPtr L, int index, string str, int str_len);

		[global::System.Runtime.InteropServices.DllImportAttribute("xlua", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
		public static extern global::System.IntPtr xlua_gl(global::System.IntPtr L);
	}
}
