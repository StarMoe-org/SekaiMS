using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua
{
	public class StaticLuaCallbacks
	{
		internal global::XLua.LuaDLL.lua_CSFunction GcMeta;

		internal global::XLua.LuaDLL.lua_CSFunction ToStringMeta;

		internal global::XLua.LuaDLL.lua_CSFunction EnumAndMeta;

		internal global::XLua.LuaDLL.lua_CSFunction EnumOrMeta;

		internal global::XLua.LuaDLL.lua_CSFunction StaticCSFunctionWraper;

		internal global::XLua.LuaDLL.lua_CSFunction FixCSFunctionWraper;

		internal global::XLua.LuaDLL.lua_CSFunction DelegateCtor;

		internal static bool __tryArrayGet(global::System.Type type, global::System.IntPtr L, ObjectTranslator translator, object obj, int index)
		{
			if (type == typeof(global::UnityEngine.Vector2[]))
			{
				global::UnityEngine.Vector2[] array = obj as global::UnityEngine.Vector2[];
				int num = array.Length;
				translator.PushUnityEngineVector2(L, array[index]);
			}
			else if (type == typeof(global::UnityEngine.Vector3[]))
			{
				global::UnityEngine.Vector3[] array2 = obj as global::UnityEngine.Vector3[];
				int num2 = array2.Length;
				translator.PushUnityEngineVector3(L, array2[index]);
			}
			else if (type == typeof(global::UnityEngine.Vector4[]))
			{
				global::UnityEngine.Vector4[] array3 = obj as global::UnityEngine.Vector4[];
				int num3 = array3.Length;
				translator.PushUnityEngineVector4(L, array3[index]);
			}
			else if (type == typeof(global::UnityEngine.Color[]))
			{
				global::UnityEngine.Color[] array4 = obj as global::UnityEngine.Color[];
				int num4 = array4.Length;
				translator.PushUnityEngineColor(L, array4[index]);
			}
			else if (type == typeof(global::UnityEngine.Quaternion[]))
			{
				global::UnityEngine.Quaternion[] array5 = obj as global::UnityEngine.Quaternion[];
				int num5 = array5.Length;
				translator.PushUnityEngineQuaternion(L, array5[index]);
			}
			else if (type == typeof(global::UnityEngine.Ray[]))
			{
				global::UnityEngine.Ray[] array6 = obj as global::UnityEngine.Ray[];
				int num6 = array6.Length;
				translator.PushUnityEngineRay(L, array6[index]);
			}
			else if (type == typeof(global::UnityEngine.Bounds[]))
			{
				global::UnityEngine.Bounds[] array7 = obj as global::UnityEngine.Bounds[];
				int num7 = array7.Length;
				translator.PushUnityEngineBounds(L, array7[index]);
			}
			else
			{
				if (!(type == typeof(global::UnityEngine.Ray2D[])))
				{
					return false;
				}
				global::UnityEngine.Ray2D[] array8 = obj as global::UnityEngine.Ray2D[];
				int num8 = array8.Length;
				translator.PushUnityEngineRay2D(L, array8[index]);
			}
			return true;
		}

		internal static bool __tryArraySet(global::System.Type type, global::System.IntPtr L, ObjectTranslator translator, object obj, int array_idx, int obj_idx)
		{
			if (type == typeof(global::UnityEngine.Vector2[]))
			{
				global::UnityEngine.Vector2[] array = obj as global::UnityEngine.Vector2[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num = array.Length;
				translator.Get(L, obj_idx, out array[array_idx]);
			}
			else if (type == typeof(global::UnityEngine.Vector3[]))
			{
				global::UnityEngine.Vector3[] array2 = obj as global::UnityEngine.Vector3[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num2 = array2.Length;
				translator.Get(L, obj_idx, out array2[array_idx]);
			}
			else if (type == typeof(global::UnityEngine.Vector4[]))
			{
				global::UnityEngine.Vector4[] array3 = obj as global::UnityEngine.Vector4[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num3 = array3.Length;
				translator.Get(L, obj_idx, out array3[array_idx]);
			}
			else if (type == typeof(global::UnityEngine.Color[]))
			{
				global::UnityEngine.Color[] array4 = obj as global::UnityEngine.Color[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = array4.Length;
				translator.Get(L, obj_idx, out array4[array_idx]);
			}
			else if (type == typeof(global::UnityEngine.Quaternion[]))
			{
				global::UnityEngine.Quaternion[] array5 = obj as global::UnityEngine.Quaternion[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num5 = array5.Length;
				translator.Get(L, obj_idx, out array5[array_idx]);
			}
			else if (type == typeof(global::UnityEngine.Ray[]))
			{
				global::UnityEngine.Ray[] array6 = obj as global::UnityEngine.Ray[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num6 = array6.Length;
				translator.Get(L, obj_idx, out array6[array_idx]);
			}
			else if (type == typeof(global::UnityEngine.Bounds[]))
			{
				global::UnityEngine.Bounds[] array7 = obj as global::UnityEngine.Bounds[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num7 = array7.Length;
				translator.Get(L, obj_idx, out array7[array_idx]);
			}
			else
			{
				if (!(type == typeof(global::UnityEngine.Ray2D[])))
				{
					return false;
				}
				global::UnityEngine.Ray2D[] array8 = obj as global::UnityEngine.Ray2D[];
				if (translator == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num8 = array8.Length;
				translator.Get(L, obj_idx, out array8[array_idx]);
			}
			return true;
		}

		public StaticLuaCallbacks()
		{
			GcMeta = LuaGC;
			ToStringMeta = ToString;
			EnumAndMeta = EnumAnd;
			EnumOrMeta = EnumOr;
			StaticCSFunctionWraper = StaticCSFunction;
			FixCSFunctionWraper = FixCSFunction;
			DelegateCtor = DelegateConstructor;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int EnumAnd(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1));
				object csObj2 = objectTranslator.getCsObj(L, 2, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 2));
				global::System.Type type = csObj.GetType();
				if (!type.IsEnum() || type != csObj2.GetType())
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "invalid argument for Enum BitwiseAnd");
				}
				long num = global::System.Convert.ToInt64(csObj);
				objectTranslator.PushAny(L, global::System.Enum.ToObject(type, global::System.Convert.ToInt64(csObj2) & num));
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in Enum BitwiseAnd:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int EnumOr(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1));
				object csObj2 = objectTranslator.getCsObj(L, 2, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 2));
				global::System.Type type = csObj.GetType();
				if (!type.IsEnum() || type != csObj2.GetType())
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "invalid argument for Enum BitwiseOr");
				}
				long num = global::System.Convert.ToInt64(csObj);
				objectTranslator.PushAny(L, global::System.Enum.ToObject(type, global::System.Convert.ToInt64(csObj2) | num));
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in Enum BitwiseOr:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int StaticCSFunction(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = global::XLua.LuaDLL.Lua.xlua_upvalueindex(1);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				return ((global::XLua.LuaDLL.lua_CSFunction)objectTranslator.getCsObj(L, num, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, num)))(L);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in StaticCSFunction:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		private static int FixCSFunction(global::System.IntPtr L)
		{
			try
			{
				return ObjectTranslatorPool.Instance.Find(L).GetFixCSFunction(global::XLua.LuaDLL.Lua.xlua_tointeger(L, global::XLua.LuaDLL.Lua.xlua_upvalueindex(1)))(L);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in FixCSFunction:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int DelegateCall(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1));
				if (csObj != null)
				{
					if (!(csObj is global::System.Delegate))
					{
						return global::XLua.LuaDLL.Lua.luaL_error(L, "trying to invoke a value that is not delegate nor callable");
					}
					return objectTranslator.methodWrapsCache.GetDelegateWrap((csObj as global::System.Delegate).GetType())(L);
				}
				return global::XLua.LuaDLL.Lua.luaL_error(L, "trying to invoke a value that is not delegate nor callable");
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in DelegateCall:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int LuaGC(global::System.IntPtr L)
		{
			try
			{
				int num = global::XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, 1);
				if (num != -1)
				{
					ObjectTranslatorPool.Instance.Find(L)?.collectObject(num);
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LuaGC:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ToString(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1));
				objectTranslator.PushAny(L, (csObj == null) ? "<invalid c# object>" : (csObj.ToString() + ": " + csObj.GetHashCode()));
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ToString:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int DelegateCombine(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				LuaTypes luaTypes = global::XLua.LuaDLL.Lua.lua_type(L, 1);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Type type = objectTranslator.getCsObj(udata: global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, (luaTypes == LuaTypes.LUA_TUSERDATA) ? 1 : 2), L: L, index: (luaTypes == LuaTypes.LUA_TUSERDATA) ? 1 : 2).GetType();
				object obj = objectTranslator.GetObject(L, 1, type);
				global::System.Delegate obj2 = ((obj == null) ? null : (obj as global::System.Delegate));
				object obj3 = objectTranslator.GetObject(L, 2, type);
				if (obj3 == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "one parameter must be a delegate, other one must be delegate or function");
				}
				if (!(obj3 is global::System.Delegate))
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "one parameter must be a delegate, other one must be delegate or function");
				}
				global::System.Delegate obj4 = obj3 as global::System.Delegate;
				if (obj2 is null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "one parameter must be a delegate, other one must be delegate or function");
				}
				if (obj4 is null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "one parameter must be a delegate, other one must be delegate or function");
				}
				objectTranslator.PushAny(L, global::System.Delegate.Combine(obj2, obj4));
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in DelegateCombine:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int DelegateRemove(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1));
				if (csObj == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "#1 parameter must be a delegate");
				}
				if (!(csObj is global::System.Delegate))
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "#1 parameter must be a delegate");
				}
				global::System.Delegate obj = csObj as global::System.Delegate;
				object obj2 = objectTranslator.GetObject(L, 2, obj.GetType());
				if (obj2 == null || !(obj2 is global::System.Delegate))
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "#2 parameter must be a delegate or a function ");
				}
				objectTranslator.PushAny(L, global::System.Delegate.Remove(obj, obj2 as global::System.Delegate));
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in DelegateRemove:" + ex);
			}
			return 1;
		}

		private static bool tryPrimitiveArrayGet(global::System.Type type, global::System.IntPtr L, object obj, int index)
		{
			if (type == typeof(int[]))
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as int[])[index]);
			}
			else if (type == typeof(float[]))
			{
				global::XLua.LuaDLL.Lua.lua_pushnumber(L, (obj as float[])[index]);
			}
			else if (type == typeof(double[]))
			{
				global::XLua.LuaDLL.Lua.lua_pushnumber(L, (obj as double[])[index]);
			}
			else if (type == typeof(bool[]))
			{
				global::XLua.LuaDLL.Lua.lua_pushboolean(L, (obj as bool[])[index]);
			}
			else if (type == typeof(long[]))
			{
				global::XLua.LuaDLL.Lua.lua_pushint64(L, (obj as long[])[index]);
			}
			else if (type == typeof(ulong[]))
			{
				global::XLua.LuaDLL.Lua.lua_pushuint64(L, (obj as ulong[])[index]);
			}
			else if (type == typeof(sbyte[]))
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as sbyte[])[index]);
			}
			else if (type == typeof(short[]))
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as short[])[index]);
			}
			else if (type == typeof(ushort[]))
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as ushort[])[index]);
			}
			else if (type == typeof(char[]))
			{
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (obj as char[])[index]);
			}
			else if (type == typeof(uint[]))
			{
				global::XLua.LuaDLL.Lua.xlua_pushuint(L, (obj as uint[])[index]);
			}
			else if (type == typeof(global::System.IntPtr[]))
			{
				global::XLua.LuaDLL.Lua.lua_pushlightuserdata(L, (obj as global::System.IntPtr[])[index]);
			}
			else if (type == typeof(decimal[]))
			{
				decimal[] array = obj as decimal[];
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = array.Length;
				objectTranslator.PushDecimal(L, array[index]);
			}
			else
			{
				if (!(type == typeof(string[])))
				{
					return false;
				}
				global::XLua.LuaDLL.Lua.lua_pushstring(L, (obj as string[])[index]);
			}
			return true;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ArrayIndexer(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1));
				if (csObj == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "#1 parameter is not a array!");
				}
				if (!(csObj is global::System.Array))
				{
					throw new global::System.InvalidCastException();
				}
				global::System.Array array = csObj as global::System.Array;
				int num = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				int length = array.Length;
				if (num >= length)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "index out of range! i =" + num + ", array.Length=" + array.Length);
				}
				global::System.Type type = array.GetType();
				if (!tryPrimitiveArrayGet(type, L, array, num))
				{
					InternalGlobals.TryArrayGet genTryArrayGetPtr = InternalGlobals.genTryArrayGetPtr;
					global::System.Threading.Thread.MemoryBarrier();
					if (genTryArrayGetPtr != null)
					{
						InternalGlobals.TryArrayGet genTryArrayGetPtr2 = InternalGlobals.genTryArrayGetPtr;
						bool flag;
						try
						{
							global::System.Threading.Thread.MemoryBarrier();
							flag = genTryArrayGetPtr2(type, L, objectTranslator, array, num);
						}
						catch (global::System.Exception ex)
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex.Message + ",stack:" + ex.StackTrace);
						}
						if (!flag)
						{
							objectTranslator.PushAny(L, array.GetValue(num));
						}
					}
					else
					{
						objectTranslator.PushAny(L, array.GetValue(num));
					}
				}
			}
			catch (global::System.Exception ex2)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ArrayIndexer:" + ex2);
			}
			return 1;
		}

		public static bool TryPrimitiveArraySet(global::System.Type type, global::System.IntPtr L, object obj, int array_idx, int obj_idx)
		{
			LuaTypes luaTypes = global::XLua.LuaDLL.Lua.lua_type(L, obj_idx);
			bool flag = type == typeof(int[]);
			if (luaTypes == LuaTypes.LUA_TNUMBER && flag)
			{
				int num = global::XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
				if (!(obj is int[]))
				{
					throw new global::System.NullReferenceException();
				}
				(obj as int[])[array_idx] = num;
			}
			else
			{
				bool flag2 = type == typeof(float[]);
				if (luaTypes == LuaTypes.LUA_TNUMBER && flag2)
				{
					double num2 = global::XLua.LuaDLL.Lua.lua_tonumber(L, obj_idx);
					if (!(obj is float[]))
					{
						throw new global::System.NullReferenceException();
					}
					(obj as float[])[array_idx] = (float)num2;
				}
				else
				{
					bool flag3 = type == typeof(double[]);
					if (luaTypes == LuaTypes.LUA_TNUMBER && flag3)
					{
						double num3 = global::XLua.LuaDLL.Lua.lua_tonumber(L, obj_idx);
						if (!(obj is double[]))
						{
							throw new global::System.NullReferenceException();
						}
						(obj as double[])[array_idx] = num3;
					}
					else
					{
						bool flag4 = type == typeof(bool[]);
						if (luaTypes == LuaTypes.LUA_TBOOLEAN && flag4)
						{
							bool flag5 = global::XLua.LuaDLL.Lua.lua_toboolean(L, obj_idx);
							if (!(obj is bool[]))
							{
								throw new global::System.NullReferenceException();
							}
							(obj as bool[])[array_idx] = flag5;
						}
						else if (type == typeof(long[]) && global::XLua.LuaDLL.Lua.lua_isint64(L, obj_idx))
						{
							long num4 = global::XLua.LuaDLL.Lua.lua_toint64(L, obj_idx);
							if (!(obj is long[]))
							{
								throw new global::System.NullReferenceException();
							}
							(obj as long[])[array_idx] = num4;
						}
						else if (type == typeof(ulong[]) && global::XLua.LuaDLL.Lua.lua_isuint64(L, obj_idx))
						{
							ulong num5 = global::XLua.LuaDLL.Lua.lua_touint64(L, obj_idx);
							if (!(obj is ulong[]))
							{
								throw new global::System.NullReferenceException();
							}
							(obj as ulong[])[array_idx] = num5;
						}
						else
						{
							bool flag6 = type == typeof(sbyte[]);
							if (luaTypes == LuaTypes.LUA_TNUMBER && flag6)
							{
								int num6 = global::XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
								if (!(obj is sbyte[]))
								{
									throw new global::System.NullReferenceException();
								}
								(obj as sbyte[])[array_idx] = (sbyte)(byte)(num6 & 0xFF);
							}
							else
							{
								bool flag7 = type == typeof(short[]);
								if (luaTypes == LuaTypes.LUA_TNUMBER && flag7)
								{
									int num7 = global::XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
									if (!(obj is short[]))
									{
										throw new global::System.NullReferenceException();
									}
									(obj as short[])[array_idx] = (short)(ushort)(num7 & 0xFFFF);
								}
								else
								{
									bool flag8 = type == typeof(ushort[]);
									if (luaTypes == LuaTypes.LUA_TNUMBER && flag8)
									{
										int num8 = global::XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
										if (!(obj is ushort[]))
										{
											throw new global::System.NullReferenceException();
										}
										(obj as ushort[])[array_idx] = (ushort)(num8 & 0xFFFF);
									}
									else
									{
										bool flag9 = type == typeof(char[]);
										if (luaTypes == LuaTypes.LUA_TNUMBER && flag9)
										{
											int num9 = global::XLua.LuaDLL.Lua.xlua_tointeger(L, obj_idx);
											if (!(obj is char[]))
											{
												throw new global::System.NullReferenceException();
											}
											(obj as char[])[array_idx] = (char)(num9 & 0xFFFF);
										}
										else
										{
											bool flag10 = type == typeof(uint[]);
											if (luaTypes == LuaTypes.LUA_TNUMBER && flag10)
											{
												uint num10 = global::XLua.LuaDLL.Lua.xlua_touint(L, obj_idx);
												if (!(obj is uint[]))
												{
													throw new global::System.NullReferenceException();
												}
												(obj as uint[])[array_idx] = num10;
											}
											else
											{
												bool flag11 = type == typeof(global::System.IntPtr[]);
												if (luaTypes == LuaTypes.LUA_TLIGHTUSERDATA && flag11)
												{
													global::System.IntPtr intPtr = global::XLua.LuaDLL.Lua.lua_touserdata(L, obj_idx);
													if (!(obj is global::System.IntPtr[]))
													{
														throw new global::System.NullReferenceException();
													}
													(obj as global::System.IntPtr[])[array_idx] = intPtr;
												}
												else if (type == typeof(decimal[]))
												{
													decimal[] array13 = obj as decimal[];
													switch (luaTypes)
													{
													case LuaTypes.LUA_TNUMBER:
													{
														decimal num11 = (decimal)global::XLua.LuaDLL.Lua.lua_tonumber(L, obj_idx);
														int num12 = array13.Length;
														array13[array_idx] = num11;
														return false;
													}
													case LuaTypes.LUA_TUSERDATA:
														break;
													default:
														return false;
													}
													ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
													if (!objectTranslator.IsDecimal(L, obj_idx))
													{
														return false;
													}
													int num13 = array13.Length;
													objectTranslator.Get(L, obj_idx, out array13[array_idx]);
												}
												else
												{
													bool flag12 = type == typeof(string[]);
													if (luaTypes != LuaTypes.LUA_TSTRING)
													{
														return false;
													}
													if (!flag12)
													{
														return false;
													}
													string text = global::XLua.LuaDLL.Lua.lua_tostring(L, obj_idx);
													if (!(obj is string[]))
													{
														throw new global::System.NullReferenceException();
													}
													(obj as string[])[array_idx] = text;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return true;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ArrayNewIndexer(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1));
				if (csObj == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "#1 parameter is not a array!");
				}
				if (!(csObj is global::System.Array))
				{
					throw new global::System.InvalidCastException();
				}
				global::System.Array array = csObj as global::System.Array;
				int num = global::XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
				int length = array.Length;
				if (num >= length)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "index out of range! i =" + num + ", array.Length=" + array.Length);
				}
				global::System.Type type = array.GetType();
				if (!TryPrimitiveArraySet(type, L, array, num, 3))
				{
					InternalGlobals.TryArraySet genTryArraySetPtr = InternalGlobals.genTryArraySetPtr;
					global::System.Threading.Thread.MemoryBarrier();
					if (genTryArraySetPtr != null)
					{
						InternalGlobals.TryArraySet genTryArraySetPtr2 = InternalGlobals.genTryArraySetPtr;
						bool flag;
						try
						{
							global::System.Threading.Thread.MemoryBarrier();
							flag = genTryArraySetPtr2(type, L, objectTranslator, array, num, 3);
						}
						catch (global::System.Exception ex)
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex.Message + ",stack:" + ex.StackTrace);
						}
						if (!flag)
						{
							array.SetValue(objectTranslator.GetObject(L, 3, type.GetElementType()), num);
						}
					}
					else
					{
						array.SetValue(objectTranslator.GetObject(L, 3, type.GetElementType()), num);
					}
				}
			}
			catch (global::System.Exception ex2)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ArrayNewIndexer:" + ex2);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ArrayLength(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::XLua.LuaDLL.Lua.xlua_pushinteger(L, ((global::System.Array)objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 1))).Length);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ArrayLength:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int MetaFuncIndex(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator == null)
				{
					throw new global::System.NullReferenceException();
				}
				object csObj = objectTranslator.getCsObj(L, 2, global::XLua.LuaDLL.Lua.xlua_tocsobj_fast(L, 2));
				global::System.Type type = ((csObj == null) ? null : (csObj as global::System.Type));
				if (type == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "#2 param need a System.Type!");
				}
				int typeId = objectTranslator.getTypeId(L, type, out var _, ObjectTranslator.LOGLEVEL.NO);
				global::XLua.LuaDLL.Lua.lua_pushvalue(L, 2);
				int num = global::XLua.LuaDLL.Lua.lua_rawget(L, 1);
				return 1;
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in MetaFuncIndex:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int Panic(global::System.IntPtr L)
		{
			throw new LuaException($"unprotected error in call to Lua API ({(global::XLua.LuaDLL.Lua.lua_tostring(L, -1))})");
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int Print(global::System.IntPtr L)
		{
			try
			{
				int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
				string text = string.Empty;
				if (global::XLua.LuaDLL.Lua.xlua_getglobal(L, "tostring") != 0)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "can not get tostring in print:");
				}
				if (num >= 1)
				{
					int num2 = 1;
					while (true)
					{
						global::XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
						global::XLua.LuaDLL.Lua.lua_pushvalue(L, num2);
						if (global::XLua.LuaDLL.Lua.lua_pcall(L, 1, 1, 0) == 0)
						{
							text += global::XLua.LuaDLL.Lua.lua_tostring(L, -1);
							if (num != num2)
							{
								text += "\t";
							}
							global::XLua.LuaDLL.Lua.lua_pop(L, 1);
							if (num2 + 1 > num)
							{
								break;
							}
							num2++;
							continue;
						}
						return global::XLua.LuaDLL.Lua.lua_error(L);
					}
				}
				global::UnityEngine.Debug.Log("LUA: " + text);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in print:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int LoadSocketCore(global::System.IntPtr L)
		{
			return global::XLua.LuaDLL.Lua.luaopen_socket_core(L);
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int LoadCS(global::System.IntPtr L)
		{
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
			int num = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int LoadBuiltinLib(global::System.IntPtr L)
		{
			try
			{
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 1);
				if (ObjectTranslatorPool.Instance.Find(L).luaEnv.buildin_initer.TryGetValue(text, out var value))
				{
					global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, value);
				}
				else
				{
					global::XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such builtin lib '{text}'");
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadBuiltinLib:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int LoadFromResource(global::System.IntPtr L)
		{
			try
			{
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 1).Replace('.', '/') + ".lua";
				UnityEngine.Object obj = global::UnityEngine.Resources.Load(text);
				if (obj is not null)
				{
					bool flag = obj is global::UnityEngine.TextAsset;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.TextAsset textAsset = obj as global::UnityEngine.TextAsset;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::UnityEngine.TextAsset textAsset2 = obj as global::UnityEngine.TextAsset;
				if (textAsset2 == null)
				{
					global::XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such resource '{text}'");
				}
				else
				{
					byte[] bytes = textAsset2.bytes;
					byte[] bytes2 = textAsset2.bytes;
					if (bytes2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (global::XLua.LuaDLL.Lua.xluaL_loadbuffer(L, bytes, bytes2.Length, "@" + text) != 0)
					{
						return global::XLua.LuaDLL.Lua.luaL_error(L, $"error loading module {(global::XLua.LuaDLL.Lua.lua_tostring(L, 1))} from resource, {(global::XLua.LuaDLL.Lua.lua_tostring(L, -1))}");
					}
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadFromResource:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int LoadFromStreamingAssetsPath(global::System.IntPtr L)
		{
			try
			{
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 1).Replace('.', '/') + ".lua";
				global::UnityEngine.WWW wWW = new global::UnityEngine.WWW(global::UnityEngine.Application.streamingAssetsPath + "/" + text);
				while (!wWW.isDone && string.IsNullOrEmpty(wWW.error))
				{
				}
				global::System.Threading.Thread.Sleep(50);
				if (string.IsNullOrEmpty(wWW.error))
				{
					global::UnityEngine.Debug.LogWarning("load lua file from StreamingAssets is obsolete, filename:" + text);
					byte[] bytes = wWW.bytes;
					byte[] bytes2 = wWW.bytes;
					if (bytes2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (global::XLua.LuaDLL.Lua.xluaL_loadbuffer(L, bytes, bytes2.Length, "@" + text) != 0)
					{
						return global::XLua.LuaDLL.Lua.luaL_error(L, $"error loading module {(global::XLua.LuaDLL.Lua.lua_tostring(L, 1))} from streamingAssetsPath, {(global::XLua.LuaDLL.Lua.lua_tostring(L, -1))}");
					}
				}
				else
				{
					global::XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such file '{text}' in streamingAssetsPath!");
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadFromStreamingAssetsPath:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int LoadFromCustomLoaders(global::System.IntPtr L)
		{
			int result;
			try
			{
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 1);
				using (global::System.Collections.Generic.List<global::XLua.LuaEnv.CustomLoader>.Enumerator enumerator = ObjectTranslatorPool.Instance.Find(L).luaEnv.customLoaders.GetEnumerator())
				{
					while (true)
					{
						if (enumerator.MoveNext())
						{
							LuaEnv.CustomLoader current = enumerator.Current;
							string filepath = text;
							byte[] array = current(ref filepath);
							if (array == null)
							{
								continue;
							}
							result = ((global::XLua.LuaDLL.Lua.xluaL_loadbuffer(name: "@" + filepath, L: L, buff: array, size: array.Length) == 0) ? 1 : global::XLua.LuaDLL.Lua.luaL_error(L, $"error loading module {(global::XLua.LuaDLL.Lua.lua_tostring(L, 1))} from CustomLoader, {(global::XLua.LuaDLL.Lua.lua_tostring(L, -1))}"));
							break;
						}
						result = 0;
						goto end_IL_005f;
					}
					goto end_IL_0006;
					end_IL_005f:;
				}
				global::XLua.LuaDLL.Lua.lua_pushstring(L, $"\n\tno such file '{text}' in CustomLoaders!");
				result = 1;
				return result;
				end_IL_0006:;
			}
			catch (global::System.Exception ex)
			{
				result = global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LoadFromCustomLoaders:" + ex);
			}
			return result;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int LoadAssembly(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 1);
				global::System.Reflection.Assembly assembly;
				try
				{
					assembly = global::System.Reflection.Assembly.Load(text);
				}
				catch (global::System.Exception ex)
				{
					if (!(ex is global::System.BadImageFormatException))
					{
						throw ex;
					}
					assembly = null;
				}
				if (assembly == null)
				{
					global::System.Reflection.AssemblyName assemblyName = global::System.Reflection.AssemblyName.GetAssemblyName(text);
					throw null;
				}
				if (assembly != null && !objectTranslator.assemblies.Contains(assembly))
				{
					objectTranslator.assemblies.Add(assembly);
				}
			}
			catch (global::System.Exception ex2)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.load_assembly:" + ex2);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ImportType(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				global::System.Type type = objectTranslator.FindType(global::XLua.LuaDLL.Lua.lua_tostring(L, 1));
				if (type != null)
				{
					if ((uint)objectTranslator.getTypeId(L, type, out var _, ObjectTranslator.LOGLEVEL.NO) >> 31 << 31 == 0)
					{
						global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: true);
						return 1;
					}
					return global::XLua.LuaDLL.Lua.luaL_error(L, "can not load type " + type);
				}
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.import_type:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ImportGenericType(global::System.IntPtr L)
		{
			try
			{
				int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
				if (num <= 1)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "import generic type need at lease 2 arguments");
				}
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 1);
				if (text.EndsWith("<>"))
				{
					text = text.Substring(0, text.Length + -2);
				}
				global::System.Type type = objectTranslator.FindType(text + "`" + (num + -1));
				if (!(type == null))
				{
					if (!type.IsGenericTypeDefinition())
					{
						global::XLua.LuaDLL.Lua.lua_pushnil(L);
					}
					else
					{
						global::System.Type[] array = new global::System.Type[num + -1];
						int num2 = 2;
						while (true)
						{
							global::System.Type type2 = getType(L, objectTranslator, num2);
							if (array == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (type2 is not null && !(type2 is global::System.Type))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[num2 + -2] = type2;
							if (!(array[num2 + -2] == null))
							{
								if (num2 + 1 > num)
								{
									break;
								}
								num2++;
								continue;
							}
							return global::XLua.LuaDLL.Lua.luaL_error(L, "param need a type");
						}
						global::System.Type type3 = type.MakeGenericType(array);
						int typeId = objectTranslator.getTypeId(L, type3, out var _, ObjectTranslator.LOGLEVEL.NO);
						objectTranslator.PushAny(L, type3);
					}
				}
				else
				{
					global::XLua.LuaDLL.Lua.lua_pushnil(L);
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.import_type:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int Cast(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslatorPool.Instance.Find(L).Get(L, 2, out global::System.Type v);
				if (v == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "#2 param[" + global::XLua.LuaDLL.Lua.lua_tostring(L, 2) + "]is not valid type indicator");
				}
				global::XLua.LuaDLL.Lua.luaL_getmetatable(L, v.FullName);
				if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "no gen code for " + global::XLua.LuaDLL.Lua.lua_tostring(L, 2));
				}
				int num = global::XLua.LuaDLL.Lua.lua_setmetatable(L, 1);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.cast:" + ex);
			}
			return 0;
		}

		private static global::System.Type getType(global::System.IntPtr L, ObjectTranslator translator, int idx)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TTABLE)
			{
				translator.Get(L, idx, out LuaTable v);
				return v.Get<global::System.Type>("UnderlyingSystemType");
			}
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TSTRING)
			{
				return translator.FindType(global::XLua.LuaDLL.Lua.lua_tostring(L, idx));
			}
			object obj = translator.GetObject(L, idx);
			if (obj == null)
			{
				return null;
			}
			if (obj is global::System.Type)
			{
				global::System.Type type = obj as global::System.Type;
				object obj2 = translator.GetObject(L, idx);
				if (obj2 == null)
				{
					return null;
				}
				if (!(obj2 is global::System.Type))
				{
					return null;
				}
				return obj2 as global::System.Type;
			}
			return null;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int XLuaAccess(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				global::System.Type type = getType(L, objectTranslator, 1);
				object obj;
				if (type == null)
				{
					if (global::XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TUSERDATA)
					{
						obj = null;
					}
					else
					{
						if (objectTranslator == null)
						{
							throw new global::System.NullReferenceException();
						}
						obj = objectTranslator.getCsObj(L, 1, global::XLua.LuaDLL.Lua.xlua_tocsobj_safe(L, 1));
						if (obj == null)
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.access, #1 parameter must a type/c# object/string");
						}
						type = obj.GetType();
					}
				}
				else
				{
					obj = null;
				}
				if (type == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.access, can not find c# type");
				}
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 2);
				if (global::XLua.LuaDLL.Lua.lua_gettop(L) < 3)
				{
					global::System.Reflection.FieldInfo field = type.GetField(text, global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
					if (field != null)
					{
						objectTranslator.PushAny(L, field.GetValue(obj));
					}
					else
					{
						global::System.Reflection.PropertyInfo property = type.GetProperty(text, global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
						if (!(property != null))
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.access, no field " + text);
						}
						objectTranslator.PushAny(L, property.GetValue(obj, null));
					}
					return 1;
				}
				global::System.Reflection.FieldInfo field2 = type.GetField(text, global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
				if (field2 != null)
				{
					field2.SetValue(obj, objectTranslator.GetObject(L, 3, field2.FieldType));
				}
				else
				{
					global::System.Reflection.PropertyInfo property2 = type.GetProperty(text, global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
					if (!(property2 != null))
					{
						return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.access, no field " + text);
					}
					property2.SetValue(obj, objectTranslator.GetObject(L, 3, property2.PropertyType), null);
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.access: " + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int XLuaPrivateAccessible(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				global::System.Type type = getType(L, objectTranslator, 1);
				if (type == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.private_accessible, can not find c# type");
				}
				while (type != null)
				{
					objectTranslator.PrivateAccessible(L, type);
					type = type.BaseType();
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.private_accessible: " + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int XLuaMetatableOperation(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				global::System.Type type = getType(L, objectTranslator, 1);
				if (type == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.metatable_operation, can not find c# type");
				}
				int typeId = objectTranslator.getTypeId(L, type, out var _, ObjectTranslator.LOGLEVEL.NO);
				int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
				switch (num)
				{
				case 2:
					if (global::XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TTABLE)
					{
						global::XLua.LuaDLL.Lua.lua_pushnumber(L, typeId);
						global::XLua.LuaDLL.Lua.xlua_rawseti(L, 2, 1L);
						global::XLua.LuaDLL.Lua.xlua_rawseti(L, LuaIndexes.LUA_REGISTRYINDEX, typeId);
						return 0;
					}
					return global::XLua.LuaDLL.Lua.luaL_error(L, "argument #2 must be a table");
				default:
					return global::XLua.LuaDLL.Lua.luaL_error(L, "invalid argument num for xlua.metatable_operation: " + num);
				case 1:
					global::XLua.LuaDLL.Lua.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, typeId);
					break;
				}
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.metatable_operation: " + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int DelegateConstructor(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				global::System.Type type = getType(L, objectTranslator, 1);
				if (type == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "delegate constructor: #1 argument must be a Delegate's type");
				}
				if (!typeof(global::System.Delegate).IsAssignableFrom(type))
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "delegate constructor: #1 argument must be a Delegate's type");
				}
				objectTranslator.PushAny(L, objectTranslator.GetObject(L, 2, type));
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in delegate constructor: " + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ToFunction(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.Get(L, 1, out global::System.Reflection.MethodBase v);
				if (v == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "ToFunction: #1 argument must be a MethodBase");
				}
				objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache._GenMethodWrap(v.DeclaringType, v.Name, new global::System.Reflection.MethodBase[1] { v }).Call);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ToFunction: " + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int GenericMethodWraper(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.Get(L, global::XLua.LuaDLL.Lua.xlua_upvalueindex(1), out global::System.Reflection.MethodInfo v);
				int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
				global::System.Type[] array = new global::System.Type[num];
				long num2 = 0L;
				int num3 = 0;
				long num4 = 0L;
				while ((uint)(num & ~((int)((uint)num >> 31 << 31) >> 31)) != num2)
				{
					global::System.Type type = getType(L, objectTranslator, num3 + 1);
					if (!(type == null))
					{
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (type is not null && !(type is global::System.Type))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)num4] = type;
						num2++;
						num3++;
						num4++;
						continue;
					}
					return global::XLua.LuaDLL.Lua.luaL_error(L, "param #" + (num3 + 1) + " is not a type");
				}
				global::System.Reflection.MethodInfo methodInfo = v.MakeGenericMethod(array);
				objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache._GenMethodWrap(methodInfo.DeclaringType, methodInfo.Name, new global::System.Reflection.MethodBase[1] { methodInfo }).Call);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in GenericMethodWraper: " + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int GetGenericMethod(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				global::System.Type type = getType(L, objectTranslator, 1);
				if (type == null)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.get_generic_method, can not find c# type");
				}
				string text = global::XLua.LuaDLL.Lua.lua_tostring(L, 2);
				if (string.IsNullOrEmpty(text))
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "xlua.get_generic_method, #2 param need a string");
				}
				global::System.Collections.Generic.List<global::System.Reflection.MethodInfo> list = new global::System.Collections.Generic.List<global::System.Reflection.MethodInfo>();
				global::System.Reflection.MethodInfo[] methods = type.GetMethods(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
				if (methods.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::System.Reflection.MethodInfo methodInfo = methods[(nint)num];
						if (methodInfo.Name == text && methodInfo.IsGenericMethodDefinition)
						{
							list.Add(methodInfo);
						}
						if (num2 + 1 >= methods.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if (list.Count != 0)
				{
					objectTranslator.PushAny(L, list[global::XLua.LuaDLL.Lua.lua_isinteger(L, 3) ? global::XLua.LuaDLL.Lua.xlua_tointeger(L, 3) : 0]);
					global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, GenericMethodWraper, 1);
					return 1;
				}
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in xlua.get_generic_method: " + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		public static int ReleaseCsObject(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslatorPool.Instance.Find(L).ReleaseCSObj(L, 1);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in ReleaseCsObject: " + ex);
			}
			return 0;
		}
	}
}
