using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class MysekaiLocalCacheData
	{
		private static MysekaiLocalCacheData cache;

		[global::MessagePack.KeyAttribute("toolUseHistory")]
		public global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int> ToolUseHistory { get; set; }

		public MysekaiLocalCacheData()
		{
			ToolUseHistory = new global::System.Collections.Generic.Dictionary<global::Sekai.MysekaiToolType, int>();
		}

		public static MysekaiLocalCacheData LocalFromStorage()
		{
			MysekaiLocalCacheData mysekaiLocalCacheData = cache;
			if (mysekaiLocalCacheData == null)
			{
				MysekaiLocalCacheData mysekaiLocalCacheData2 = global::Sekai.PersistentDataUtility.Load<MysekaiLocalCacheData>();
				if (mysekaiLocalCacheData2 == null)
				{
					mysekaiLocalCacheData2 = new MysekaiLocalCacheData();
				}
				cache = mysekaiLocalCacheData2;
				mysekaiLocalCacheData = cache;
			}
			return mysekaiLocalCacheData;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage()
		{
			bool flag = global::Sekai.PersistentDataUtility.Save(cache);
			cache = null;
		}
	}
}
