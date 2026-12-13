using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using XLua.LuaDLL;

namespace XLua
{
	public static class Utils
	{
		private struct MethodKey
		{
			public string Name;

			public bool IsStatic;
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::System.Reflection.PropertyInfo, bool> _003C_003E9__5_0;

			public static global::System.Func<global::System.Reflection.PropertyInfo, bool> _003C_003E9__6_0;

			public static global::System.Func<global::System.Type, bool> _003C_003E9__8_7;

			public static global::System.Func<global::System.Type, bool> _003C_003E9__8_8;

			public static global::System.Func<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>> _003C_003E9__8_0;

			public static global::System.Func<global::System.Type, global::System.Reflection.MethodInfo, global::_003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo>> _003C_003E9__8_1;

			public static global::System.Func<global::_003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo>, bool> _003C_003E9__8_2;

			public static global::System.Func<global::_003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo>, global::System.Type> _003C_003E9__8_3;

			public static global::System.Func<global::_003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo>, global::System.Reflection.MethodInfo> _003C_003E9__8_4;

			public static global::System.Func<global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo>, global::System.Type> _003C_003E9__8_5;

			public static global::System.Func<global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo>, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>> _003C_003E9__8_6;

			public static global::System.Func<global::System.Reflection.MethodInfo, string> _003C_003E9__10_0;

			public static global::System.Func<global::System.Reflection.MethodInfo, string> _003C_003E9__10_1;

			public static global::System.Func<global::System.Reflection.MethodInfo, global::System.Reflection.MethodInfo, global::System.Reflection.MethodInfo> _003C_003E9__10_2;

			internal bool _003CgenItemGetter_003Eb__5_0(global::System.Reflection.PropertyInfo prop)
			{
				return !prop.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string));
			}

