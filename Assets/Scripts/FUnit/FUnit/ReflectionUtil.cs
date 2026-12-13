using System;
using System.Reflection;
using UnityEngine;

namespace FUnit
{
	public static class ReflectionUtil
	{
		public static global::System.Reflection.MethodInfo FindStaticMethod(string typeName, string methodName)
		{
			global::System.Reflection.Assembly[] assemblies = global::System.AppDomain.CurrentDomain.GetAssemblies();
			global::System.Reflection.MethodInfo methodInfo;
			if (assemblies.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Type[] types = assemblies[(nint)num].GetTypes();
					if (!(types.Length < 1))
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							global::System.Type type = types[(nint)num3];
							if (type.FullName == typeName)
							{
								methodInfo = type.GetMethod(methodName, global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public);
								if (methodInfo != null)
								{
									break;
								}
							}
							if (num4 + 1 >= types.Length)
							{
								goto IL_018c;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
						break;
					}
					IL_018c:
					if (num2 + 1 < assemblies.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					methodInfo = null;
					break;
				}
			}
			else
			{
				methodInfo = null;
			}
			return methodInfo;
		}

		public static bool CallStaticMethod(string typeName, string methodName, params object[] parameters)
		{
			global::System.Reflection.MethodInfo methodInfo = FindStaticMethod(typeName, methodName);
			bool flag = methodInfo == null;
			if (flag)
			{
				global::UnityEngine.Debug.LogError("Method not found: " + typeName + " " + methodName);
			}
			else
			{
				object obj = methodInfo.Invoke(null, parameters);
			}
			return !flag;
		}

		public static bool CallStaticMethod(out object result, string typeName, string methodName, params object[] parameters)
		{
			global::System.Reflection.MethodInfo methodInfo = FindStaticMethod(typeName, methodName);
			bool flag = methodInfo == null;
			if (flag)
			{
				global::UnityEngine.Debug.LogError("Method not found: " + typeName + " " + methodName);
				result = null;
			}
			else
			{
				result = methodInfo.Invoke(null, parameters);
			}
			return !flag;
		}
	}
}
