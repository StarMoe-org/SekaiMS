using System;
using System.Collections.Generic;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class SystemCollectionsGenericList_1_SystemInt32_Wrap
	{
		public static void __Register(global::System.IntPtr L)
		{
			global::XLua.ObjectTranslator translator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
			global::System.Type typeFromHandle = typeof(global::System.Collections.Generic.List<int>);
			global::XLua.Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 29, 2, 1);
			global::XLua.Utils.RegisterFunc(L, -3, "Add", _m_Add);
			global::XLua.Utils.RegisterFunc(L, -3, "AddRange", _m_AddRange);
			global::XLua.Utils.RegisterFunc(L, -3, "AsReadOnly", _m_AsReadOnly);
			global::XLua.Utils.RegisterFunc(L, -3, "BinarySearch", _m_BinarySearch);
			global::XLua.Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
			global::XLua.Utils.RegisterFunc(L, -3, "Contains", _m_Contains);
			global::XLua.Utils.RegisterFunc(L, -3, "CopyTo", _m_CopyTo);
			global::XLua.Utils.RegisterFunc(L, -3, "Exists", _m_Exists);
			global::XLua.Utils.RegisterFunc(L, -3, "Find", _m_Find);
			global::XLua.Utils.RegisterFunc(L, -3, "FindAll", _m_FindAll);
			global::XLua.Utils.RegisterFunc(L, -3, "FindIndex", _m_FindIndex);
			global::XLua.Utils.RegisterFunc(L, -3, "FindLast", _m_FindLast);
			global::XLua.Utils.RegisterFunc(L, -3, "FindLastIndex", _m_FindLastIndex);
			global::XLua.Utils.RegisterFunc(L, -3, "ForEach", _m_ForEach);
			global::XLua.Utils.RegisterFunc(L, -3, "GetEnumerator", _m_GetEnumerator);
			global::XLua.Utils.RegisterFunc(L, -3, "GetRange", _m_GetRange);
			global::XLua.Utils.RegisterFunc(L, -3, "IndexOf", _m_IndexOf);
			global::XLua.Utils.RegisterFunc(L, -3, "Insert", _m_Insert);
			global::XLua.Utils.RegisterFunc(L, -3, "InsertRange", _m_InsertRange);
			global::XLua.Utils.RegisterFunc(L, -3, "LastIndexOf", _m_LastIndexOf);
			global::XLua.Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
			global::XLua.Utils.RegisterFunc(L, -3, "RemoveAll", _m_RemoveAll);
			global::XLua.Utils.RegisterFunc(L, -3, "RemoveAt", _m_RemoveAt);
			global::XLua.Utils.RegisterFunc(L, -3, "RemoveRange", _m_RemoveRange);
			global::XLua.Utils.RegisterFunc(L, -3, "Reverse", _m_Reverse);
			global::XLua.Utils.RegisterFunc(L, -3, "Sort", _m_Sort);
			global::XLua.Utils.RegisterFunc(L, -3, "ToArray", _m_ToArray);
			global::XLua.Utils.RegisterFunc(L, -3, "TrimExcess", _m_TrimExcess);
			global::XLua.Utils.RegisterFunc(L, -3, "TrueForAll", _m_TrueForAll);
			global::XLua.Utils.RegisterFunc(L, -2, "Capacity", _g_get_Capacity);
			global::XLua.Utils.RegisterFunc(L, -2, "Count", _g_get_Count);
			global::XLua.Utils.RegisterFunc(L, -1, "Capacity", _s_set_Capacity);
			global::XLua.Utils.EndObjectRegister(typeFromHandle, L, translator, __CSIndexer, __NewIndexer, null, null, null);
			global::XLua.Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
			global::XLua.Utils.EndClassRegister(typeFromHandle, L, translator);
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int __CreateInstance(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				if (global::XLua.LuaDLL.Lua.lua_gettop(L) == 1)
				{
					objectTranslator.Push(L, new global::System.Collections.Generic.List<int>());
					return 1;
				}
				if (global::XLua.LuaDLL.Lua.lua_gettop(L) == 2 && global::XLua.LuaDLL.Lua.lua_type(L, 2) == global::XLua.LuaTypes.LUA_TNUMBER)
				{
					objectTranslator.Push(L, new global::System.Collections.Generic.List<int>(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
					return 1;
				}
				if (global::XLua.LuaDLL.Lua.lua_gettop(L) == 2 && objectTranslator.Assignable<global::System.Collections.Generic.IEnumerable<int>>(L, 2))
				{
					object obj = objectTranslator.GetObject(L, 2, typeof(global::System.Collections.Generic.IEnumerable<int>));
					global::System.Collections.Generic.IEnumerable<int> enumerable;
					if (obj != null)
					{
						enumerable = obj as global::System.Collections.Generic.IEnumerable<int>;
						if (enumerable == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						enumerable = null;
					}
					objectTranslator.Push(L, new global::System.Collections.Generic.List<int>(enumerable));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to System.Collections.Generic.List<int> constructor!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int __CSIndexer(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<global::System.Collections.Generic.List<int>>(L, 1) && global::XLua.LuaDLL.Lua.lua_type(L, 2) == global::XLua.LuaTypes.LUA_TNUMBER)
				{
					object obj = objectTranslator.FastGetCSObj(L, 1);
					if (obj != null)
					{
						bool flag = obj is global::System.Collections.Generic.List<int>;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
					int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
					global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: true);
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2[index]);
					return 2;
				}
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: false);
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int __NewIndexer(global::System.IntPtr L)
		{
			global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
			try
			{
				if (objectTranslator.Assignable<global::System.Collections.Generic.List<int>>(L, 1) && global::XLua.LuaDLL.Lua.lua_type(L, 2) == global::XLua.LuaTypes.LUA_TNUMBER && global::XLua.LuaDLL.Lua.lua_type(L, 3) == global::XLua.LuaTypes.LUA_TNUMBER)
				{
					object obj = objectTranslator.FastGetCSObj(L, 1);
					int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
					int value = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
					((global::System.Collections.Generic.List<int>)obj)[index] = value;
					global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: true);
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: false);
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Add(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int item = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				((global::System.Collections.Generic.List<int>)obj).Add(item);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_AddRange(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				object obj2 = objectTranslator.GetObject(L, 2, typeof(global::System.Collections.Generic.IEnumerable<int>));
				global::System.Collections.Generic.IEnumerable<int> enumerable;
				if (obj2 != null)
				{
					enumerable = obj2 as global::System.Collections.Generic.IEnumerable<int>;
					if (enumerable == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					enumerable = null;
				}
				list2.AddRange(enumerable);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_AsReadOnly(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.Push(L, ((global::System.Collections.Generic.List<int>)objectTranslator.FastGetCSObj(L, 1)).AsReadOnly());
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_BinarySearch(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 5:
				{
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 4) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Collections.Generic.IComparer<int>>(L, 5))
					{
						break;
					}
					int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
					int count = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
					int item = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
					object obj2 = objectTranslator.GetObject(L, 5, typeof(global::System.Collections.Generic.IComparer<int>));
					global::System.Collections.Generic.IComparer<int> comparer;
					if (obj2 != null)
					{
						comparer = obj2 as global::System.Collections.Generic.IComparer<int>;
						if (comparer == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						comparer = null;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.BinarySearch(index, count, item, comparer));
					return 1;
				}
				case 3:
				{
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Collections.Generic.IComparer<int>>(L, 3))
					{
						break;
					}
					int item2 = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
					object obj3 = objectTranslator.GetObject(L, 3, typeof(global::System.Collections.Generic.IComparer<int>));
					global::System.Collections.Generic.IComparer<int> comparer2;
					if (obj3 != null)
					{
						comparer2 = obj3 as global::System.Collections.Generic.IComparer<int>;
						if (comparer2 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						comparer2 = null;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.BinarySearch(item2, comparer2));
					return 1;
				}
				case 2:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.BinarySearch(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to System.Collections.Generic.List<int>.BinarySearch!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Clear(global::System.IntPtr L)
		{
			global::System.Collections.Generic.List<int> list;
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(obj is global::System.Collections.Generic.List<int>))
				{
					throw new global::System.InvalidCastException();
				}
				list = obj as global::System.Collections.Generic.List<int>;
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			list.Clear();
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Contains(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int item = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, ((global::System.Collections.Generic.List<int>)obj).Contains(item));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_CopyTo(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 5:
				{
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<int[]>(L, 3) || global::XLua.LuaDLL.Lua.lua_type(L, 4) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 5) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
					object obj3 = objectTranslator.GetObject(L, 3, typeof(int[]));
					int[] array2;
					if (obj3 != null)
					{
						array2 = obj3 as int[];
						if (array2 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						array2 = null;
					}
					list2.CopyTo(index, array2, global::XLua.LuaDLL.Lua.xlua_tointeger(L, 4), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 5));
					return 0;
				}
				case 3:
				{
					if (!objectTranslator.Assignable<int[]>(L, 2) || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					object obj4 = objectTranslator.GetObject(L, 2, typeof(int[]));
					int[] array3;
					if (obj4 != null)
					{
						array3 = obj4 as int[];
						if (array3 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						array3 = null;
					}
					list2.CopyTo(array3, global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
					return 0;
				}
				case 2:
				{
					if (!objectTranslator.Assignable<int[]>(L, 2))
					{
						break;
					}
					object obj2 = objectTranslator.GetObject(L, 2, typeof(int[]));
					int[] array;
					if (obj2 != null)
					{
						array = obj2 as int[];
						if (array == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						array = null;
					}
					list2.CopyTo(array);
					return 0;
				}
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to System.Collections.Generic.List<int>.CopyTo!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Exists(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, (obj as global::System.Collections.Generic.List<int>).Exists(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Find(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as global::System.Collections.Generic.List<int>).Find(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_FindAll(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				objectTranslator.Push(L, (obj as global::System.Collections.Generic.List<int>).FindAll(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_FindIndex(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 4:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Predicate<int>>(L, 4))
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.FindIndex(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3), objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 4)));
					return 1;
				case 3:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Predicate<int>>(L, 3))
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.FindIndex(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 3)));
					return 1;
				case 2:
					if (!objectTranslator.Assignable<global::System.Predicate<int>>(L, 2))
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.FindIndex(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to System.Collections.Generic.List<int>.FindIndex!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_FindLast(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as global::System.Collections.Generic.List<int>).FindLast(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_FindLastIndex(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 4:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Predicate<int>>(L, 4))
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.FindLastIndex(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3), objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 4)));
					return 1;
				case 3:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Predicate<int>>(L, 3))
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.FindLastIndex(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 3)));
					return 1;
				case 2:
					if (!objectTranslator.Assignable<global::System.Predicate<int>>(L, 2))
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.FindLastIndex(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to System.Collections.Generic.List<int>.FindLastIndex!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ForEach(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				(obj as global::System.Collections.Generic.List<int>).ForEach(objectTranslator.GetDelegate<global::System.Action<int>>(L, 2));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_GetEnumerator(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.Push(L, ((global::System.Collections.Generic.List<int>)objectTranslator.FastGetCSObj(L, 1)).GetEnumerator());
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_GetRange(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				int count = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
				objectTranslator.Push(L, ((global::System.Collections.Generic.List<int>)obj).GetRange(index, count));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_IndexOf(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 4:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 4) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.IndexOf(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 4)));
					return 1;
				case 3:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.IndexOf(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3)));
					return 1;
				case 2:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.IndexOf(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to System.Collections.Generic.List<int>.IndexOf!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Insert(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				int item = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
				((global::System.Collections.Generic.List<int>)obj).Insert(index, item);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_InsertRange(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				object obj2 = objectTranslator.GetObject(L, 3, typeof(global::System.Collections.Generic.IEnumerable<int>));
				global::System.Collections.Generic.IEnumerable<int> enumerable;
				if (obj2 != null)
				{
					enumerable = obj2 as global::System.Collections.Generic.IEnumerable<int>;
					if (enumerable == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					enumerable = null;
				}
				list2.InsertRange(index, enumerable);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_LastIndexOf(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 4:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 4) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.LastIndexOf(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 4)));
					return 1;
				case 3:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.LastIndexOf(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3)));
					return 1;
				case 2:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					global::XLua.LuaDLL.Lua.xlua_pushinteger(L, list2.LastIndexOf(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2)));
					return 1;
				}
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			message = "invalid arguments to System.Collections.Generic.List<int>.LastIndexOf!";
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Remove(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int item = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, ((global::System.Collections.Generic.List<int>)obj).Remove(item));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_RemoveAll(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as global::System.Collections.Generic.List<int>).RemoveAll(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_RemoveAt(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				((global::System.Collections.Generic.List<int>)obj).RemoveAt(index);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_RemoveRange(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				int count = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
				((global::System.Collections.Generic.List<int>)obj).RemoveRange(index, count);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Reverse(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 3:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER)
					{
						break;
					}
					list2.Reverse(global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2), global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
					goto end_IL_0006;
				case 1:
					list2.Reverse();
					goto end_IL_0006;
				}
				message = "invalid arguments to System.Collections.Generic.List<int>.Reverse!";
				goto IL_020e;
				end_IL_0006:;
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			return 0;
			IL_020e:
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_Sort(global::System.IntPtr L)
		{
			string message;
			int num;
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Collections.Generic.List<int> list2 = obj as global::System.Collections.Generic.List<int>;
				switch (global::XLua.LuaDLL.Lua.lua_gettop(L))
				{
				case 4:
				{
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) != global::XLua.LuaTypes.LUA_TNUMBER || global::XLua.LuaDLL.Lua.lua_type(L, 3) != global::XLua.LuaTypes.LUA_TNUMBER || !objectTranslator.Assignable<global::System.Collections.Generic.IComparer<int>>(L, 4))
					{
						break;
					}
					int index = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
					int count = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
					object obj3 = objectTranslator.GetObject(L, 4, typeof(global::System.Collections.Generic.IComparer<int>));
					global::System.Collections.Generic.IComparer<int> comparer2;
					if (obj3 != null)
					{
						comparer2 = obj3 as global::System.Collections.Generic.IComparer<int>;
						if (comparer2 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						comparer2 = null;
					}
					list2.Sort(index, count, comparer2);
					goto end_IL_0006;
				}
				case 2:
					if (objectTranslator.Assignable<global::System.Collections.Generic.IComparer<int>>(L, 2))
					{
						object obj2 = objectTranslator.GetObject(L, 2, typeof(global::System.Collections.Generic.IComparer<int>));
						global::System.Collections.Generic.IComparer<int> comparer;
						if (obj2 != null)
						{
							comparer = obj2 as global::System.Collections.Generic.IComparer<int>;
							if (comparer == null)
							{
								throw new global::System.InvalidCastException();
							}
						}
						else
						{
							comparer = null;
						}
						list2.Sort(comparer);
					}
					else
					{
						if (!objectTranslator.Assignable<global::System.Comparison<int>>(L, 2))
						{
							break;
						}
						list2.Sort(objectTranslator.GetDelegate<global::System.Comparison<int>>(L, 2));
					}
					goto end_IL_0006;
				case 1:
					list2.Sort();
					goto end_IL_0006;
				}
				message = "invalid arguments to System.Collections.Generic.List<int>.Sort!";
				goto IL_03e2;
				end_IL_0006:;
			}
			catch (global::System.Exception ex)
			{
				message = "c# exception:" + ex;
				num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
				return 0;
			}
			return 0;
			IL_03e2:
			num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, message);
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_ToArray(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.Push(L, ((global::System.Collections.Generic.List<int>)objectTranslator.FastGetCSObj(L, 1)).ToArray());
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_TrimExcess(global::System.IntPtr L)
		{
			try
			{
				((global::System.Collections.Generic.List<int>)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TrimExcess();
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _m_TrueForAll(global::System.IntPtr L)
		{
			try
			{
				global::XLua.ObjectTranslator objectTranslator = global::XLua.ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null)
				{
					bool flag = obj is global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.List<int> list = obj as global::System.Collections.Generic.List<int>;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, (obj as global::System.Collections.Generic.List<int>).TrueForAll(objectTranslator.GetDelegate<global::System.Predicate<int>>(L, 2)));
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _g_get_Capacity(global::System.IntPtr L)
		{
			try
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, ((global::System.Collections.Generic.List<int>)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Capacity);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _g_get_Count(global::System.IntPtr L)
		{
			try
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, ((global::System.Collections.Generic.List<int>)global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Count);
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
				return 0;
			}
			return 1;
		}

		[global::XLua.MonoPInvokeCallbackAttribute(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int _s_set_Capacity(global::System.IntPtr L)
		{
			try
			{
				object obj = global::XLua.ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
				int capacity = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				((global::System.Collections.Generic.List<int>)obj).Capacity = capacity;
			}
			catch (global::System.Exception ex)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_csharp_str_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
