using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class NPCAvatarDefaultFacialDataStore
	{
		private static string ASSET_BUNDLE_NAME = "mysekai/character_settings";

		private static string DATA_FILE_NAME = "NPCAvatarDefaultFacialData";

		private static NPCAvatarDefaultFacialDataList _cache;

		public static NPCAvatarDefaultFacialData FindBy(int characterUnitId, bool loadFromResources = false)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarDefaultFacialData> list = ((!loadFromResources) ? GetAll() : GetAllFromResource());
			string mouthPatternName;
			string eyePatternName2;
			int characterUnitId3;
			if (list.Any((NPCAvatarDefaultFacialData data) =>
			{
				int num = characterUnitId;
				return data.CharacterUnitId == num;
			}))
			{
				NPCAvatarDefaultFacialData nPCAvatarDefaultFacialData = list.Find((NPCAvatarDefaultFacialData data) =>
				{
					int num = characterUnitId;
					return data.CharacterUnitId == num;
				});
				int characterUnitId2 = nPCAvatarDefaultFacialData.CharacterUnitId;
				string eyePatternName = nPCAvatarDefaultFacialData.EyePatternName;
				mouthPatternName = nPCAvatarDefaultFacialData.MouthPatternName;
				eyePatternName2 = eyePatternName;
				characterUnitId3 = characterUnitId2;
			}
			else
			{
				global::CP.LogUtility.LogError($"指定のデフォルト表情パターン character:{characterUnitId}は存在しない");
				characterUnitId3 = 0;
				eyePatternName2 = null;
				mouthPatternName = null;
			}
			return new NPCAvatarDefaultFacialData
			{
				CharacterUnitId = characterUnitId3,
				EyePatternName = eyePatternName2,
				MouthPatternName = mouthPatternName
			};
		}

		public static NPCAvatarDefaultFacialData FindBy(int characterUnitId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarDefaultFacialData> all = GetAll();
			int characterUnitId2;
			string mouthPatternName;
			string eyePatternName;
			if (all != null)
			{
				int count = all.Count;
				int num = characterUnitId;
				if (count < num)
				{
					characterUnitId2 = characterUnitId;
					mouthPatternName = "smile01";
					eyePatternName = "normal";
				}
				else if ((uint)num >> 31 << 31 != 0)
				{
					characterUnitId2 = characterUnitId;
					mouthPatternName = "smile01";
					eyePatternName = "normal";
				}
				else
				{
					NPCAvatarDefaultFacialData nPCAvatarDefaultFacialData = all.FirstOrDefault((NPCAvatarDefaultFacialData data) =>
					{
						int num2 = characterUnitId;
						return data.CharacterUnitId == num2;
					});
					int characterUnitId3 = nPCAvatarDefaultFacialData.CharacterUnitId;
					string eyePatternName2 = nPCAvatarDefaultFacialData.EyePatternName;
					mouthPatternName = nPCAvatarDefaultFacialData.MouthPatternName;
					eyePatternName = eyePatternName2;
					characterUnitId2 = characterUnitId3;
				}
			}
			else
			{
				characterUnitId2 = characterUnitId;
				mouthPatternName = "smile01";
				eyePatternName = "normal";
			}
			return new NPCAvatarDefaultFacialData
			{
				CharacterUnitId = characterUnitId2,
				EyePatternName = eyePatternName,
				MouthPatternName = mouthPatternName
			};
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarDefaultFacialData> GetAll()
		{
			if (_cache == null)
			{
				TryCache();
			}
			return _cache.NPCAvatarDefaultFacialData;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarDefaultFacialData> GetAllFromResource()
		{
			if (_cache == null)
			{
				_cache = global::UnityEngine.Resources.Load<NPCAvatarDefaultFacialDataList>("OnDemand/mysekai/character_settings/NPCAvatarDefaultFacialData");
			}
			return _cache.NPCAvatarDefaultFacialData;
		}

		private static void TryCache()
		{
			_cache = global::Sekai.AssetBundleUtility.LoadAsset<NPCAvatarDefaultFacialDataList>(ASSET_BUNDLE_NAME, DATA_FILE_NAME, disposeAssetBundle: true);
			if (_cache == null)
			{
				_cache = global::UnityEngine.ScriptableObject.CreateInstance<NPCAvatarDefaultFacialDataList>();
			}
		}
	}
}
