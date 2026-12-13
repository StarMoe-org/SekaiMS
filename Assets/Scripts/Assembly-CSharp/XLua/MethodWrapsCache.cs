using System;
using System.Collections.Generic;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua
{
	public class MethodWrapsCache
	{
		private ObjectTranslator translator;

		private ObjectCheckers objCheckers;

		private ObjectCasters objCasters;

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.LuaDLL.lua_CSFunction> constructorCache = new global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.LuaDLL.lua_CSFunction>();

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction>> methodsCache = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction>>();

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.LuaDLL.lua_CSFunction> delegateCache = new global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.LuaDLL.lua_CSFunction>();

		public MethodWrapsCache(ObjectTranslator translator, ObjectCheckers objCheckers, ObjectCasters objCasters)
		{
			this.translator = translator;
			this.objCheckers = objCheckers;
			this.objCasters = objCasters;
		}

		public global::XLua.LuaDLL.lua_CSFunction GetConstructorWrap(global::System.Type type)
		{
			if (constructorCache.ContainsKey(type))
			{
				return constructorCache[type];
			}
			global::System.Reflection.ConstructorInfo[] constructors = type.GetConstructors();
			bool isAbstract = type.IsAbstract;
			global::XLua.LuaDLL.lua_CSFunction ctor;
			global::System.Collections.Generic.Dictionary<global::System.Type, global::XLua.LuaDLL.lua_CSFunction> dictionary;
			global::System.Type key;
			global::XLua.LuaDLL.lua_CSFunction value;
			if (constructors != null && !isAbstract && constructors.Length != 0)
			{
				ctor = _GenMethodWrap(type, ".ctor", constructors, forceCheck: true).Call;
				if (type.IsValueType)
				{
					if (constructors.Length < 1)
					{
						goto IL_02a1;
					}
					long num = 0L;
					int num2 = 0;
					while (constructors[(nint)num].GetParameters().Length != 0)
					{
						if (num2 + 1 >= constructors.Length)
						{
							goto IL_02a1;
						}
						num++;
						num2++;
					}
					dictionary = constructorCache;
					key = type;
					value = ctor;
				}
				else
				{
					dictionary = constructorCache;
					value = ctor;
					key = type;
				}
			}
			else
			{
				if (!type.IsValueType)
				{
					return null;
				}
				dictionary = constructorCache;
				key = type;
				value = (global::System.IntPtr L) =>
				{
					MethodWrapsCache methodWrapsCache = this;
					global::System.Type type2 = type;
					methodWrapsCache.translator.PushAny(L, global::System.Activator.CreateInstance(type2));
					return 1;
				};
			}
			dictionary[key] = value;
			return constructorCache[type];
			IL_02a1:
			dictionary = constructorCache;
			key = type;
			value = (global::System.IntPtr L) =>
			{
				if (global::XLua.LuaDLL.Lua.lua_gettop(L) == 1)
				{
					MethodWrapsCache methodWrapsCache = this;
					global::System.Type type2 = type;
					methodWrapsCache.translator.PushAny(L, global::System.Activator.CreateInstance(type2));
					return 1;
				}
				return ctor(L);
			};
			dictionary[key] = value;
			return constructorCache[type];
		}

		public global::XLua.LuaDLL.lua_CSFunction GetMethodWrap(global::System.Type type, string methodName)
		{
			if (!methodsCache.ContainsKey(type))
			{
				methodsCache[type] = new global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction>();
			}
			global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction> dictionary = methodsCache[type];
			if (!dictionary.ContainsKey(methodName))
			{
				global::System.Reflection.MemberInfo[] member = type.GetMember(methodName, global::System.Reflection.BindingFlags.IgnoreCase | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public);
				if (member == null)
				{
					return null;
				}
				if (member.Length == 0)
				{
					return null;
				}
				if (member[0].MemberType != global::System.Reflection.MemberTypes.Method)
				{
					return null;
				}
				dictionary[methodName] = _GenMethodWrap(type, methodName, member).Call;
			}
			return dictionary[methodName];
		}

		public global::XLua.LuaDLL.lua_CSFunction GetMethodWrapInCache(global::System.Type type, string methodName)
		{
			if (!methodsCache.ContainsKey(type))
			{
				methodsCache[type] = new global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction>();
			}
			global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction> dictionary = methodsCache[type];
			if (dictionary.ContainsKey(methodName))
			{
				return dictionary[methodName];
			}
			return null;
		}

		public global::XLua.LuaDLL.lua_CSFunction GetDelegateWrap(global::System.Type type)
		{
			if (typeof(global::System.Delegate).IsAssignableFrom(type))
			{
				if (!delegateCache.ContainsKey(type))
				{
					delegateCache[type] = _GenMethodWrap(type, type.ToString(), new global::System.Reflection.MethodBase[1] { type.GetMethod("Invoke") }).Call;
				}
				return delegateCache[type];
			}
			return null;
		}

		public global::XLua.LuaDLL.lua_CSFunction GetEventWrap(global::System.Type type, string eventName)
		{
			if (!methodsCache.ContainsKey(type))
			{
				methodsCache[type] = new global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction>();
			}
			global::System.Collections.Generic.Dictionary<string, global::XLua.LuaDLL.lua_CSFunction> dictionary = methodsCache[type];
			if (dictionary.ContainsKey(eventName))
			{
				return dictionary[eventName];
			}
			global::System.Reflection.EventInfo eventInfo = type.GetEvent(eventName, global::System.Reflection.BindingFlags.DeclaredOnly | global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
			string message;
			if (!(eventInfo == null))
			{
				global::System.Reflection.EventInfo eventInfo2 = eventInfo;
				int start_idx = 0;
				global::System.Reflection.MethodInfo add = eventInfo2.GetAddMethod(nonPublic: true);
				global::System.Reflection.MethodInfo remove = eventInfo.GetRemoveMethod(nonPublic: true);
				if (!(add == null) || !(remove == null))
				{
					bool is_static;
					if (!(is_static = ((!(add != null)) ? remove : add).IsStatic))
					{
						start_idx = 1;
					}
					dictionary[eventName] = (global::System.IntPtr L) =>
					{
						object obj;
						string message2;
						if (is_static)
						{
							obj = null;
						}
						else
						{
							obj = translator.GetObject(L, 1, type);
							if (obj == null)
							{
								message2 = "invalid #1, needed:" + type;
								return global::XLua.LuaDLL.Lua.luaL_error(L, message2);
							}
						}
						try
						{
							MethodWrapsCache methodWrapsCache = this;
							global::System.Reflection.EventInfo eventInfo3 = eventInfo;
							object obj2 = methodWrapsCache.translator.CreateDelegateBridge(L, eventInfo3.EventHandlerType, start_idx + 2);
							int num = start_idx;
							if (obj2 == null)
							{
								return global::XLua.LuaDLL.Lua.luaL_error(L, "invalid #" + (num + 2) + ", needed:" + eventInfo.EventHandlerType);
							}
							string text = global::XLua.LuaDLL.Lua.lua_tostring(L, num + 1);
							if (text == "+")
							{
								if (add == null)
								{
									return global::XLua.LuaDLL.Lua.luaL_error(L, "no add for event " + eventName);
								}
								global::System.Reflection.MethodInfo methodInfo = add;
								object[] array = new object[1];
								if (!(obj2 is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[0] = obj2;
								object obj4 = methodInfo.Invoke(obj, array);
							}
							else
							{
								if (!(text == "-"))
								{
									return global::XLua.LuaDLL.Lua.luaL_error(L, "invalid #" + (start_idx + 1) + ", needed: '+' or '-'" + eventInfo.EventHandlerType);
								}
								if (remove == null)
								{
									return global::XLua.LuaDLL.Lua.luaL_error(L, "no remove for event " + eventName);
								}
								global::System.Reflection.MethodInfo methodInfo2 = remove;
								object[] array2 = new object[1];
								if (!(obj2 is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array2[0] = obj2;
								object obj6 = methodInfo2.Invoke(obj, array2);
							}
						}
						catch (global::System.Exception ex)
						{
							message2 = "c# exception:" + ex.ToString() + ",stack:" + ex.StackTrace;
							return global::XLua.LuaDLL.Lua.luaL_error(L, message2);
						}
						return 0;
					};
					return dictionary[eventName];
				}
				message = type.Name + "'s " + eventName + " has either add nor remove";
			}
			else
			{
				message = type.Name + " has no event named: " + eventName;
			}
			throw new global::System.Exception(message);
		}

		public MethodWrap _GenMethodWrap(global::System.Type type, string methodName, global::System.Collections.Generic.IEnumerable<global::System.Reflection.MemberInfo> methodBases, bool forceCheck = false)
		{
			global::System.Collections.Generic.List<global::XLua.OverloadMethodWrap> list = new global::System.Collections.Generic.List<global::XLua.OverloadMethodWrap>();
			foreach (global::System.Reflection.MemberInfo methodBasis in methodBases)
			{
				global::System.Reflection.MethodBase methodBase = ((methodBasis is null || !(methodBasis is global::System.Reflection.MethodBase)) ? null : (methodBasis as global::System.Reflection.MethodBase));
				if (!(methodBase == null) && !methodBase.IsGenericMethodDefinition)
				{
					OverloadMethodWrap overloadMethodWrap = new OverloadMethodWrap(translator, type, methodBase);
					overloadMethodWrap.Init(objCheckers, objCasters);
					list.Add(overloadMethodWrap);
				}
			}
			return new MethodWrap(methodName, list, forceCheck);
		}

		private static bool tryMakeGenericMethod(ref global::System.Reflection.MethodBase method)
		{
			global::System.Reflection.MethodBase methodBase = method;
			if (methodBase is null)
			{
				return false;
			}
			if (methodBase is global::System.Reflection.MethodInfo)
			{
				try
				{
					if (Utils.IsSupportedMethod(methodBase as global::System.Reflection.MethodInfo))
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
						}
						method = ((global::System.Reflection.MethodInfo)method).MakeGenericMethod(array);
						return true;
					}
				}
				catch (global::System.Exception)
				{
				}
			}
			return false;
		}
	}
}
