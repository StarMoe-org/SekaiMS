using System;
using System.Collections.Generic;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	public static class StaticUserMysekaiCharacterTalkWithReadHistory
	{
		public static global::Sekai.Mysekai.MysekaiTalkData ToMysekaiTalkData(this UserMysekaiCharacterTalkWithReadHistory data)
		{
			return new global::Sekai.Mysekai.MysekaiTalkData(data);
		}

		public static global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.MysekaiTalkData> ToMysekaiTalkData(this global::System.Collections.Generic.ICollection<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> data)
		{
			global::Sekai.Mysekai.MysekaiTalkData[] array = new global::Sekai.Mysekai.MysekaiTalkData[data.Count];
			using global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> enumerator = data.GetEnumerator();
			long num = 0L;
			int num2 = 0;
			while (enumerator.MoveNext())
			{
				global::Sekai.Mysekai.MysekaiTalkData mysekaiTalkData = enumerator.Current.ToMysekaiTalkData();
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (mysekaiTalkData != null && !(mysekaiTalkData is global::Sekai.Mysekai.MysekaiTalkData))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[(nint)num] = mysekaiTalkData;
				num = (uint)(num2 + 1);
				num2++;
			}
			return array;
		}
	}
}
