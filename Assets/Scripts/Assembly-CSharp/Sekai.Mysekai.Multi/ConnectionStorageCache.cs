using Beebyte.Obfuscator;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ConnectionStorageCache
	{
		[global::MessagePack.IgnoreMemberAttribute]
		private static ConnectionStorageCache cache;

		[global::MessagePack.KeyAttribute("RoomName")]
		public string RoomName { get; set; }

		[global::MessagePack.KeyAttribute("AccessTime")]
		public long AccessTime { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public static bool Exists => global::Sekai.TemporaryCacheDataUtility.Exists<ConnectionStorageCache>();

		public ConnectionStorageCache()
		{
			RoomName = string.Empty;
		}

		public static ConnectionStorageCache LoadFromStorage()
		{
			ConnectionStorageCache connectionStorageCache = cache;
			if (connectionStorageCache == null)
			{
				ConnectionStorageCache connectionStorageCache2 = global::Sekai.TemporaryCacheDataUtility.Load<ConnectionStorageCache>();
				if (connectionStorageCache2 == null)
				{
					connectionStorageCache2 = new ConnectionStorageCache();
				}
				cache = connectionStorageCache2;
				connectionStorageCache = cache;
			}
			return connectionStorageCache;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(ConnectionStorageCache data)
		{
			bool flag = global::Sekai.TemporaryCacheDataUtility.Save(data);
			cache = null;
		}

		public static void Delete()
		{
			bool flag = global::Sekai.TemporaryCacheDataUtility.Delete<ConnectionStorageCache>();
			cache = null;
		}
	}
}
