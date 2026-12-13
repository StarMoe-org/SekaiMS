using System;
using System.Linq;

namespace XLua
{
	internal static class TypeExtensions
	{
		public static bool IsValueType(this global::System.Type type)
		{
			return type.IsValueType;
		}

		public static bool IsEnum(this global::System.Type type)
		{
			return type.IsEnum;
		}

		public static bool IsPrimitive(this global::System.Type type)
		{
			return type.IsPrimitive;
		}

		public static bool IsAbstract(this global::System.Type type)
		{
			return type.IsAbstract;
		}

		public static bool IsSealed(this global::System.Type type)
		{
			return type.IsSealed;
		}

		public static bool IsInterface(this global::System.Type type)
		{
			return type.IsInterface;
		}

		public static bool IsClass(this global::System.Type type)
		{
			return type.IsClass;
		}

		public static global::System.Type BaseType(this global::System.Type type)
		{
			return type.BaseType;
		}

		public static bool IsGenericType(this global::System.Type type)
		{
			return type.IsGenericType;
		}

		public static bool IsGenericTypeDefinition(this global::System.Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		public static bool IsNestedPublic(this global::System.Type type)
		{
			return type.IsNestedPublic;
		}

		public static bool IsPublic(this global::System.Type type)
		{
			return type.IsPublic;
		}

		public static string GetFriendlyName(this global::System.Type type)
		{
			if (type == typeof(int))
			{
				return "int";
			}
			if (type == typeof(short))
			{
				return "short";
			}
			if (type == typeof(byte))
			{
				return "byte";
			}
			if (type == typeof(bool))
			{
				return "bool";
			}
			if (type == typeof(long))
			{
				return "long";
			}
			if (type == typeof(float))
			{
				return "float";
			}
			if (type == typeof(double))
			{
				return "double";
			}
			if (type == typeof(decimal))
			{
				return "decimal";
			}
			if (type == typeof(string))
			{
				return "string";
			}
			bool isGenericType = type.IsGenericType;
			string fullName = type.FullName;
			if (!isGenericType)
			{
				return fullName;
			}
			return fullName.Split('`')[0] + "<" + string.Join(", ", (from x in type.GetGenericArguments()
				select x.GetFriendlyName()).ToArray()) + ">";
		}
	}
}
