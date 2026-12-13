using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class NPCAvatarEyeDataStore
	{
		private static string EYE_DATA_ASSET_BUNDLE_NAME = "mysekai/character_settings";

		private static string EYE_DATA_FILE_NAME = "NPCAvatarEyeData";

		private static NPCAvatarEyeDataList _eyeDataListCache;

		public static global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarEyeData> DefaultPattern => global::Cysharp.Threading.Tasks.UniTask.Create<NPCAvatarEyeData>(async () => GetAll().FirstOrDefault());

		public static NPCAvatarEyeData FindBy(string name, bool loadFromResources = false)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarEyeData> list = ((!loadFromResources) ? GetAll() : GetAllFromResource());
			int textureIndex;
			bool blinkEnabled2;
			int closeEyeIndex2;
			int openEyeIndex2;
			string patternName2;
			if (!(name == string.Empty))
			{
				if (list.Any((NPCAvatarEyeData data) =>
				{
					string text = name;
					return data.PatternName == text;
				}))
				{
					NPCAvatarEyeData nPCAvatarEyeData = list.Find((NPCAvatarEyeData data) =>
					{
						string text = name;
						return data.PatternName == text;
					});
					string patternName = nPCAvatarEyeData.PatternName;
					int openEyeIndex = nPCAvatarEyeData.OpenEyeIndex;
					int closeEyeIndex = nPCAvatarEyeData.CloseEyeIndex;
					bool blinkEnabled = nPCAvatarEyeData.BlinkEnabled;
					textureIndex = nPCAvatarEyeData.TextureIndex;
					blinkEnabled2 = blinkEnabled;
					closeEyeIndex2 = closeEyeIndex;
					openEyeIndex2 = openEyeIndex;
					patternName2 = patternName;
				}
				else
				{
					global::CP.LogUtility.LogError("指定の目パターン:" + name + "は存在しない");
					patternName2 = null;
					openEyeIndex2 = 0;
					closeEyeIndex2 = 0;
					blinkEnabled2 = false;
					textureIndex = 0;
				}
			}
			else
			{
				patternName2 = null;
				openEyeIndex2 = 0;
				closeEyeIndex2 = 0;
				blinkEnabled2 = false;
				textureIndex = 0;
			}
			return new NPCAvatarEyeData
			{
				PatternName = patternName2,
				OpenEyeIndex = openEyeIndex2,
				CloseEyeIndex = closeEyeIndex2,
				BlinkEnabled = blinkEnabled2,
				TextureIndex = textureIndex
			};
		}

		public static NPCAvatarEyeData FindBy(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarEyeData> all = GetAll();
			if (all.Count >= index && (uint)index >> 31 << 31 == 0)
			{
				return ((index < 0) ? null : all)[index];
			}
			throw new global::System.ArgumentException("目のプリセット範囲外エラー" + (int)index);
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarEyeData> GetAll()
		{
			if (_eyeDataListCache == null)
			{
				TryCache();
			}
			return _eyeDataListCache.EyeDataList;
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarEyeData> GetAllFromResource()
		{
			if (_eyeDataListCache == null)
			{
				_eyeDataListCache = global::UnityEngine.Resources.Load<NPCAvatarEyeDataList>("OnDemand/mysekai/character_settings/NPCAvatarEyeData");
			}
			return _eyeDataListCache.EyeDataList;
		}

		private static void TryCache()
		{
			_eyeDataListCache = global::Sekai.AssetBundleUtility.LoadAsset<NPCAvatarEyeDataList>(EYE_DATA_ASSET_BUNDLE_NAME, EYE_DATA_FILE_NAME, disposeAssetBundle: true);
			if (_eyeDataListCache == null)
			{
				_eyeDataListCache = global::UnityEngine.ScriptableObject.CreateInstance<NPCAvatarEyeDataList>();
			}
		}
	}
}
