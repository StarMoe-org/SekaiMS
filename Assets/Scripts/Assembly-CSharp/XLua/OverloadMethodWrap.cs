using System;
using System.Collections.Generic;
using System.Reflection;
using XLua.LuaDLL;

namespace XLua
{
	public class OverloadMethodWrap
	{
		private ObjectTranslator translator;

		private global::System.Type targetType;

		private global::System.Reflection.MethodBase method;

		private ObjectCheck[] checkArray;

		private ObjectCast[] castArray;

		private int[] inPosArray;

		private int[] outPosArray;

		private bool[] isOptionalArray;

		private object[] defaultValueArray;

		private bool isVoid = true;

		private int luaStackPosStart = 1;

		private bool targetNeeded;

		private object[] args;

		private int[] refPos;

		private global::System.Type paramsType;

		public bool HasDefalutValue { get; private set; }

		public OverloadMethodWrap(ObjectTranslator translator, global::System.Type targetType, global::System.Reflection.MethodBase method)
		{
			this.translator = translator;
			this.targetType = targetType;
			this.method = method;
			HasDefalutValue = false;
		}

		public void Init(ObjectCheckers objCheckers, ObjectCasters objCasters)
		{
			if ((typeof(global::System.Delegate) != targetType && typeof(global::System.Delegate).IsAssignableFrom(targetType)) || !method.IsStatic || method.IsConstructor)
			{
				global::System.Reflection.MethodBase methodBase = method;
				luaStackPosStart = 2;
				if (!methodBase.IsConstructor)
				{
					targetNeeded = true;
				}
			}
			global::System.Reflection.ParameterInfo[] parameters = method.GetParameters();
			refPos = new int[parameters.Length];
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::XLua.ObjectCheck> list3 = new global::System.Collections.Generic.List<global::XLua.ObjectCheck>();
			global::System.Collections.Generic.List<global::XLua.ObjectCast> list4 = new global::System.Collections.Generic.List<global::XLua.ObjectCast>();
			global::System.Collections.Generic.List<bool> list5 = new global::System.Collections.Generic.List<bool>();
			global::System.Collections.Generic.List<object> list6 = new global::System.Collections.Generic.List<object>();
			if (parameters.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					refPos[(nint)num] = -1;
					if (!parameters[(nint)num].IsIn && parameters[(nint)num].IsOut)
					{
						list2.Add(num2);
					}
					else
					{
						if (parameters[(nint)num].ParameterType.IsByRef)
						{
							global::System.Type elementType = parameters[(nint)num].ParameterType.GetElementType();
							if (CopyByValue.IsStruct(elementType) && elementType != typeof(decimal))
							{
								refPos[(nint)num] = list.Count;
							}
							list2.Add(num2);
						}
						list.Add(num2);
						global::System.Type type = ((!parameters[(nint)num].IsDefined(typeof(global::System.ParamArrayAttribute), inherit: false) && (parameters[(nint)num].ParameterType.IsArray || !parameters[(nint)num].ParameterType.IsByRef)) ? parameters[(nint)num].ParameterType : parameters[(nint)num].ParameterType.GetElementType());
						list3.Add(objCheckers.GetChecker(type));
						list4.Add(objCasters.GetCaster(type));
						list5.Add(parameters[(nint)num].IsOptional);
						object obj = parameters[(nint)num].DefaultValue;
						if (parameters[(nint)num].IsOptional)
						{
							if (obj == null)
							{
								obj = null;
							}
							else if (obj.GetType() != parameters[(nint)num].ParameterType)
							{
								bool flag = obj.GetType() == typeof(global::System.Reflection.Missing);
								global::System.Type parameterType = parameters[(nint)num].ParameterType;
								obj = ((!flag) ? global::System.Convert.ChangeType(obj, parameterType) : ((!parameterType.IsValueType) ? global::System.Reflection.Missing.Value : global::System.Activator.CreateInstance(parameters[(nint)num].ParameterType)));
							}
							HasDefalutValue = true;
						}
						list6.Add((!parameters[(nint)num].IsOptional) ? null : obj);
					}
					if (num2 + 1 >= parameters.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			checkArray = list3.ToArray();
			castArray = list4.ToArray();
			inPosArray = list.ToArray();
			outPosArray = list2.ToArray();
			isOptionalArray = list5.ToArray();
			defaultValueArray = list6.ToArray();
			int num3 = parameters.Length;
			if (num3 != 0)
			{
				if (num3 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (parameters[num3 + -1].IsDefined(typeof(global::System.ParamArrayAttribute), inherit: false))
				{
					int num4 = parameters.Length;
					if (num4 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					paramsType = parameters[num4 + -1].ParameterType.GetElementType();
				}
			}
			args = new object[parameters.Length];
			global::System.Reflection.MethodBase methodBase2 = method;
			if (methodBase2 is not null)
			{
				if (methodBase2 is global::System.Reflection.MethodInfo)
				{
					isVoid = (methodBase2 as global::System.Reflection.MethodInfo).ReturnType == typeof(void);
				}
				else if (methodBase2 is global::System.Reflection.ConstructorInfo)
				{
					global::System.Reflection.ConstructorInfo constructorInfo = methodBase2 as global::System.Reflection.ConstructorInfo;
					isVoid = false;
				}
			}
		}

		public bool Check(global::System.IntPtr L)
		{
			int num = global::XLua.LuaDLL.Lua.lua_gettop(L);
			ObjectCheck[] array = checkArray;
			int num2 = luaStackPosStart;
			long num3 = 0L;
			int num4 = -32;
			while (true)
			{
				int num5 = array.Length;
				if (num3 >= num5 || (num3 == (uint)(num5 + -1) && paramsType != null))
				{
					break;
				}
				if (num2 > num)
				{
					bool[] array2 = isOptionalArray;
					if ((uint)num3 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!array2[(nint)(num4 + 32L)])
					{
						return false;
					}
				}
				else
				{
					if (!checkArray[(nint)num3](L, num2))
					{
						return false;
					}
					num2++;
				}
				array = checkArray;
				num3++;
				num4++;
			}
			if (paramsType != null)
			{
				if (num2 < num + 1)
				{
					ObjectCheck[] array3 = checkArray;
					int num6 = array3.Length;
					if (num6 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					return array3[num6 + -1](L, num2);
				}
				return true;
			}
			return num2 == num + 1;
		}

		public int Call(global::System.IntPtr L)
		{
			int num9;
			int num10;
			global::System.Exception ex2;
			int result;
			try
			{
				int num = luaStackPosStart;
				global::System.Reflection.MethodBase methodBase = method;
				object obj;
				int num2;
				ObjectCast[] array;
				int num3;
				long num4;
				if (num < 2)
				{
					obj = null;
					num2 = global::XLua.LuaDLL.Lua.lua_gettop(L);
					array = castArray;
					num3 = luaStackPosStart;
					num4 = 0L;
				}
				else
				{
					obj = translator.FastGetCSObj(L, 1);
					if (obj == null)
					{
						obj = null;
						num2 = global::XLua.LuaDLL.Lua.lua_gettop(L);
						array = castArray;
						num3 = luaStackPosStart;
						num4 = 0L;
					}
					else if (!(obj is global::System.Delegate))
					{
						num2 = global::XLua.LuaDLL.Lua.lua_gettop(L);
						array = castArray;
						num3 = luaStackPosStart;
						num4 = 0L;
					}
					else
					{
						global::System.Delegate obj2 = obj as global::System.Delegate;
						methodBase = obj2.Method;
						obj = obj2;
						num2 = global::XLua.LuaDLL.Lua.lua_gettop(L);
						array = castArray;
						num3 = luaStackPosStart;
						num4 = 0L;
					}
				}
				while (num4 < array.Length)
				{
					global::System.Type type = paramsType;
					if (num3 > num2)
					{
						if (type != null && num4 == (uint)(castArray.Length + -1))
						{
							int[] array2 = inPosArray;
							object[] array3 = args;
							int num5 = array2[(nint)num4];
							global::System.Array array4 = global::System.Array.CreateInstance(paramsType, 0);
							if (array3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (array4 != null)
							{
								object obj3 = array4;
								if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							array3[num5] = array4;
						}
						else
						{
							int[] array5 = inPosArray;
							if ((uint)num4 >= (uint)array5.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							object[] array6 = defaultValueArray;
							if ((uint)num4 >= (uint)array6.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							object[] array7 = args;
							if (array7 == null)
							{
								throw new global::System.NullReferenceException();
							}
							object obj4 = array6[(nint)num4];
							int num6 = array5[(nint)num4];
							if (obj4 != null && ((!array7.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array7[num6] = obj4;
						}
					}
					else
					{
						if (type != null && num4 == (uint)(castArray.Length + -1))
						{
							int[] array8 = inPosArray;
							if ((uint)num4 >= (uint)array8.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							ObjectTranslator objectTranslator = translator;
							if (objectTranslator == null)
							{
								throw new global::System.NullReferenceException();
							}
							object[] array9 = args;
							int num7 = array8[(nint)num4];
							global::System.Array array10 = objectTranslator.GetParams(L, num3, paramsType);
							if (array9 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (array10 != null)
							{
								object obj5 = array10;
								if (((!array9.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							array9[num7] = array10;
						}
						else
						{
							int[] array11 = inPosArray;
							if ((uint)num4 >= (uint)array11.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							ObjectCast objectCast = castArray[(nint)num4];
							if (objectCast == null)
							{
								throw new global::System.NullReferenceException();
							}
							object[] array12 = args;
							int num8 = array11[(nint)num4];
							object obj6 = objectCast(L, num3, null);
							if (array12 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (obj6 != null && ((!array12.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array12[num8] = obj6;
						}
						num3++;
					}
					array = castArray;
					num4++;
				}
				object o;
				if (methodBase.IsConstructor)
				{
					o = ((global::System.Reflection.ConstructorInfo)method).Invoke(args);
				}
				else
				{
					global::System.Reflection.MethodBase methodBase2 = method;
					bool flag = targetNeeded;
					o = methodBase2.Invoke(flag ? obj : null, args);
				}
				if (targetNeeded && targetType.IsValueType)
				{
					translator.Update(L, 1, obj);
				}
				if (isVoid)
				{
					num9 = 0;
				}
				else
				{
					translator.PushAny(L, o);
					num9 = 1;
				}
				int[] array13 = outPosArray;
				num10 = 0;
				long num11 = 0L;
				while (true)
				{
					int num12 = array13.Length;
					if (num10 >= num12)
					{
						break;
					}
					if ((uint)num10 >= (uint)num12)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int[] array14 = refPos;
					if (array14 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num13 = array13[(nint)num11];
					int num14 = array14[num13];
					ObjectTranslator objectTranslator2 = translator;
					if (num14 != -1)
					{
						object[] array15 = args;
						int num15 = array15.Length;
						objectTranslator2.Update(L, luaStackPosStart + num14, array15[num13]);
						array13 = outPosArray;
						objectTranslator2 = translator;
					}
					if ((uint)num10 >= (uint)array13.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					object[] array16 = args;
					if (array16 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num16 = array13[(nint)num11];
					int num17 = array16.Length;
					objectTranslator2.PushAny(L, array16[num16]);
					array13 = outPosArray;
					num11 = (uint)(num10 + 1);
					num10++;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				result = 0;
				goto IL_0be8;
			}
			ex2 = null;
			result = num9 + num10;
			IL_0be8:
			object[] array17 = args;
			for (long num18 = 0L; num18 < array17.Length; num18++)
			{
				array17[(nint)num18] = null;
				array17 = args;
			}
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
		}
	}
}
