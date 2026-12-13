using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using XLua.LuaDLL;

namespace XLua
{
	public class ObjectCasters
	{
		private global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectCast> castersMap = new global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.ObjectCast>();

		private ObjectTranslator translator;

		public ObjectCasters(ObjectTranslator translator)
		{
			this.translator = translator;
			castersMap[typeof(char)] = charCaster;
			castersMap[typeof(sbyte)] = sbyteCaster;
			castersMap[typeof(byte)] = byteCaster;
			castersMap[typeof(short)] = shortCaster;
			castersMap[typeof(ushort)] = ushortCaster;
			castersMap[typeof(int)] = intCaster;
			castersMap[typeof(uint)] = uintCaster;
			castersMap[typeof(long)] = longCaster;
			castersMap[typeof(ulong)] = ulongCaster;
			castersMap[typeof(double)] = getDouble;
			castersMap[typeof(float)] = floatCaster;
			castersMap[typeof(decimal)] = decimalCaster;
			castersMap[typeof(bool)] = getBoolean;
			castersMap[typeof(string)] = getString;
			castersMap[typeof(object)] = getObject;
			castersMap[typeof(byte[])] = getBytes;
			castersMap[typeof(global::System.IntPtr)] = getIntptr;
			castersMap[typeof(LuaTable)] = getLuaTable;
			castersMap[typeof(LuaFunction)] = getLuaFunction;
		}

		private static object charCaster(global::System.IntPtr L, int idx, object target)
		{
			return (char)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFFFF);
		}