			internal bool _003CgenItemSetter_003Eb__6_0(global::System.Reflection.PropertyInfo prop)
			{
				return !prop.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string));
			}

			internal bool _003CGetExtensionMethodsOf_003Eb__8_7(global::System.Type t)
			{
				return t.IsDefined(typeof(global::System.Runtime.CompilerServices.ExtensionAttribute), inherit: false);
			}

			internal bool _003CGetExtensionMethodsOf_003Eb__8_8(global::System.Type t)
			{
				return t.IsDefined(typeof(global::System.Runtime.CompilerServices.ExtensionAttribute), inherit: false);
			}

			internal global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo> _003CGetExtensionMethodsOf_003Eb__8_0(global::System.Type type)
			{
				return type.GetMethods(global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public);
			}

			internal _003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo> _003CGetExtensionMethodsOf_003Eb__8_1(global::System.Type type, global::System.Reflection.MethodInfo method)
			{
				return new _003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo>(type, method);
			}

			internal bool _003CGetExtensionMethodsOf_003Eb__8_2(_003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo> _003C_003Eh__TransparentIdentifier0)
			{
				if (_003C_003Eh__TransparentIdentifier0.method.IsDefined(typeof(global::System.Runtime.CompilerServices.ExtensionAttribute), inherit: false))
				{
					return IsSupportedMethod(_003C_003Eh__TransparentIdentifier0.method);
				}
				return false;
			}

			internal global::System.Type _003CGetExtensionMethodsOf_003Eb__8_3(_003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo> _003C_003Eh__TransparentIdentifier0)
			{
				return getExtendedType(_003C_003Eh__TransparentIdentifier0.method);
			}

			internal global::System.Reflection.MethodInfo _003CGetExtensionMethodsOf_003Eb__8_4(_003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo> _003C_003Eh__TransparentIdentifier0)
			{
				return _003C_003Eh__TransparentIdentifier0.method;
			}

			internal global::System.Type _003CGetExtensionMethodsOf_003Eb__8_5(global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo> g)
			{
				return g.Key;
			}

			internal global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo> _003CGetExtensionMethodsOf_003Eb__8_6(global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo> g)
			{
				return g;
			}

			internal string _003CmakeReflectionWrap_003Eb__10_0(global::System.Reflection.MethodInfo p)
			{
				return p.Name;
			}

			internal string _003CmakeReflectionWrap_003Eb__10_1(global::System.Reflection.MethodInfo q)
			{
				return q.Name;
			}

			internal global::System.Reflection.MethodInfo _003CmakeReflectionWrap_003Eb__10_2(global::System.Reflection.MethodInfo p, global::System.Reflection.MethodInfo q)
			{
				return p;
			}
		}

		public const int OBJ_META_IDX = -4;

		public const int METHOD_IDX = -3;

		public const int GETTER_IDX = -2;

		public const int SETTER_IDX = -1;

		public const int CLS_IDX = -4;

		public const int CLS_META_IDX = -3;

		public const int CLS_GETTER_IDX = -2;

		public const int CLS_SETTER_IDX = -1;

		public const string LuaIndexsFieldName = "LuaIndexs";

		public const string LuaNewIndexsFieldName = "LuaNewIndexs";

		public const string LuaClassIndexsFieldName = "LuaClassIndexs";

		public const string LuaClassNewIndexsFieldName = "LuaClassNewIndexs";

		public static bool LoadField(global::System.IntPtr L, int idx, string field_name)
		{
			int index = ((idx <= 0) ? (idx + global::XLua.LuaDLL.Lua.lua_gettop(L) + 1) : idx);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, field_name);
			int num = global::XLua.LuaDLL.Lua.lua_rawget(L, index);
			return !global::XLua.LuaDLL.Lua.lua_isnil(L, -1);
		}

		public static global::System.IntPtr GetMainState(global::System.IntPtr L)
		{
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_main_thread");
			int num = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			global::System.IntPtr result = (global::XLua.LuaDLL.Lua.lua_isthread(L, -1) ? global::XLua.LuaDLL.Lua.lua_tothread(L, -1) : ((global::System.IntPtr)(nint)0));
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			return result;
		}

		public static global::System.Collections.Generic.List<global::System.Type> GetAllTypes(bool exclude_generic_definition = true)
		{
			global::System.Collections.Generic.List<global::System.Type> list = new global::System.Collections.Generic.List<global::System.Type>();
			global::System.Reflection.Assembly[] assemblies = global::System.AppDomain.CurrentDomain.GetAssemblies();
			if (assemblies.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					try
					{
						switch (num2)
						{
						default:
							list.AddRange(from type in assemblies[(nint)num].GetTypes()
								where !exclude_generic_definition || !type.IsGenericTypeDefinition
								select type);
							goto case 1;
						case 1:
							if (num + 1L >= assemblies.Length)
							{
								break;
							}
							num++;
							goto default;
						}
					}
					catch (global::System.Exception)
					{
						num2 = 1;
						continue;
					}
					break;
				}
			}
			return list;
		}

		private static global::XLua.LuaDLL.lua_CSFunction genFieldGetter(global::System.Type type, global::System.Reflection.FieldInfo field)
		{
			return (!field.IsStatic) ? ((global::XLua.LuaDLL.lua_CSFunction)((global::System.IntPtr L) =>
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				if (obj != null && type.IsInstanceOfType(obj))
				{
					objectTranslator.PushAny(L, field.GetValue(obj));
					return 1;
				}
				return global::XLua.LuaDLL.Lua.luaL_error(L, "Expected type " + type?.ToString() + ", but got " + ((obj == null) ? "null" : obj.GetType().ToString()) + ", while get field " + field);
			})) : ((global::XLua.LuaDLL.lua_CSFunction)((global::System.IntPtr L) =>
			{
				ObjectTranslatorPool.Instance.Find(L).PushAny(L, field.GetValue(null));
				return 1;
			}));
		}

		private static global::XLua.LuaDLL.lua_CSFunction genFieldSetter(global::System.Type type, global::System.Reflection.FieldInfo field)
		{
			return (!field.IsStatic) ? ((global::XLua.LuaDLL.lua_CSFunction)((global::System.IntPtr L) =>
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				object obj = objectTranslator.FastGetCSObj(L, 1);
				string[] array;
				if (obj != null && type.IsInstanceOfType(obj))
				{
					object obj2 = objectTranslator.GetObject(L, 2, field.FieldType);
					if (field.FieldType.IsValueType)
					{
						bool flag = global::System.Nullable.GetUnderlyingType(field.FieldType) == null;
						if (obj2 == null && flag)
						{
							array = new string[5]
							{
								type.Name,
								".",
								field.Name,
								" Expected type ",
								field.FieldType?.ToString()
							};
							return global::XLua.LuaDLL.Lua.luaL_error(L, string.Concat(array));
						}
					}
					field.SetValue(obj, obj2);
					if (type.IsValueType)
					{
						objectTranslator.Update(L, 1, obj);
					}
					return 0;
				}
				array = new string[6]
				{
					"Expected type ",
					type?.ToString(),
					", but got ",
					(obj == null) ? "null" : obj.GetType().ToString(),
					", while set field ",
					field?.ToString()
				};
				return global::XLua.LuaDLL.Lua.luaL_error(L, string.Concat(array));
			})) : ((global::XLua.LuaDLL.lua_CSFunction)((global::System.IntPtr L) =>
			{
				object obj = ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, field.FieldType);
				if (field.FieldType.IsValueType)
				{
					bool flag = global::System.Nullable.GetUnderlyingType(field.FieldType) == null;
					if (obj != null)
					{
						field.SetValue(null, obj);
						return 0;
					}
					if (!flag)
					{
						field.SetValue(null, obj);
						return 0;
					}
					return global::XLua.LuaDLL.Lua.luaL_error(L, type.Name + "." + field.Name + " Expected type " + field.FieldType);
				}
				field.SetValue(null, obj);
				return 0;
			}));
		}

		private static global::XLua.LuaDLL.lua_CSFunction genItemGetter(global::System.Type type, global::System.Reflection.PropertyInfo[] props)
		{
			props = props.Where((global::System.Reflection.PropertyInfo prop) => !prop.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string))).ToArray();
			int num = props.Length;
			if (num != 0)
			{
				global::System.Type[] params_type = new global::System.Type[num];
				global::System.Reflection.PropertyInfo[] array = props;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					int num4 = array.Length;
					if (num2 >= num4)
					{
						break;
					}
					if ((uint)num2 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Reflection.PropertyInfo propertyInfo = array[(nint)num3];
					global::System.Type[] array2 = params_type;
					global::System.Type parameterType = propertyInfo.GetIndexParameters()[0].ParameterType;
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (parameterType is not null)
					{
						object obj = parameterType;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num3] = parameterType;
					array = props;
					num2++;
					num3++;
				}
				object[] arg = new object[1];
				return (global::System.IntPtr L) =>
				{
					ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
					object obj2 = objectTranslator.FastGetCSObj(L, 1);
					string[] array7;
					if (obj2 != null && type.IsInstanceOfType(obj2))
					{
						global::System.Reflection.PropertyInfo[] array3 = props;
						long num5 = 4L;
						int num6 = 4;
						while (true)
						{
							if (num5 + -4L >= array3.Length)
							{
								global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: false);
								return 1;
							}
							if (objectTranslator.Assignable(L, 2, params_type[(nint)(num5 + -4L)]))
							{
								break;
							}
							array3 = props;
							if (array3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							num5++;
							num6++;
						}
						global::System.Reflection.PropertyInfo[] array4 = props;
						if ((uint)(num6 + -4) >= (uint)array4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Reflection.PropertyInfo propertyInfo2 = default;
						try
						{
							global::System.Type[] array5 = params_type;
							propertyInfo2 = array4[(nint)(num5 + -4L)];
							if ((uint)(num6 + -4) >= (uint)array5.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							object obj3 = objectTranslator.GetObject(L, 2, array5[(nint)(num5 + -4L)]);
							object[] array6 = arg;
							if (array6 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (obj3 != null && ((!array6.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array6[0] = obj3;
							object value = propertyInfo2.GetValue(obj2, arg);
							global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: true);
							objectTranslator.PushAny(L, value);
						}
						catch (global::System.Exception ex)
						{
							array7 = new string[8]
							{
								"try to get ",
								type?.ToString(),
								".",
								propertyInfo2.Name,
								" throw a exception:",
								ex?.ToString(),
								",stack:",
								ex.StackTrace
							};
							return global::XLua.LuaDLL.Lua.luaL_error(L, string.Concat(array7));
						}
						return 2;
					}
					array7 = new string[6]
					{
						"Expected type ",
						type?.ToString(),
						", but got ",
						(obj2 == null) ? "null" : obj2.GetType().ToString(),
						", while get prop ",
						props[0].Name
					};
					return global::XLua.LuaDLL.Lua.luaL_error(L, string.Concat(array7));
				};
			}
			return null;
		}

		private static global::XLua.LuaDLL.lua_CSFunction genItemSetter(global::System.Type type, global::System.Reflection.PropertyInfo[] props)
		{
			props = props.Where((global::System.Reflection.PropertyInfo prop) => !prop.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof(string))).ToArray();
			int num = props.Length;
			if (num != 0)
			{
				global::System.Type[] params_type = new global::System.Type[num];
				global::System.Reflection.PropertyInfo[] array = props;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					int num4 = array.Length;
					if (num2 >= num4)
					{
						break;
					}
					if ((uint)num2 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Reflection.PropertyInfo propertyInfo = array[(nint)num3];
					global::System.Type[] array2 = params_type;
					global::System.Type parameterType = propertyInfo.GetIndexParameters()[0].ParameterType;
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (parameterType is not null)
					{
						object obj = parameterType;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)num3] = parameterType;
					array = props;
					num2++;
					num3++;
				}
				object[] arg = new object[1];
				return (global::System.IntPtr L) =>
				{
					ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
					object obj2 = objectTranslator.FastGetCSObj(L, 1);
					string[] array7;
					if (obj2 != null && type.IsInstanceOfType(obj2))
					{
						global::System.Reflection.PropertyInfo[] array3 = props;
						long num5 = 4L;
						int num6 = 4;
						while (true)
						{
							if (num5 + -4L >= array3.Length)
							{
								global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: false);
								return 1;
							}
							if (objectTranslator.Assignable(L, 2, params_type[(nint)(num5 + -4L)]))
							{
								break;
							}
							array3 = props;
							if (array3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							num5++;
							num6++;
						}
						global::System.Reflection.PropertyInfo[] array4 = props;
						if ((uint)(num6 + -4) >= (uint)array4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Reflection.PropertyInfo propertyInfo2 = default;
						try
						{
							global::System.Type[] array5 = params_type;
							propertyInfo2 = array4[(nint)(num5 + -4L)];
							if ((uint)(num6 + -4) >= (uint)array5.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							object[] array6 = arg;
							object obj3 = objectTranslator.GetObject(L, 2, array5[(nint)(num5 + -4L)]);
							if (array6 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (obj3 != null && ((!array6.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array6[0] = obj3;
							object obj4 = objectTranslator.GetObject(L, 3, propertyInfo2.PropertyType);
							if (obj4 == null)
							{
								return global::XLua.LuaDLL.Lua.luaL_error(L, type.Name + "." + propertyInfo2.Name + " Expected type " + propertyInfo2.PropertyType);
							}
							propertyInfo2.SetValue(obj2, obj4, arg);
							global::XLua.LuaDLL.Lua.lua_pushboolean(L, value: true);
						}
						catch (global::System.Exception ex)
						{
							array7 = new string[8]
							{
								"try to set ",
								type?.ToString(),
								".",
								propertyInfo2.Name,
								" throw a exception:",
								ex?.ToString(),
								",stack:",
								ex.StackTrace
							};
							return global::XLua.LuaDLL.Lua.luaL_error(L, string.Concat(array7));
						}
						return 1;
					}
					array7 = new string[6]
					{
						"Expected type ",
						type?.ToString(),
						", but got ",
						(obj2 == null) ? "null" : obj2.GetType().ToString(),
						", while set prop ",
						props[0].Name
					};
					return global::XLua.LuaDLL.Lua.luaL_error(L, string.Concat(array7));
				};
			}
			return null;
		}

		private static global::XLua.LuaDLL.lua_CSFunction genEnumCastFrom(global::System.Type type)
		{
			return (global::System.IntPtr L) =>
			{
				try
				{
					return ObjectTranslatorPool.Instance.Find(L).TranslateToEnumToTop(L, type, 1);
				}
				catch (global::System.Exception ex)
				{
					return global::XLua.LuaDLL.Lua.luaL_error(L, "cast to " + type?.ToString() + " exception:" + ex);
				}
			};
		}

		internal static global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo> GetExtensionMethodsOf(global::System.Type type_to_be_extend)
		{
			global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>> extensionMethodMap = InternalGlobals.extensionMethodMap;
			global::System.Threading.Thread.MemoryBarrier();
			if (extensionMethodMap == null)
			{
				global::System.Collections.Generic.List<global::System.Type> list = new global::System.Collections.Generic.List<global::System.Type>();
				object obj = GetAllTypes().GetEnumerator();
				while (((global::System.Collections.IEnumerator)obj).MoveNext())
				{
					global::System.Type current = ((global::System.Collections.Generic.IEnumerator<global::System.Type>)obj).Current;
					if (current.IsDefined(typeof(global::System.Runtime.CompilerServices.ExtensionAttribute), inherit: false) && current.IsDefined(typeof(ReflectionUseAttribute), inherit: false))
					{
						list.Add(current);
					}
					if (!current.IsAbstract || !current.IsSealed)
					{
						continue;
					}
					global::System.Reflection.FieldInfo[] fields = current.GetFields(global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
					if (fields.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
							if (fieldInfo.IsDefined(typeof(ReflectionUseAttribute), inherit: false) && typeof(global::System.Collections.Generic.IEnumerable<global::System.Type>).IsAssignableFrom(fieldInfo.FieldType))
							{
								object value = fieldInfo.GetValue(null);
								global::System.Collections.Generic.IEnumerable<global::System.Type> source = value as global::System.Collections.Generic.IEnumerable<global::System.Type>;
								list.AddRange(source.Where((global::System.Type t) => t.IsDefined(typeof(global::System.Runtime.CompilerServices.ExtensionAttribute), inherit: false)));
							}
							if (num2 + 1 >= fields.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					global::System.Reflection.PropertyInfo[] properties = current.GetProperties(global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
					if (properties.Length < 1)
					{
						continue;
					}
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::System.Reflection.PropertyInfo propertyInfo = properties[(nint)num3];
						if (propertyInfo.IsDefined(typeof(ReflectionUseAttribute), inherit: false) && typeof(global::System.Collections.Generic.IEnumerable<global::System.Type>).IsAssignableFrom(propertyInfo.PropertyType))
						{
							object value2 = propertyInfo.GetValue(null, null);
							global::System.Collections.Generic.IEnumerable<global::System.Type> source2 = value2 as global::System.Collections.Generic.IEnumerable<global::System.Type>;
							list.AddRange(source2.Where((global::System.Type t) => t.IsDefined(typeof(global::System.Runtime.CompilerServices.ExtensionAttribute), inherit: false)));
						}
						if (num4 + 1 >= properties.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				((global::System.IDisposable)obj).Dispose();
				global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>> extensionMethodMap2 = (from type in list
					from method in type.GetMethods(global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public)
					select new _003C_003Ef__AnonymousType14<global::System.Type, global::System.Reflection.MethodInfo>(type, method) into _003C_003Eh__TransparentIdentifier0
					where _003C_003Eh__TransparentIdentifier0.method.IsDefined(typeof(global::System.Runtime.CompilerServices.ExtensionAttribute), inherit: false) && IsSupportedMethod(_003C_003Eh__TransparentIdentifier0.method)
					group _003C_003Eh__TransparentIdentifier0.method by getExtendedType(_003C_003Eh__TransparentIdentifier0.method)).ToDictionary((global::System.Func<global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo>, global::System.Type>)((global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo> g) => g.Key), (global::System.Func<global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo>, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>>)((global::System.Linq.IGrouping<global::System.Type, global::System.Reflection.MethodInfo> g) => g));
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(InternalGlobals).TypeHandle);
				global::System.Threading.Thread.MemoryBarrier();
				InternalGlobals.extensionMethodMap = extensionMethodMap2;
			}
			global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo>> extensionMethodMap3 = InternalGlobals.extensionMethodMap;
			global::System.Threading.Thread.MemoryBarrier();
			bool flag = extensionMethodMap3.TryGetValue(type_to_be_extend, out var value3);
			return value3;
		}

		private static void makeReflectionWrap(global::System.IntPtr L, global::System.Type type, int cls_field, int cls_getter, int cls_setter, int obj_field, int obj_getter, int obj_setter, int obj_meta, out global::XLua.LuaDLL.lua_CSFunction item_getter, out global::XLua.LuaDLL.lua_CSFunction item_setter, global::System.Reflection.BindingFlags access)
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			global::System.Reflection.FieldInfo[] fields = type.GetFields(access | (global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static));
			global::System.Reflection.EventInfo[] events = type.GetEvents(access | (global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic));
			bool flag = global::XLua.LuaDLL.Lua.lua_checkstack(L, 2);
			if (fields.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
					string fieldName = fieldInfo.Name;
					if (!fieldInfo.IsStatic || (!fieldInfo.Name.StartsWith("__Hotfix") && !fieldInfo.Name.StartsWith("_c__Hotfix")) || !typeof(global::System.Delegate).IsAssignableFrom(fieldInfo.FieldType))
					{
						if (events.Any((global::System.Reflection.EventInfo e) => e.Name == fieldName))
						{
							fieldName = "&" + fieldName;
						}
						int index;
						if (fieldInfo.IsStatic && (fieldInfo.IsInitOnly || fieldInfo.IsLiteral))
						{
							global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, fieldName);
							objectTranslator.PushAny(L, fieldInfo.GetValue(null));
							index = cls_field;
						}
						else
						{
							global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, fieldName);
							objectTranslator.PushFixCSFunction(L, genFieldGetter(type, fieldInfo));
							global::XLua.LuaDLL.Lua.lua_rawset(L, (!fieldInfo.IsStatic) ? obj_getter : cls_getter);
							global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, fieldName);
							objectTranslator.PushFixCSFunction(L, genFieldSetter(type, fieldInfo));
							index = ((!fieldInfo.IsStatic) ? obj_setter : cls_setter);
						}
						global::XLua.LuaDLL.Lua.lua_rawset(L, index);
					}
					if (num2 + 1 >= fields.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::System.Reflection.EventInfo[] events2 = type.GetEvents(access | (global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static));
			if (events2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::System.Reflection.EventInfo eventInfo = events2[(nint)num3];
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, eventInfo.Name);
					objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache.GetEventWrap(type, eventInfo.Name));
					global::XLua.LuaDLL.Lua.lua_rawset(L, (!((!(eventInfo.GetAddMethod(nonPublic: true) != null)) ? eventInfo.GetRemoveMethod(nonPublic: true) : eventInfo.GetAddMethod(nonPublic: true)).IsStatic) ? obj_field : cls_field);
					if (num4 + 1 >= events2.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			global::System.Collections.Generic.List<global::System.Reflection.PropertyInfo> list = new global::System.Collections.Generic.List<global::System.Reflection.PropertyInfo>();
			global::System.Reflection.PropertyInfo[] properties = type.GetProperties(access | (global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static));
			if (properties.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					global::System.Reflection.PropertyInfo propertyInfo = properties[(nint)num5];
					if (propertyInfo.GetIndexParameters().Length != 0)
					{
						list.Add(propertyInfo);
					}
					if (num6 + 1 >= properties.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			global::System.Reflection.PropertyInfo[] array = list.ToArray();
			item_getter = ((array.Length == 0) ? null : genItemGetter(type, array));
			item_setter = ((array.Length == 0) ? null : genItemSetter(type, array));
			global::System.Reflection.MethodInfo[] array2 = type.GetMethods(access | (global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static));
			if (access == global::System.Reflection.BindingFlags.NonPublic)
			{
				array2 = (from p in type.GetMethods(access | (global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public))
					join q in array2 on p.Name equals q.Name
					select p).ToArray();
			}
			global::System.Collections.Generic.Dictionary<global::XLua.Utils.MethodKey, global::System.Collections.Generic.List<global::System.Reflection.MemberInfo>> dictionary = new global::System.Collections.Generic.Dictionary<global::XLua.Utils.MethodKey, global::System.Collections.Generic.List<global::System.Reflection.MemberInfo>>();
			if (array2.Length >= 1)
			{
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					global::System.Reflection.MethodInfo methodInfo = array2[(nint)num7];
					string name = methodInfo.Name;
					bool isStatic = methodInfo.IsStatic;
					global::System.Collections.Generic.List<global::System.Reflection.MemberInfo> list2;
					if (dictionary.TryGetValue(new MethodKey
					{
						Name = name,
						IsStatic = isStatic
					}, out var value))
					{
						list2 = value;
					}
					else
					{
						if ((!methodInfo.IsSpecialName || ((!(methodInfo.Name == "get_Item") || methodInfo.GetParameters().Length != 1) && (!(methodInfo.Name == "set_Item") || methodInfo.GetParameters().Length != 2)) || methodInfo.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(string))) && ((!name.StartsWith("add_") && !name.StartsWith("remove_")) || !methodInfo.IsSpecialName))
						{
							if (name.StartsWith("op_") && methodInfo.IsSpecialName)
							{
								global::System.Collections.Generic.Dictionary<string, string> supportOp = InternalGlobals.supportOp;
								global::System.Threading.Thread.MemoryBarrier();
								if (supportOp.ContainsKey(name))
								{
									goto IL_0f92;
								}
							}
							else
							{
								bool isStatic2;
								int num9;
								int num10;
								if (name.StartsWith("get_") && methodInfo.IsSpecialName && methodInfo.GetParameters().Length != 1)
								{
									string text = methodInfo.Name.Substring(4);
									global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, text);
									objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache._GenMethodWrap(methodInfo.DeclaringType, text, new global::System.Reflection.MethodBase[1] { methodInfo }).Call);
									isStatic2 = methodInfo.IsStatic;
									num9 = cls_getter;
									num10 = obj_getter;
								}
								else
								{
									if (!name.StartsWith("set_") || !methodInfo.IsSpecialName || methodInfo.GetParameters().Length == 2)
									{
										if (!(name == ".ctor") || !methodInfo.IsConstructor)
										{
											goto IL_0f92;
										}
										goto IL_1017;
									}
									string text2 = methodInfo.Name.Substring(4);
									global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, text2);
									objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache._GenMethodWrap(methodInfo.DeclaringType, text2, new global::System.Reflection.MethodBase[1] { methodInfo }).Call);
									isStatic2 = methodInfo.IsStatic;
									num9 = cls_setter;
									num10 = obj_setter;
								}
								global::XLua.LuaDLL.Lua.lua_rawset(L, (!isStatic2) ? num10 : num9);
							}
						}
						goto IL_1017;
					}
					IL_0ff1:
					list2.Add(methodInfo);
					goto IL_1017;
					IL_0f92:
					if (value == null)
					{
						list2 = new global::System.Collections.Generic.List<global::System.Reflection.MemberInfo>();
						dictionary.Add(new MethodKey
						{
							Name = name,
							IsStatic = isStatic
						}, list2);
						goto IL_0ff1;
					}
					value.Add(methodInfo);
					IL_1017:
					if (num8 + 1 >= array2.Length)
					{
						break;
					}
					num7 = (uint)(num8 + 1);
					num8++;
				}
			}
			global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo> extensionMethodsOf = GetExtensionMethodsOf(type);
			if (extensionMethodsOf != null)
			{
				foreach (global::System.Reflection.MethodInfo item in extensionMethodsOf)
				{
					string name2 = item.Name;
					if (dictionary.TryGetValue(new MethodKey
					{
						Name = name2
					}, out var value2))
					{
						value2.Add(item);
						continue;
					}
					global::System.Collections.Generic.List<global::System.Reflection.MemberInfo> list3 = new global::System.Collections.Generic.List<global::System.Reflection.MemberInfo>();
					list3.Add(item);
					dictionary.Add(new MethodKey
					{
						Name = name2
					}, list3);
				}
			}
			foreach (global::System.Collections.Generic.KeyValuePair<global::XLua.Utils.MethodKey, global::System.Collections.Generic.List<global::System.Reflection.MemberInfo>> item2 in dictionary)
			{
				if (item2.Key.Name.StartsWith("op_"))
				{
					global::System.Collections.Generic.Dictionary<string, string> supportOp2 = InternalGlobals.supportOp;
					global::System.Threading.Thread.MemoryBarrier();
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, supportOp2[item2.Key.Name]);
					objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache._GenMethodWrap(methodBases: item2.Value.ToArray(), type: type, methodName: item2.Key.Name).Call);
					global::XLua.LuaDLL.Lua.lua_rawset(L, obj_meta);
				}
				else
				{
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, item2.Key.Name);
					objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache._GenMethodWrap(methodBases: item2.Value.ToArray(), type: type, methodName: item2.Key.Name).Call);
					global::XLua.LuaDLL.Lua.lua_rawset(L, item2.Key.IsStatic ? cls_field : obj_field);
				}
			}
		}

		public static void loadUpvalue(global::System.IntPtr L, global::System.Type type, string metafunc, int index)
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, metafunc);
			int num = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			objectTranslator.Push(L, type);
			int num2 = global::XLua.LuaDLL.Lua.lua_rawget(L, -2);
			global::XLua.LuaDLL.Lua.lua_remove(L, -2);
			if (index < 1)
			{
				return;
			}
			int num3 = -1;
			int num4 = 1;
			while (true)
			{
				global::System.IntPtr intPtr = global::XLua.LuaDLL.Lua.lua_getupvalue(L, num3, num4);
				if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
				{
					global::XLua.LuaDLL.Lua.lua_pop(L, 1);
					global::XLua.LuaDLL.Lua.lua_newtable(L);
					global::XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
					global::System.IntPtr intPtr2 = global::XLua.LuaDLL.Lua.lua_setupvalue(L, num3 + -2, num4);
				}
				if (num4 + 1 > index)
				{
					break;
				}
				num3 += -1;
				num4++;
			}
			if (index < 1)
			{
				return;
			}
			int num5 = index;
			while (true)
			{
				global::XLua.LuaDLL.Lua.lua_remove(L, -2);
				if (num5 == 1)
				{
					break;
				}
				num5 += -1;
			}
		}

		public static void RegisterEnumType(global::System.IntPtr L, global::System.Type type)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			string[] names = global::System.Enum.GetNames(type);
			if (names.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				string text = names[(nint)num];
				RegisterObject(L, translator, -4, text, global::System.Enum.Parse(type, text));
				if (num + 1L >= names.Length)
				{
					break;
				}
				num++;
			}
		}

		public static void MakePrivateAccessible(global::System.IntPtr L, global::System.Type type)
		{
			bool flag = global::XLua.LuaDLL.Lua.lua_checkstack(L, 20);
			int newTop = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
			string text;
			if (!global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
			{
				int obj_meta = global::XLua.LuaDLL.Lua.lua_gettop(L);
				LoadCSTable(L, type);
				if (!global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
				{
					int cls_field = global::XLua.LuaDLL.Lua.lua_gettop(L);
					loadUpvalue(L, type, "LuaIndexs", 2);
					int obj_getter = global::XLua.LuaDLL.Lua.lua_gettop(L);
					loadUpvalue(L, type, "LuaIndexs", 1);
					int obj_field = global::XLua.LuaDLL.Lua.lua_gettop(L);
					loadUpvalue(L, type, "LuaNewIndexs", 1);
					int obj_setter = global::XLua.LuaDLL.Lua.lua_gettop(L);
					loadUpvalue(L, type, "LuaClassIndexs", 1);
					int cls_getter = global::XLua.LuaDLL.Lua.lua_gettop(L);
					loadUpvalue(L, type, "LuaClassNewIndexs", 1);
					makeReflectionWrap(L, type, cls_field, cls_getter, global::XLua.LuaDLL.Lua.lua_gettop(L), obj_field, obj_getter, obj_setter, obj_meta, out var _, out var _, global::System.Reflection.BindingFlags.NonPublic);
					global::XLua.LuaDLL.Lua.lua_settop(L, newTop);
					global::System.Type[] nestedTypes = type.GetNestedTypes(global::System.Reflection.BindingFlags.NonPublic);
					if (nestedTypes.Length < 1)
					{
						return;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::System.Type type2 = nestedTypes[(nint)num];
						if ((type2.IsAbstract || !typeof(global::System.Delegate).IsAssignableFrom(type2)) && !type2.IsGenericTypeDefinition)
						{
							bool flag2 = ObjectTranslatorPool.Instance.Find(L).TryDelayWrapLoader(L, type2);
							MakePrivateAccessible(L, type2);
						}
						if (num2 + 1 >= nestedTypes.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return;
				}
				global::XLua.LuaDLL.Lua.lua_settop(L, newTop);
				text = "can not find the class for ";
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_settop(L, newTop);
				text = "can not find the metatable for ";
			}
			throw new global::System.Exception(text + type.ToString());
		}

		[MonoPInvokeCallback(typeof(global::XLua.LuaDLL.lua_CSFunction))]
		internal static int LazyReflectionCall(global::System.IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.Get(L, global::XLua.LuaDLL.Lua.xlua_upvalueindex(1), out global::System.Type v);
				int num = global::XLua.LuaDLL.Lua.xlua_tointeger(L, global::XLua.LuaDLL.Lua.xlua_upvalueindex(2));
				string memberName = global::XLua.LuaDLL.Lua.lua_tostring(L, global::XLua.LuaDLL.Lua.xlua_upvalueindex(3));
				bool flag = global::XLua.LuaDLL.Lua.lua_toboolean(L, global::XLua.LuaDLL.Lua.xlua_upvalueindex(4));
				if ((uint)num <= 5u)
				{
					global::XLua.LuaDLL.lua_CSFunction lua_CSFunction2;
					switch (num)
					{
					case 5:
					{
						string name3 = memberName;
						global::System.Reflection.EventInfo eventInfo = v.GetEvent(name3);
						if (eventInfo == null)
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "can not find " + memberName + " for " + v);
						}
						if (flag)
						{
							LoadCSTable(L, v);
						}
						else
						{
							loadUpvalue(L, v, "LuaIndexs", 1);
						}
						if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "can not find the meta info for " + v);
						}
						lua_CSFunction2 = objectTranslator.methodWrapsCache.GetEventWrap(eventName: eventInfo.Name, type: v);
						goto IL_0a20;
					}
					case 3:
					case 4:
					{
						string name4 = memberName;
						global::System.Reflection.PropertyInfo property = v.GetProperty(name4);
						if (property == null)
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "can not find " + memberName + " for " + v);
						}
						if (flag)
						{
							if (num == 3)
							{
								loadUpvalue(L, v, "LuaClassIndexs", 1);
							}
							else
							{
								loadUpvalue(L, v, "LuaClassNewIndexs", 1);
							}
						}
						else if (num == 3)
						{
							loadUpvalue(L, v, "LuaIndexs", 2);
						}
						else
						{
							loadUpvalue(L, v, "LuaNewIndexs", 1);
						}
						if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "can not find the meta info for " + v);
						}
						lua_CSFunction2 = objectTranslator.methodWrapsCache._GenMethodWrap(property.DeclaringType, property.Name, new global::System.Reflection.MethodBase[1] { (num != 3) ? property.GetSetMethod() : property.GetGetMethod() }).Call;
						goto IL_0a20;
					}
					case 1:
					case 2:
					{
						string name2 = memberName;
						global::System.Reflection.FieldInfo field = v.GetField(name2);
						if (field == null)
						{
							return global::XLua.LuaDLL.Lua.luaL_error(L, "can not find " + memberName + " for " + v);
						}
						if (flag)
						{
							if (num == 1)
							{
								loadUpvalue(L, v, "LuaClassIndexs", 1);
								lua_CSFunction2 = genFieldGetter(v, field);
							}
							else
							{
								loadUpvalue(L, v, "LuaClassNewIndexs", 1);
								lua_CSFunction2 = genFieldSetter(v, field);
							}
						}
						else if (num == 1)
						{
							loadUpvalue(L, v, "LuaIndexs", 2);
							lua_CSFunction2 = genFieldGetter(v, field);
						}
						else
						{
							loadUpvalue(L, v, "LuaNewIndexs", 1);
							lua_CSFunction2 = genFieldSetter(v, field);
						}
						goto IL_0a20;
					}
					default:
						{
							string name = memberName;
							global::System.Reflection.MemberInfo[] member = v.GetMember(name);
							if (member == null || member.Length == 0)
							{
								break;
							}
							global::System.Collections.Generic.IEnumerable<global::System.Reflection.MemberInfo> source;
							if (flag)
							{
								source = member;
							}
							else
							{
								global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo> extensionMethodsOf = GetExtensionMethodsOf(v);
								source = ((extensionMethodsOf != null) ? member.Concat(extensionMethodsOf.Where((global::System.Reflection.MethodInfo m) => m.Name == memberName).Cast<global::System.Reflection.MemberInfo>()) : member);
							}
							lua_CSFunction2 = objectTranslator.methodWrapsCache._GenMethodWrap(methodName: memberName, methodBases: source.ToArray(), type: v).Call;
							if (flag)
							{
								LoadCSTable(L, v);
							}
							else
							{
								loadUpvalue(L, v, "LuaIndexs", 1);
							}
							if (!global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
							{
								goto IL_0a20;
							}
							return global::XLua.LuaDLL.Lua.luaL_error(L, "can not find the meta info for " + v);
						}
						IL_0a20:
						global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, memberName);
						objectTranslator.PushFixCSFunction(L, lua_CSFunction2);
						global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
						global::XLua.LuaDLL.Lua.lua_pop(L, 1);
						return lua_CSFunction2(L);
					}
					return global::XLua.LuaDLL.Lua.luaL_error(L, "can not find " + memberName + " for " + v);
				}
				return global::XLua.LuaDLL.Lua.luaL_error(L, "unsupport member type" + (LazyMemberTypes)num);
			}
			catch (global::System.Exception ex)
			{
				return global::XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LazyReflectionCall:" + ex);
			}
		}

		public static void ReflectionWrap(global::System.IntPtr L, global::System.Type type, bool privateAccessible)
		{
			bool flag = global::XLua.LuaDLL.Lua.lua_checkstack(L, 20);
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			global::XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
			if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
			{
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
				int num2 = global::XLua.LuaDLL.Lua.luaL_newmetatable(L, type.FullName);
			}
			global::XLua.LuaDLL.Lua.lua_pushlightuserdata(L, global::XLua.LuaDLL.Lua.xlua_tag());
			global::XLua.LuaDLL.Lua.lua_pushnumber(L, 1.0);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			int num3 = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			int index = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			int num4 = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			int num5 = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			int num6 = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			int num7 = global::XLua.LuaDLL.Lua.lua_gettop(L);
			SetCSTable(L, type, num7);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			int num8 = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.lua_newtable(L);
			int num9 = global::XLua.LuaDLL.Lua.lua_gettop(L);
			makeReflectionWrap(L, type, num7, num8, num9, num4, num5, num6, num3, out var item_getter, out var item_setter, (!privateAccessible) ? global::System.Reflection.BindingFlags.Public : (global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic));
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__gc");
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, objectTranslator.metaFunctions.GcMeta);
			global::XLua.LuaDLL.Lua.lua_rawset(L, num3);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__tostring");
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, objectTranslator.metaFunctions.ToStringMeta);
			global::XLua.LuaDLL.Lua.lua_rawset(L, num3);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num4);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num5);
			objectTranslator.PushFixCSFunction(L, item_getter);
			objectTranslator.PushAny(L, type.BaseType);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
			int num10 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			global::XLua.LuaDLL.Lua.lua_pushnil(L);
			int num11 = global::XLua.LuaDLL.Lua.gen_obj_indexer(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
			int num12 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			objectTranslator.Push(L, type);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			global::XLua.LuaDLL.Lua.lua_rawset(L, num3);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num6);
			objectTranslator.PushFixCSFunction(L, item_setter);
			objectTranslator.Push(L, type.BaseType);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
			int num13 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			global::XLua.LuaDLL.Lua.lua_pushnil(L);
			int num14 = global::XLua.LuaDLL.Lua.gen_obj_newindexer(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
			int num15 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			objectTranslator.Push(L, type);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			global::XLua.LuaDLL.Lua.lua_rawset(L, num3);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "UnderlyingSystemType");
			objectTranslator.PushAny(L, type);
			global::XLua.LuaDLL.Lua.lua_rawset(L, num7);
			if (type != null && type.IsEnum)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__CastFrom");
				objectTranslator.PushFixCSFunction(L, genEnumCastFrom(type));
				global::XLua.LuaDLL.Lua.lua_rawset(L, num7);
			}
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num8);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num7);
			objectTranslator.Push(L, type.BaseType);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
			int num16 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			int num17 = global::XLua.LuaDLL.Lua.gen_cls_indexer(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
			int num18 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			objectTranslator.Push(L, type);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			global::XLua.LuaDLL.Lua.lua_rawset(L, index);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num9);
			objectTranslator.Push(L, type.BaseType);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
			int num19 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			int num20 = global::XLua.LuaDLL.Lua.gen_cls_newindexer(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
			int num21 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			objectTranslator.Push(L, type);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			global::XLua.LuaDLL.Lua.lua_rawset(L, index);
			global::XLua.LuaDLL.lua_CSFunction lua_CSFunction2 = ((!typeof(global::System.Delegate).IsAssignableFrom(type)) ? objectTranslator.methodWrapsCache.GetConstructorWrap(type) : objectTranslator.metaFunctions.DelegateCtor);
			if (lua_CSFunction2 == null)
			{
				lua_CSFunction2 = (global::System.IntPtr LL) => global::XLua.LuaDLL.Lua.luaL_error(LL, "No constructor for " + type);
			}
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__call");
			objectTranslator.PushFixCSFunction(L, lua_CSFunction2);
			global::XLua.LuaDLL.Lua.lua_rawset(L, index);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, index);
			int num22 = global::XLua.LuaDLL.Lua.lua_setmetatable(L, num7);
			global::XLua.LuaDLL.Lua.lua_pop(L, 8);
		}

		public static void BeginObjectRegister(global::System.Type type, global::System.IntPtr L, ObjectTranslator translator, int meta_count, int method_count, int getter_count, int setter_count, int type_id = -1)
		{
			if (type == null)
			{
				if (type_id == -1)
				{
					throw new global::System.Exception("Fatal: must provide a type of type_id");
				}
				global::XLua.LuaDLL.Lua.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, type_id);
			}
			else
			{
				global::XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
				if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
				{
					global::XLua.LuaDLL.Lua.lua_pop(L, 1);
					int num = global::XLua.LuaDLL.Lua.luaL_newmetatable(L, type.FullName);
				}
			}
			global::XLua.LuaDLL.Lua.lua_pushlightuserdata(L, global::XLua.LuaDLL.Lua.xlua_tag());
			global::XLua.LuaDLL.Lua.lua_pushnumber(L, 1.0);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			if (type == null || !translator.HasCustomOp(type))
			{
				if (type != typeof(decimal))
				{
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__gc");
					global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, translator.metaFunctions.GcMeta);
					global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__tostring");
				}
				else
				{
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__tostring");
				}
			}
			else
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__tostring");
			}
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, translator.metaFunctions.ToStringMeta);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			if (method_count != 0)
			{
				global::XLua.LuaDLL.Lua.lua_createtable(L, 0, method_count);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			if (getter_count != 0)
			{
				global::XLua.LuaDLL.Lua.lua_createtable(L, 0, getter_count);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			if (setter_count != 0)
			{
				global::XLua.LuaDLL.Lua.lua_createtable(L, 0, setter_count);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
		}

		private static int abs_idx(int top, int idx)
		{
			return ((idx <= 0) ? (top + 1) : 0) + idx;
		}

		public static void EndObjectRegister(global::System.Type type, global::System.IntPtr L, ObjectTranslator translator, global::XLua.LuaDLL.lua_CSFunction csIndexer, global::XLua.LuaDLL.lua_CSFunction csNewIndexer, global::System.Type base_type, global::XLua.LuaDLL.lua_CSFunction arrayIndexer, global::XLua.LuaDLL.lua_CSFunction arrayNewIndexer)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num + -2);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num + -1);
			if (csIndexer != null)
			{
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, csIndexer);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			translator.Push(L, (!(type == null)) ? type.BaseType : base_type);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
			int num2 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			if (arrayIndexer != null)
			{
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, arrayIndexer);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			int num3 = global::XLua.LuaDLL.Lua.gen_obj_indexer(L);
			if (type != null)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
				int num4 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
				translator.Push(L, type);
				global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			}
			global::XLua.LuaDLL.Lua.lua_rawset(L, num + -3);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num);
			if (csNewIndexer != null)
			{
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, csNewIndexer);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			translator.Push(L, (!(type == null)) ? type.BaseType : base_type);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
			int num5 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			if (arrayNewIndexer != null)
			{
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, arrayNewIndexer);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			int num6 = global::XLua.LuaDLL.Lua.gen_obj_newindexer(L);
			if (type != null)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
				int num7 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
				translator.Push(L, type);
				global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
				global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			}
			global::XLua.LuaDLL.Lua.lua_rawset(L, num + -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 4);
		}

		public static void RegisterFunc(global::System.IntPtr L, int idx, string name, global::XLua.LuaDLL.lua_CSFunction func)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, name);
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, func);
			global::XLua.LuaDLL.Lua.lua_rawset(L, ((idx <= 0) ? (num + 1) : 0) + idx);
		}

		public static void RegisterLazyFunc(global::System.IntPtr L, int idx, string name, global::System.Type type, LazyMemberTypes memberType, bool isStatic)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, name);
			ObjectTranslatorPool.Instance.Find(L).PushAny(L, type);
			global::XLua.LuaDLL.Lua.xlua_pushinteger(L, (int)memberType);
			global::XLua.LuaDLL.Lua.lua_pushstring(L, name);
			global::XLua.LuaDLL.Lua.lua_pushboolean(L, isStatic);
			global::XLua.LuaDLL.lua_CSFunction lazyReflectionWrap = InternalGlobals.LazyReflectionWrap;
			global::System.Threading.Thread.MemoryBarrier();
			global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, lazyReflectionWrap, 4);
			global::XLua.LuaDLL.Lua.lua_rawset(L, ((idx <= 0) ? (num + 1) : 0) + idx);
		}

		public static void RegisterObject(global::System.IntPtr L, ObjectTranslator translator, int idx, string name, object obj)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, name);
			translator.PushAny(L, obj);
			global::XLua.LuaDLL.Lua.lua_rawset(L, ((idx <= 0) ? (num + 1) : 0) + idx);
		}

		public static void BeginClassRegister(global::System.Type type, global::System.IntPtr L, global::XLua.LuaDLL.lua_CSFunction creator, int class_field_count, int static_getter_count, int static_setter_count)
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			global::XLua.LuaDLL.Lua.lua_createtable(L, 0, class_field_count);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "UnderlyingSystemType");
			objectTranslator.PushAny(L, type);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			SetCSTable(L, type, num);
			global::XLua.LuaDLL.Lua.lua_createtable(L, 0, 3);
			int index = global::XLua.LuaDLL.Lua.lua_gettop(L);
			if (creator != null)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__call");
				global::XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, creator);
				global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			}
			if (static_getter_count != 0)
			{
				global::XLua.LuaDLL.Lua.lua_createtable(L, 0, static_getter_count);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			if (static_setter_count != 0)
			{
				global::XLua.LuaDLL.Lua.lua_createtable(L, 0, static_setter_count);
			}
			else
			{
				global::XLua.LuaDLL.Lua.lua_pushnil(L);
			}
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, index);
			global::XLua.LuaDLL.Lua.lua_setmetatable(L, num);
		}

		public static void EndClassRegister(global::System.Type type, global::System.IntPtr L, ObjectTranslator translator)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num + -1);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num + -3);
			translator.Push(L, type.BaseType);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
			int num2 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			int num3 = global::XLua.LuaDLL.Lua.gen_cls_indexer(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
			int num4 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			translator.Push(L, type);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			global::XLua.LuaDLL.Lua.lua_rawset(L, num + -2);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, num);
			translator.Push(L, type.BaseType);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
			int num5 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			int num6 = global::XLua.LuaDLL.Lua.gen_cls_newindexer(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
			int num7 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			translator.Push(L, type);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			global::XLua.LuaDLL.Lua.lua_rawset(L, num + -2);
			global::XLua.LuaDLL.Lua.lua_pop(L, 4);
		}

		private static global::System.Collections.Generic.List<string> getPathOfType(global::System.Type type)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (type.Namespace != null)
			{
				list.AddRange(type.Namespace.Split(new char[1] { '.' }));
			}
			string text = type.ToString().Substring((type.Namespace != null) ? (type.Namespace.Length + 1) : 0);
			if (type.IsNested)
			{
				list.AddRange(text.Split(new char[1] { '+' }));
			}
			else
			{
				list.Add(text);
			}
			return list;
		}

		public static void LoadCSTable(global::System.IntPtr L, global::System.Type type)
		{
			int newTop = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
			int num = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			global::System.Collections.Generic.List<string> pathOfType = getPathOfType(type);
			if (pathOfType.Count < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[num2]);
				if (global::XLua.LuaDLL.Lua.xlua_pgettable(L, -2) != 0)
				{
					break;
				}
				if (!global::XLua.LuaDLL.Lua.lua_istable(L, -1) && num2 < pathOfType.Count + -1)
				{
					global::XLua.LuaDLL.Lua.lua_settop(L, newTop);
					global::XLua.LuaDLL.Lua.lua_pushnil(L);
					return;
				}
				global::XLua.LuaDLL.Lua.lua_remove(L, -2);
				if (num2 + 1 >= pathOfType.Count)
				{
					return;
				}
				num2++;
			}
			global::XLua.LuaDLL.Lua.lua_settop(L, newTop);
			global::XLua.LuaDLL.Lua.lua_pushnil(L);
		}

		public static void SetCSTable(global::System.IntPtr L, global::System.Type type, int cls_table)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
			int num2 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			global::System.Collections.Generic.List<string> pathOfType = getPathOfType(type);
			int count = pathOfType.Count;
			int index;
			if (count + -1 < 1)
			{
				index = count + -1;
			}
			else
			{
				int num3 = 0;
				int count2;
				while (true)
				{
					global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[num3]);
					string message;
					if (global::XLua.LuaDLL.Lua.xlua_pgettable(L, -2) == 0)
					{
						if (global::XLua.LuaDLL.Lua.lua_isnil(L, -1))
						{
							global::XLua.LuaDLL.Lua.lua_pop(L, 1);
							global::XLua.LuaDLL.Lua.lua_createtable(L, 0, 0);
							global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[num3]);
							global::XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
							global::XLua.LuaDLL.Lua.lua_rawset(L, -4);
						}
						else if (!global::XLua.LuaDLL.Lua.lua_istable(L, -1))
						{
							global::XLua.LuaDLL.Lua.lua_settop(L, num);
							message = "SetCSTable for [" + type?.ToString() + "] error: ancestors is not a table!";
							throw new global::System.Exception(message);
						}
						global::XLua.LuaDLL.Lua.lua_remove(L, -2);
						count2 = pathOfType.Count;
						if (num3 + 1 >= count2 + -1)
						{
							break;
						}
						num3++;
						continue;
					}
					string text = global::XLua.LuaDLL.Lua.lua_tostring(L, -1);
					global::XLua.LuaDLL.Lua.lua_settop(L, num);
					message = "SetCSTable for [" + type?.ToString() + "] error: " + text;
					throw new global::System.Exception(message);
				}
				index = count2 + -1;
			}
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[index]);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, ((cls_table <= 0) ? (num + 1) : 0) + cls_table);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
			global::XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
			int num4 = global::XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
			ObjectTranslatorPool.Instance.Find(L).PushAny(L, type);
			global::XLua.LuaDLL.Lua.lua_pushvalue(L, ((cls_table <= 0) ? (num + 1) : 0) + cls_table);
			global::XLua.LuaDLL.Lua.lua_rawset(L, -3);
			global::XLua.LuaDLL.Lua.lua_pop(L, 1);
		}

		public static bool IsParamsMatch(global::System.Reflection.MethodInfo delegateMethod, global::System.Reflection.MethodInfo bridgeMethod)
		{
			if (!(delegateMethod == null))
			{
				if (bridgeMethod == null)
				{
					return false;
				}
				if (delegateMethod.ReturnType != bridgeMethod.ReturnType)
				{
					return false;
				}
				global::System.Reflection.ParameterInfo[] parameters = delegateMethod.GetParameters();
				global::System.Reflection.ParameterInfo[] parameters2 = bridgeMethod.GetParameters();
				int num = parameters.Length;
				if (num != parameters2.Length)
				{
					return false;
				}
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if (parameters[(nint)num2].ParameterType != parameters2[(nint)num2].ParameterType)
						{
							return false;
						}
						if (parameters[(nint)num2].IsOut != parameters2[(nint)num2].IsOut)
						{
							return false;
						}
						num = parameters.Length;
						if (num3 + 1 >= num)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
				if (num + -1 >= 0)
				{
					return parameters[num + -1].IsDefined(typeof(global::System.ParamArrayAttribute), inherit: false) == parameters2[num + -1].IsDefined(typeof(global::System.ParamArrayAttribute), inherit: false);
				}
				return true;
			}
			return false;
		}

		public static bool IsSupportedMethod(global::System.Reflection.MethodInfo method)
		{
			if (method.ContainsGenericParameters)
			{
				global::System.Reflection.ParameterInfo[] parameters = method.GetParameters();
				global::System.Type returnType = method.ReturnType;
				bool isGenericParameter = returnType.IsGenericParameter;
				bool flag2;
				if (parameters.Length >= 1)
				{
					bool flag = !isGenericParameter;
					flag2 = false;
					int num = 0;
					bool flag3 = flag;
					long num2 = 0L;
					while (true)
					{
						global::System.Type parameterType = parameters[(nint)num2].ParameterType;
						if (parameterType.IsGenericParameter)
						{
							global::System.Type[] genericParameterConstraints = parameterType.GetGenericParameterConstraints();
							int num3 = genericParameterConstraints.Length;
							if (num3 == 0)
							{
								return false;
							}
							if (num3 >= 1)
							{
								long num4 = 0L;
								int num5 = 0;
								while (true)
								{
									global::System.Type type = genericParameterConstraints[(nint)num4];
									if (type.IsClass)
									{
										if (type == typeof(global::System.ValueType))
										{
											return false;
										}
										if (num5 + 1 >= genericParameterConstraints.Length)
										{
											break;
										}
										num4++;
										num5++;
										continue;
									}
									return false;
								}
							}
							flag3 = flag3 || parameterType == returnType;
							flag2 = true;
						}
						if (num + 1 >= parameters.Length)
						{
							break;
						}
						num2 = (uint)(num + 1);
						num++;
					}
					return flag3 && flag2;
				}
				bool flag4 = !isGenericParameter;
				flag2 = false;
				return flag4 && flag2;
			}
			return true;
		}

		public static global::System.Reflection.MethodInfo MakeGenericMethodWithConstraints(global::System.Reflection.MethodInfo method)
		{
			try
			{
				global::System.Type[] genericArguments = method.GetGenericArguments();
				global::System.Type[] array = new global::System.Type[genericArguments.Length];
				if (genericArguments.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::System.Type[] genericParameterConstraints = genericArguments[(nint)num].GetGenericParameterConstraints();
						if (genericParameterConstraints.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::System.Type type = genericParameterConstraints[0];
						if (type is not null && !(type is global::System.Type))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num] = type;
						if (num2 + 1 >= genericArguments.Length)
						{
							break;
						}
						num++;
						num2++;
					}
					return method.MakeGenericMethod(array);
				}
				return method.MakeGenericMethod(array);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		private static global::System.Type getExtendedType(global::System.Reflection.MethodInfo method)
		{
			global::System.Type parameterType = method.GetParameters()[0].ParameterType;
			if (parameterType.IsGenericParameter)
			{
				global::System.Type[] genericParameterConstraints = parameterType.GetGenericParameterConstraints();
				if (genericParameterConstraints.Length != 0)
				{
					parameterType = genericParameterConstraints[0];
					if (!parameterType.IsClass)
					{
						throw new global::System.InvalidOperationException();
					}
					return parameterType;
				}
				throw new global::System.InvalidOperationException();
			}
			return parameterType;
		}

		public static bool IsStaticPInvokeCSFunction(global::XLua.LuaDLL.lua_CSFunction csFunction)
		{
			if (csFunction.Method.IsStatic)
			{
				return global::System.Attribute.IsDefined(csFunction.Method, typeof(MonoPInvokeCallbackAttribute));
			}
			return false;
		}

		public static bool IsPublic(global::System.Type type)
		{
			global::System.Type type2 = type;
			while (true)
			{
				if (type2.IsNested)
				{
					if (!type2.IsNestedPublic)
					{
						break;
					}
					type2 = type2.DeclaringType;
					continue;
				}
				if (type2.IsGenericType)
				{
					global::System.Type[] genericArguments = type2.GetGenericArguments();
					if (genericArguments.Length < 1)
					{
						return type2.IsPublic;
					}
					long num = 0L;
					while (true)
					{
						if (!IsPublic(genericArguments[(nint)num]))
						{
							return false;
						}
						if (num + 1L >= genericArguments.Length)
						{
							break;
						}
						num++;
					}
					return type2.IsPublic;
				}
				return type2.IsPublic;
			}
			return false;
		}
	}
}
