using System;
using System.Collections.Generic;
using UnityEngine;

namespace XLua
{
	public static class SysGenConfig
	{
		[GCOptimize(OptimizeFlag.Default)]
		private static global::System.Collections.Generic.List<global::System.Type> GCOptimize
		{
			get
			{
				global::System.Collections.Generic.List<global::System.Type> list = new global::System.Collections.Generic.List<global::System.Type>();
				list.Add(typeof(global::UnityEngine.Vector2));
				list.Add(typeof(global::UnityEngine.Vector3));
				list.Add(typeof(global::UnityEngine.Vector4));
				list.Add(typeof(global::UnityEngine.Color));
				list.Add(typeof(global::UnityEngine.Quaternion));
				list.Add(typeof(global::UnityEngine.Ray));
				list.Add(typeof(global::UnityEngine.Bounds));
				list.Add(typeof(global::UnityEngine.Ray2D));
				return list;
			}
		}

		[AdditionalProperties]
		private static global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<string>> AdditionalProperties
		{
			get
			{
				global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<string>> dictionary = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.List<string>>();
				global::System.Type typeFromHandle = typeof(global::UnityEngine.Ray);
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				list.Add("origin");
				list.Add("direction");
				dictionary.Add(typeFromHandle, list);
				global::System.Type typeFromHandle2 = typeof(global::UnityEngine.Ray2D);
				global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
				list2.Add("origin");
				list2.Add("direction");
				dictionary.Add(typeFromHandle2, list2);
				global::System.Type typeFromHandle3 = typeof(global::UnityEngine.Bounds);
				global::System.Collections.Generic.List<string> list3 = new global::System.Collections.Generic.List<string>();
				list3.Add("center");
				list3.Add("extents");
				dictionary.Add(typeFromHandle3, list3);
				return dictionary;
			}
		}
	}
}