		private static object sbyteCaster(global::System.IntPtr L, int idx, object target)
		{
			return (sbyte)(byte)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFF);
		}

		private static object byteCaster(global::System.IntPtr L, int idx, object target)
		{
			return (byte)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFF);
		}

		private static object shortCaster(global::System.IntPtr L, int idx, object target)
		{
			return (short)(ushort)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFFFF);
		}

		private static object ushortCaster(global::System.IntPtr L, int idx, object target)
		{
			return (ushort)(global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx) & 0xFFFF);
		}

		private static object intCaster(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx);
		}

		private static object uintCaster(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.xlua_touint(L, idx);
		}

		private static object longCaster(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.lua_toint64(L, idx);
		}

		private static object ulongCaster(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.lua_touint64(L, idx);
		}

		private static object getDouble(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.lua_tonumber(L, idx);
		}

		private static object floatCaster(global::System.IntPtr L, int idx, object target)
		{
			return (float)global::XLua.LuaDLL.Lua.lua_tonumber(L, idx);
		}

		private object decimalCaster(global::System.IntPtr L, int idx, object target)
		{
			translator.Get(L, idx, out decimal val);
			return val;
		}

		private static object getBoolean(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.lua_toboolean(L, idx);
		}

		private static object getString(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.lua_tostring(L, idx);
		}

		private object getBytes(global::System.IntPtr L, int idx, object target)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TSTRING)
			{
				return global::XLua.LuaDLL.Lua.lua_tobytes(L, idx);
			}
			return translator.SafeGetCSObj(L, idx) as byte[];
		}

		private object getIntptr(global::System.IntPtr L, int idx, object target)
		{
			return global::XLua.LuaDLL.Lua.lua_touserdata(L, idx);
		}

		private object getObject(global::System.IntPtr L, int idx, object target)
		{
			LuaTypes luaTypes = global::XLua.LuaDLL.Lua.lua_type(L, idx);
			object obj;
			if ((uint)(luaTypes + -1) > 6u)
			{
				obj = null;
			}
			else
			{
				switch (luaTypes + -1)
				{
				case LuaTypes.LUA_TBOOLEAN:
					obj = null;
					break;
				case LuaTypes.LUA_TFUNCTION:
					if (global::XLua.LuaDLL.Lua.lua_isint64(L, idx))
					{
						goto IL_0280;
					}
					if (global::XLua.LuaDLL.Lua.lua_isuint64(L, idx))
					{
						obj = global::XLua.LuaDLL.Lua.lua_touint64(L, idx);
						break;
					}
					obj = translator.SafeGetCSObj(L, idx);
					if (!(obj is RawObject))
					{
						break;
					}
					if (!(obj is RawObject))
					{
						throw new global::System.NullReferenceException();
					}
					return (obj as RawObject).Target;
				case LuaTypes.LUA_TTABLE:
					return getLuaFunction(L, idx, target);
				case LuaTypes.LUA_TSTRING:
					return getLuaTable(L, idx, target);
				case LuaTypes.LUA_TNUMBER:
					return global::XLua.LuaDLL.Lua.lua_tostring(L, idx);
				case LuaTypes.LUA_TLIGHTUSERDATA:
					if (global::XLua.LuaDLL.Lua.lua_isint64(L, idx))
					{
						goto IL_0280;
					}
					obj = ((!global::XLua.LuaDLL.Lua.lua_isinteger(L, idx)) ? ((object)global::XLua.LuaDLL.Lua.lua_tonumber(L, idx)) : ((object)global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx)));
					break;
				default:
					{
						obj = global::XLua.LuaDLL.Lua.lua_toboolean(L, idx);
						break;
					}
					IL_0280:
					obj = global::XLua.LuaDLL.Lua.lua_toint64(L, idx);
					break;
				}
			}
			return obj;
		}

		private object getLuaTable(global::System.IntPtr L, int idx, object target)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
			{
				object obj = translator.SafeGetCSObj(L, idx);
				if (obj != null)
				{
					if (!(obj is LuaTable))
					{
						return null;
					}
					return obj as LuaTable;
				}
				return null;
			}
			if (!global::XLua.LuaDLL.Lua.lua_istable(L, idx))
			{
				return null;
			}
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
			return new LuaTable(global::XLua.LuaDLL.Lua.luaL_ref(L), translator.luaEnv);
		}

		private object getLuaFunction(global::System.IntPtr L, int idx, object target)
		{
			if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
			{
				object obj = translator.SafeGetCSObj(L, idx);
				if (obj != null)
				{
					if (!(obj is LuaFunction))
					{
						return null;
					}
					return obj as LuaFunction;
				}
				return null;
			}
			if (!global::XLua.LuaDLL.Lua.lua_isfunction(L, idx))
			{
				return null;
			}
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, idx);
			return new LuaFunction(global::XLua.LuaDLL.Lua.luaL_ref(L), translator.luaEnv);
		}

		public void AddCaster(global::System.Type type, ObjectCast oc)
		{
			castersMap[type] = oc;
		}

		private ObjectCast genCaster(global::System.Type type)
		{
			ObjectCast fixTypeGetter = (global::System.IntPtr L, int idx, object target) =>
			{
				if (global::XLua.LuaDLL.Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
				{
					object obj = translator.SafeGetCSObj(L, idx);
					if (obj == null)
					{
						return (object)null;
					}
					return (!type.IsAssignableFrom(obj.GetType())) ? null : obj;
				}
				return (object)null;
			};
			if (typeof(global::System.Delegate).IsAssignableFrom(type))
			{
				return (global::System.IntPtr L, int idx, object target) =>
				{
					object obj = fixTypeGetter(L, idx, target);
					return (obj == null) ? ((!global::XLua.LuaDLL.Lua.lua_isfunction(L, idx)) ? null : translator.CreateDelegateBridge(L, type, idx)) : obj;
				};
			}
			if (typeof(DelegateBridgeBase).IsAssignableFrom(type))
			{
				return (global::System.IntPtr L, int idx, object target) =>
				{
					object obj = fixTypeGetter(L, idx, target);
					return (obj == null) ? ((!global::XLua.LuaDLL.Lua.lua_isfunction(L, idx)) ? null : translator.CreateDelegateBridge(L, null, idx)) : obj;
				};
			}
			if (type.IsInterface)
			{
				return (global::System.IntPtr L, int idx, object target) =>
				{
					object obj = fixTypeGetter(L, idx, target);
					return (obj == null) ? ((!global::XLua.LuaDLL.Lua.lua_istable(L, idx)) ? null : translator.CreateInterfaceBridge(L, type, idx)) : obj;
				};
			}
			if (type.IsEnum)
			{
				return (global::System.IntPtr L, int idx, object target) =>
				{
					object obj = fixTypeGetter(L, idx, target);
					return (obj != null) ? obj : (global::XLua.LuaDLL.Lua.lua_type(L, idx) switch
					{
						LuaTypes.LUA_TSTRING => global::System.Enum.Parse(type, global::XLua.LuaDLL.Lua.lua_tostring(L, idx)), 
						LuaTypes.LUA_TNUMBER => global::System.Enum.ToObject(type, global::XLua.LuaDLL.Lua.xlua_tointeger(L, idx)), 
						_ => throw new global::System.InvalidCastException("invalid value for enum " + type), 
					});
				};
			}
			if (type.IsArray)
			{
				return (global::System.IntPtr L, int idx, object target) =>
				{
					object obj = fixTypeGetter(L, idx, target);
					if (obj == null)
					{
						if (!global::XLua.LuaDLL.Lua.lua_istable(L, idx))
						{
							return (object)null;
						}
						uint num = global::XLua.LuaDLL.Lua.xlua_objlen(L, idx);
						int num2 = global::XLua.LuaDLL.Lua.lua_gettop(L);
						int index = ((idx <= 0) ? (idx + global::XLua.LuaDLL.Lua.lua_gettop(L) + 1) : idx);
						global::System.Type elementType2 = type.GetElementType();
						ObjectCast caster = GetCaster(elementType2);
						global::System.Array array = ((target == null) ? global::System.Array.CreateInstance(elementType2, (int)num) : (target as global::System.Array));
						if (global::XLua.LuaDLL.Lua.lua_checkstack(L, 1))
						{
							if (num == 0)
							{
								return array;
							}
							int num3 = 0;
							while (true)
							{
								global::XLua.LuaDLL.Lua.lua_pushnumber(L, num3 + 1);
								int num4 = global::XLua.LuaDLL.Lua.lua_rawget(L, index);
								if (elementType2.IsPrimitive)
								{
									if (StaticLuaCallbacks.TryPrimitiveArraySet(type, L, array, num3, num2 + 1))
									{
										goto IL_0368;
									}
								}
								else
								{
									InternalGlobals.TryArraySet genTryArraySetPtr = InternalGlobals.genTryArraySetPtr;
									global::System.Threading.Thread.MemoryBarrier();
									if (genTryArraySetPtr != null)
									{
										InternalGlobals.TryArraySet genTryArraySetPtr2 = InternalGlobals.genTryArraySetPtr;
										global::System.Threading.Thread.MemoryBarrier();
										if (genTryArraySetPtr2(type, L, translator, array, num3, num2 + 1))
										{
											goto IL_0368;
										}
									}
								}
								array.SetValue(caster(L, num2 + 1, null), num3);
								IL_0368:
								global::XLua.LuaDLL.Lua.lua_pop(L, 1);
								if (num3 + 1 >= num)
								{
									break;
								}
								num3++;
							}
							return array;
						}
						throw new global::System.Exception("stack overflow while cast to Array");
					}
					return obj;
				};
			}
			if (typeof(global::System.Collections.IList).IsAssignableFrom(type) && type.IsGenericType)
			{
				global::System.Type elementType = type.GetGenericArguments()[0];
				ObjectCast elementCaster = GetCaster(elementType);
				return (global::System.IntPtr L, int idx, object target) =>
				{
					object obj = fixTypeGetter(L, idx, target);
					if (obj == null)
					{
						if (!global::XLua.LuaDLL.Lua.lua_istable(L, idx))
						{
							return (object)null;
						}
						obj = ((target == null) ? global::System.Activator.CreateInstance(type) : target);
						int numLocal2 = global::XLua.LuaDLL.Lua.lua_gettop(L);
						int num2Local2 = ((idx <= 0) ? (idx + global::XLua.LuaDLL.Lua.lua_gettop(L) + 1) : idx);
						global::System.Collections.IList list = obj as global::System.Collections.IList;
						uint num3Local2 = global::XLua.LuaDLL.Lua.xlua_objlen(L, num2Local2);
						if (global::XLua.LuaDLL.Lua.lua_checkstack(L, 1))
						{
							if (num3Local2 == 0)
							{
								return obj;
							}
							int num4Local2 = 0;
							while (true)
							{
								global::XLua.LuaDLL.Lua.lua_pushnumber(L, num4Local2 + 1);
								int num5 = global::XLua.LuaDLL.Lua.lua_rawget(L, num2Local2);
								int count = list.Count;
								bool flag = translator.Assignable(L, numLocal2 + 1, elementType);
								if (target == null || num4Local2 >= count)
								{
									if (flag)
									{
										int num6 = list.Add(elementCaster(L, numLocal2 + 1, null));
									}
								}
								else if (flag)
								{
									list[num4Local2] = elementCaster(L, numLocal2 + 1, list[num4Local2]);
								}
								global::XLua.LuaDLL.Lua.lua_pop(L, 1);
								if (num4Local2 + 1 >= num3Local2)
								{
									break;
								}
								num4Local2++;
							}
							return obj;
						}
						throw new global::System.Exception("stack overflow while cast to IList");
					}
					return obj;
				};
			}
			if (typeof(global::System.Collections.IDictionary).IsAssignableFrom(type) && type.IsGenericType)
			{
				global::System.Type keyType = type.GetGenericArguments()[0];
				ObjectCast keyCaster = GetCaster(keyType);
				global::System.Type valueType = type.GetGenericArguments()[1];
				ObjectCast valueCaster = GetCaster(valueType);
				return (global::System.IntPtr L, int idx, object target) =>
				{
					object obj = fixTypeGetter(L, idx, target);
					if (obj == null)
					{
						if (!global::XLua.LuaDLL.Lua.lua_istable(L, idx))
						{
							return (object)null;
						}
						global::System.Collections.IDictionary dictionary = ((target == null) ? global::System.Activator.CreateInstance(type) : target) as global::System.Collections.IDictionary;
						int numLocal3 = global::XLua.LuaDLL.Lua.lua_gettop(L);
						int index = ((idx <= 0) ? (idx + global::XLua.LuaDLL.Lua.lua_gettop(L) + 1) : idx);
						global::XLua.LuaDLL.Lua.lua_pushnil(L);
						if (global::XLua.LuaDLL.Lua.lua_checkstack(L, 1))
						{
							if (global::XLua.LuaDLL.Lua.lua_next(L, index) == 0)
							{
								return dictionary;
							}
							ObjectCast objectCast = null;
							nint num2Local3 = 0;
							int num3Local3 = 0;
							global::System.Collections.IDictionary dictionary2 = null;
							object obj2 = null;
							do
							{
								if (translator.Assignable(L, numLocal3 + 1, keyType) && translator.Assignable(L, numLocal3 + 2, valueType))
								{
									object obj3 = keyCaster(L, numLocal3 + 1, null);
									ObjectCast objectCast2 = valueCaster;
									bool flag = dictionary.Contains(obj3);
									object target2;
									object key;
									global::System.Collections.IDictionary dictionary4;
									int idx2;
									global::System.IntPtr l;
									ObjectCast objectCast4;
									if (flag)
									{
										target2 = dictionary[obj3];
										ObjectCast objectCast3 = ((!flag) ? objectCast : objectCast2);
										global::System.IntPtr intPtr = ((!flag) ? ((global::System.IntPtr)num2Local3) : L);
										int num4Local3 = ((!flag) ? num3Local3 : (numLocal3 + 2));
										global::System.Collections.IDictionary dictionary3 = ((!flag) ? dictionary2 : dictionary);
										key = ((!flag) ? obj2 : obj3);
										dictionary4 = dictionary3;
										idx2 = num4Local3;
										l = intPtr;
										objectCast4 = objectCast3;
									}
									else
									{
										objectCast4 = objectCast2;
										l = L;
										idx2 = numLocal3 + 2;
										target2 = null;
										dictionary4 = dictionary;
										key = obj3;
									}
									dictionary4[key] = objectCast4(l, idx2, target2);
									ObjectCast objectCast5 = ((!flag) ? objectCast : objectCast2);
									global::System.IntPtr intPtr2 = ((!flag) ? ((global::System.IntPtr)num2Local3) : L);
									int num5 = ((!flag) ? num3Local3 : (numLocal3 + 2));
									global::System.Collections.IDictionary dictionary5 = ((!flag) ? dictionary2 : dictionary);
									obj2 = ((!flag) ? obj2 : obj3);
									dictionary2 = dictionary5;
									num3Local3 = num5;
									num2Local3 = intPtr2;
									objectCast = objectCast5;
								}
								global::XLua.LuaDLL.Lua.lua_pop(L, 1);
							}
							while (global::XLua.LuaDLL.Lua.lua_next(L, index) != 0);
							return dictionary;
						}
						throw new global::System.Exception("stack overflow while cast to IDictionary");
					}
					return obj;
				};
			}
			if (!type.IsClass || !(type.GetConstructor(global::System.Type.EmptyTypes) != null))
			{
				if (!type.IsValueType)
				{
					return fixTypeGetter;
				}
				if (type.IsEnum)
				{
					return fixTypeGetter;
				}
			}
			return (global::System.IntPtr L, int idx, object target) =>
			{
				object obj = fixTypeGetter(L, idx, target);
				if (obj == null)
				{
					if (!global::XLua.LuaDLL.Lua.lua_istable(L, idx))
					{
						return (object)null;
					}
					obj = ((target == null) ? global::System.Activator.CreateInstance(type) : target);
					int numLocal4 = global::XLua.LuaDLL.Lua.lua_gettop(L);
					int index = ((idx <= 0) ? (idx + global::XLua.LuaDLL.Lua.lua_gettop(L) + 1) : idx);
					bool flag = global::XLua.LuaDLL.Lua.lua_checkstack(L, 1);
					global::System.Type type2 = type;
					string message;
					if (flag)
					{
						global::System.Reflection.FieldInfo[] fields = type2.GetFields();
						if (fields.Length < 1)
						{
							return obj;
						}
						long num2Local4 = 0L;
						int num3Local4 = 0;
						ObjectCast objectCast = null;
						nint num4Local4 = 0;
						int num5 = 0;
						global::System.Reflection.FieldInfo fieldInfo = null;
						object obj2 = null;
						while (true)
						{
							global::System.Reflection.FieldInfo fieldInfo2 = fields[(nint)num2Local4];
							global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, fieldInfo2.Name);
							int num6 = global::XLua.LuaDLL.Lua.lua_rawget(L, index);
							if (!global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
							{
								ObjectCasters objectCasters = this;
								try
								{
									ObjectCast caster = objectCasters.GetCaster(fieldInfo2.FieldType);
									ObjectCast objectCast2;
									global::System.IntPtr l;
									int idx2;
									object target2;
									global::System.Reflection.FieldInfo fieldInfo3;
									object obj3;
									if (target != null)
									{
										if (fieldInfo2.FieldType.IsPrimitive)
										{
											objectCast2 = caster;
											l = L;
											idx2 = numLocal4 + 1;
											target2 = null;
											fieldInfo3 = fieldInfo2;
											obj3 = obj;
										}
										else
										{
											target2 = ((!(fieldInfo2.FieldType == typeof(string))) ? fieldInfo2.GetValue(obj) : null);
											ObjectCast objectCast3 = ((target != null) ? caster : objectCast);
											global::System.IntPtr intPtr = ((target != null) ? L : ((global::System.IntPtr)num4Local4));
											int num7 = ((target != null) ? (numLocal4 + 1) : num5);
											global::System.Reflection.FieldInfo fieldInfo4 = ((target != null) ? fieldInfo2 : fieldInfo);
											obj3 = ((target != null) ? obj : obj2);
											fieldInfo3 = fieldInfo4;
											idx2 = num7;
											l = intPtr;
											objectCast2 = objectCast3;
										}
									}
									else
									{
										objectCast2 = caster;
										l = L;
										idx2 = numLocal4 + 1;
										target2 = null;
										fieldInfo3 = fieldInfo2;
										obj3 = obj;
									}
									fieldInfo3.SetValue(obj3, objectCast2(l, idx2, target2));
									ObjectCast objectCast4 = ((target != null) ? caster : objectCast);
									global::System.IntPtr intPtr2 = ((target != null) ? L : ((global::System.IntPtr)num4Local4));
									int num8 = ((target != null) ? (numLocal4 + 1) : num5);
									global::System.Reflection.FieldInfo fieldInfo5 = ((target != null) ? fieldInfo2 : fieldInfo);
									obj2 = ((target != null) ? obj : obj2);
									fieldInfo = fieldInfo5;
									num5 = num8;
									num4Local4 = intPtr2;
									objectCast = objectCast4;
								}
								catch (global::System.Exception ex)
								{
									message = "exception in tran " + fieldInfo2.Name + ", msg=" + ex.Message;
									break;
								}
							}
							global::XLua.LuaDLL.Lua.lua_pop(L, 1);
							if (num3Local4 + 1 >= fields.Length)
							{
								return obj;
							}
							num2Local4 = (uint)(num3Local4 + 1);
							num3Local4++;
						}
					}
					else
					{
						message = "stack overflow while cast to " + type2;
					}
					throw new global::System.Exception(message);
				}
				return obj;
			};
		}

		private ObjectCast genNullableCaster(ObjectCast oc)
		{
			return (global::System.IntPtr L, int idx, object target) => global::XLua.LuaDLL.Lua.lua_isnil(L, idx) ? null : oc(L, idx, target);
		}

		public ObjectCast GetCaster(global::System.Type type)
		{
			global::System.Type type2 = (type.IsByRef ? type.GetElementType() : type);
			global::System.Type underlyingType = global::System.Nullable.GetUnderlyingType(type2);
			ObjectCast objectCast;
			ObjectCast value;
			if (underlyingType != null)
			{
				objectCast = genNullableCaster(GetCaster(underlyingType));
			}
			else if (castersMap.TryGetValue(type2, out value))
			{
				objectCast = value;
			}
			else
			{
				objectCast = genCaster(type2);
				castersMap.Add(type2, objectCast);
			}
			return objectCast;
		}
	}
}
