using System;
using System.Collections;

namespace Sekai.Mysekai
{
	public static class MysekaiObjectShaderKeyword
	{
		private static string[] _objectShaderUsageKeywords;

		public static string[] ObjectShaderUsageKeywords
		{
			get
			{
				string[] objectShaderUsageKeywords = _objectShaderUsageKeywords;
				if (objectShaderUsageKeywords == null)
				{
					global::System.Array values = global::System.Enum.GetValues(typeof(ObjectShaderUsage));
					_objectShaderUsageKeywords = new string[values.Length];
					{
						global::System.Collections.IEnumerator enumerator = values.GetEnumerator();
						try
						{
							long num = 0L;
							int num2 = 0;
							while (enumerator.MoveNext())
							{
								object current = enumerator.Current;
								if (current == null)
								{
									throw new global::System.NullReferenceException();
								}
								ObjectShaderUsage usage = (ObjectShaderUsage)current;
								_objectShaderUsageKeywords[(nint)num] = CreateKeyword(usage);
								num = (uint)(num2 + 1);
								num2++;
							}
						}
						finally
						{
							global::System.IDisposable disposable = enumerator as global::System.IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
					objectShaderUsageKeywords = _objectShaderUsageKeywords;
				}
				return objectShaderUsageKeywords;
			}
		}

		private static string CreateKeyword(ObjectShaderUsage usage)
		{
			return "_USAGE_" + usage.ToString().ToUpper();
		}

		public static string GetUsageKeyword(ObjectShaderUsage usage)
		{
			return ObjectShaderUsageKeywords[(int)usage];
		}
	}
}
