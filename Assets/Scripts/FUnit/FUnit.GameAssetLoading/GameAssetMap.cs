using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.GameAssetLoading
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/GameAssetMap")]
	public class GameAssetMap : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class AssetRecord
		{
			public string key;

			public UnityEngine.Object asset;

			public AssetRecord(string key, UnityEngine.Object asset)
			{
				this.key = key;
				this.asset = asset;
			}

			public static global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> BuildMap(global::System.Collections.Generic.IList<global::FUnit.GameAssetLoading.GameAssetMap.AssetRecord> records)
			{
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> dictionary = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object>(global::System.StringComparer.OrdinalIgnoreCase);
				if (records != null)
				{
					foreach (AssetRecord record in records)
					{
						dictionary[record.key] = record.asset;
					}
					return dictionary;
				}
				return dictionary;
			}
		}

		[global::UnityEngine.SerializeField]
		private AssetRecord[] records;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> assetMap;

		public AssetRecord[] Records => records;

		public UnityEngine.Object FindAsset(string key)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> dictionary = assetMap;
			if (dictionary == null)
			{
				assetMap = AssetRecord.BuildMap(records);
				dictionary = assetMap;
			}
			UnityEngine.Object value;
			return (!dictionary.TryGetValue(key, out value)) ? null : value;
		}

		public void SetRecords(global::System.Collections.Generic.IList<global::FUnit.GameAssetLoading.GameAssetMap.AssetRecord> newRecords)
		{
			records = ((newRecords == null) ? global::System.Array.Empty<AssetRecord>() : new global::System.Collections.Generic.List<global::FUnit.GameAssetLoading.GameAssetMap.AssetRecord>(newRecords).ToArray());
			assetMap = AssetRecord.BuildMap(records);
		}

		private void OnEnable()
		{
			AssetRecord[] array = records;
			if (array == null)
			{
				records = global::System.Array.Empty<AssetRecord>();
				array = records;
			}
			assetMap = AssetRecord.BuildMap(array);
		}
	}
}
