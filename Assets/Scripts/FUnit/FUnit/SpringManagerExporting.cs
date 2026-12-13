using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace FUnit
{
	public static class SpringManagerExporting
	{
		public static string BuildSpringManagerSetupString(SpringManager springManager)
		{
			if (springManager == null)
			{
				return "";
			}
			CSVBuilder cSVBuilder = new CSVBuilder();
			cSVBuilder.AppendLine();
			cSVBuilder.AppendLine("[SpringManager]");
			global::System.Type[] validPrimitiveTypes = new global::System.Type[3]
			{
				typeof(int),
				typeof(float),
				typeof(bool)
			};
			global::System.Reflection.FieldInfo[] fields = typeof(SpringManager).GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
			foreach (global::System.Reflection.FieldInfo item in fields.Where((global::System.Reflection.FieldInfo member) => validPrimitiveTypes.Contains(member.FieldType)))
			{
				cSVBuilder.Append(item.Name);
				cSVBuilder.AppendLine(item.GetValue(springManager).ToString());
			}
			foreach (global::System.Reflection.FieldInfo item2 in fields.Where((global::System.Reflection.FieldInfo member) => member.FieldType == typeof(global::UnityEngine.Vector3)))
			{
				cSVBuilder.Append(item2.Name);
				object value = item2.GetValue(springManager);
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				cSVBuilder.Append((global::UnityEngine.Vector3)value);
				cSVBuilder.AppendLine();
			}
			foreach (global::System.Reflection.FieldInfo item3 in fields.Where((global::System.Reflection.FieldInfo member) => member.FieldType == typeof(global::UnityEngine.Transform)))
			{
				cSVBuilder.Append(item3.Name);
				object value2 = item3.GetValue(springManager);
				if (value2 != null)
				{
					bool flag = value2 is global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.Transform transform = value2 as global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::UnityEngine.Transform transform2 = value2 as global::UnityEngine.Transform;
				cSVBuilder.Append((!(transform2 != null)) ? "" : transform2.name);
				cSVBuilder.AppendLine();
			}
			return cSVBuilder.ToString();
		}
	}
}
