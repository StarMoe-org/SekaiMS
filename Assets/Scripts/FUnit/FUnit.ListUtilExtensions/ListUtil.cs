using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.ListUtilExtensions
{
	public static class ListUtil
	{
		public static T[] CopyToArray<T>(this global::System.Collections.Generic.IList<T> source)
		{
			if (source != null)
			{
				if (source.Count == 0)
				{
					return global::System.Array.Empty<T>();
				}
				int count = source.Count;
				T[] array = new T[count];
				if (count < 1)
				{
					return array;
				}
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = source[num];
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return global::System.Array.Empty<T>();
		}

		public static T[] ConvertToArray<T>(this global::System.Collections.Generic.IList<T> source)
		{
			if (source is T[] result)
			{
				return result;
			}
			return source.CopyToArray();
		}

		public static global::System.Collections.Generic.List<T> ConvertToList<T>(this global::System.Collections.Generic.IList<T> source)
		{
			if (source != null)
			{
				bool flag = source is global::System.Collections.Generic.List<T>;
				if (flag && flag)
				{
					return source as global::System.Collections.Generic.List<T>;
				}
			}
			if (source != null)
			{
				return new global::System.Collections.Generic.List<T>(source);
			}
			return new global::System.Collections.Generic.List<T>();
		}

		public static UnityEngine.Object[] CopyToObjectArray<T>(this global::System.Collections.Generic.IList<T> source) where T : UnityEngine.Object
		{
			if (source != null)
			{
				if (source.Count == 0)
				{
					return global::System.Array.Empty<UnityEngine.Object>();
				}
				int count = source.Count;
				global::System.Collections.Generic.List<global::UnityEngine.Object> list = new global::System.Collections.Generic.List<global::UnityEngine.Object>(count);
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						T val = source[num];
						if (val != null)
						{
							list.Add(val);
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
					return list.ToArray();
				}
				return list.ToArray();
			}
			return global::System.Array.Empty<UnityEngine.Object>();
		}
	}
}
