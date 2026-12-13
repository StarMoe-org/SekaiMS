using System.Collections.Generic;
using Beebyte.Obfuscator;
using MessagePack;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiCharacterPositionCacheData
	{
		private static MysekaiCharacterPositionCacheData cache;

		[global::MessagePack.KeyAttribute("CharacterPositionData")]
		public global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Vector3> CharacterPositionData { get; set; }

		public static MysekaiCharacterPositionCacheData LoadFromStorage()
		{
			MysekaiCharacterPositionCacheData mysekaiCharacterPositionCacheData = cache;
			if (mysekaiCharacterPositionCacheData == null)
			{
				MysekaiCharacterPositionCacheData mysekaiCharacterPositionCacheData2 = global::Sekai.PersistentDataUtility.Load<MysekaiCharacterPositionCacheData>();
				if (mysekaiCharacterPositionCacheData2 == null)
				{
					return null;
				}
				cache = mysekaiCharacterPositionCacheData2;
				mysekaiCharacterPositionCacheData = cache;
			}
			return mysekaiCharacterPositionCacheData;
		}

		public static void DeleteCache()
		{
			cache = null;
		}

		public static void SaveToStorage(MysekaiCharacterPositionCacheData data)
		{
			bool flag = global::Sekai.PersistentDataUtility.Save(data);
			cache = null;
		}
	}
}
