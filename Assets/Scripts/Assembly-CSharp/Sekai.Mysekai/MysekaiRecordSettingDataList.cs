using System.Collections.Generic;
using MessagePack;

namespace Sekai.Mysekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MysekaiRecordSettingDataList
	{
		private static MysekaiRecordSettingDataList _cache;

		[global::MessagePack.KeyAttribute("RecordSettings")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiRecordSettingData> RecordSettings { get; set; }

		public static MysekaiRecordSettingDataList GetOrCreateSettingDataList()
		{
			MysekaiRecordSettingDataList cache = _cache;
			if (cache == null)
			{
				MysekaiRecordSettingDataList mysekaiRecordSettingDataList = global::Sekai.PersistentDataUtility.Load<MysekaiRecordSettingDataList>();
				if (mysekaiRecordSettingDataList == null)
				{
					mysekaiRecordSettingDataList = new MysekaiRecordSettingDataList();
					mysekaiRecordSettingDataList.RecordSettings = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Mysekai.MysekaiRecordSettingData>();
				}
				_cache = mysekaiRecordSettingDataList;
				cache = _cache;
			}
			return cache;
		}

		public MysekaiRecordSettingData GetOrCreateSettingData(int recordId)
		{
			if (!RecordSettings.ContainsKey(recordId))
			{
				MysekaiRecordSettingData value = new MysekaiRecordSettingData();
				RecordSettings.Add(recordId, value);
			}
			return RecordSettings[recordId];
		}

		public void UpdateSettingData(int recordId, MysekaiRecordSettingData data)
		{
			RecordSettings[recordId] = data;
		}

		public void SaveToStorage()
		{
			global::Sekai.PersistentDataUtility.Save(_cache);
		}

		public static void DeleteCache()
		{
			_cache = null;
		}
	}
}
