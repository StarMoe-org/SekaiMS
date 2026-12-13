using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class NPCAvatarLipSyncDataStore
	{
		private static string LIP_SYNC_DATA_ASSET_BUNDLE_NAME = "mysekai/character_settings";

		private static string LIP_SYNC_DATA_FILE_NAME = "NPCAvatarLipSyncData";

		private static NPCAvatarLipSyncDataList _LipSyncDataListCache;

		public static global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarLipSyncData> DefaultPattern => global::Cysharp.Threading.Tasks.UniTask.Create<NPCAvatarLipSyncData>(async () => GetAll().FirstOrDefault());

		public static NPCAvatarLipSyncData FindBy(string name, bool loadFromResources = false)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarLipSyncData> list = ((!loadFromResources) ? GetAll() : GetAllFromResource());
			int closeLipSyncIndex;
			int middleLipSyncIndex2;
			int openLipSyncIndex2;
			string name3;
			if (list.Any((NPCAvatarLipSyncData data) =>
			{
				string text = name;
				return data.Name == text;
			}))
			{
				NPCAvatarLipSyncData nPCAvatarLipSyncData = list.Find((NPCAvatarLipSyncData data) =>
				{
					string text = name;
					return data.Name == text;
				});
				string name2 = nPCAvatarLipSyncData.Name;
				int openLipSyncIndex = nPCAvatarLipSyncData.OpenLipSyncIndex;
				int middleLipSyncIndex = nPCAvatarLipSyncData.MiddleLipSyncIndex;
				closeLipSyncIndex = nPCAvatarLipSyncData.CloseLipSyncIndex;
				middleLipSyncIndex2 = middleLipSyncIndex;
				openLipSyncIndex2 = openLipSyncIndex;
				name3 = name2;
			}
			else
			{
				global::CP.LogUtility.LogError("指定の口パターン:" + name + "は存在しない");
				name3 = null;
				openLipSyncIndex2 = 0;
				middleLipSyncIndex2 = 0;
				closeLipSyncIndex = 0;
			}
			return new NPCAvatarLipSyncData
			{
				Name = name3,
				OpenLipSyncIndex = openLipSyncIndex2,
				MiddleLipSyncIndex = middleLipSyncIndex2,
				CloseLipSyncIndex = closeLipSyncIndex
			};
		}

		public static NPCAvatarLipSyncData FindBy(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarLipSyncData> all = GetAll();
			if (all.Count >= index && (uint)index >> 31 << 31 == 0)
			{
				return ((index < 0) ? null : all)[index];
			}
			throw new global::System.ArgumentException("口のプリセット範囲外エラー" + (int)index);
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarLipSyncData> GetAll()
		{
			if (_LipSyncDataListCache == null)
			{
				TryCache();
			}
			return _LipSyncDataListCache.LipSyncDataList;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarLipSyncData> GetAllFromResource()
		{
			if (_LipSyncDataListCache == null)
			{
				_LipSyncDataListCache = global::UnityEngine.Resources.Load<NPCAvatarLipSyncDataList>("OnDemand/mysekai/character_settings/NPCAvatarLipSyncData");
			}
			return _LipSyncDataListCache.LipSyncDataList;
		}

		private static void TryCache()
		{
			_LipSyncDataListCache = global::Sekai.AssetBundleUtility.LoadAsset<NPCAvatarLipSyncDataList>(LIP_SYNC_DATA_ASSET_BUNDLE_NAME, LIP_SYNC_DATA_FILE_NAME, disposeAssetBundle: true);
			if (_LipSyncDataListCache == null)
			{
				_LipSyncDataListCache = global::UnityEngine.ScriptableObject.CreateInstance<NPCAvatarLipSyncDataList>();
			}
		}
	}
}
