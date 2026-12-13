using System.Collections.Generic;
using CP;

namespace Sekai.Mysekai
{
	public static class MysekaiSingletonDictionary
	{
		public static global::System.Collections.Generic.List<global::CP.ISingletonMonoBehaviour> Dictionary { get; } = new global::System.Collections.Generic.List<global::CP.ISingletonMonoBehaviour>();

		public static void Clear()
		{
			global::System.Collections.Generic.List<global::CP.ISingletonMonoBehaviour> list = Dictionary;
			int count = list.Count;
			list.Clear();
		}
	}
}
