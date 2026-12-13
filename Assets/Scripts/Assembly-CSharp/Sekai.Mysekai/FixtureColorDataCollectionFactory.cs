using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CP;
using Sekai.ApiData;
using Sekai.Scripts.Mysekai.Fixture.Constants;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class FixtureColorDataCollectionFactory
	{
		public static FixtureColorDataCollection CreateByPath(string path)
		{
			return null;
		}

		public static FixtureColorDataCollection CreateByResourceName([global::System.Diagnostics.CodeAnalysis.AllowNullAttribute] global::Sekai.ApiData.MasterMysekaiFixture fixtureMaster, string resourceName, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
		{
			global::Sekai.AssetManager instance;
			string bundleName;
			if (!MysekaiFixtureUtility.IsWallAppearance(fixtureMaster.id))
			{
				if (MysekaiFixtureUtility.IsFloorAppearance(fixtureMaster.id))
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
					bundleName = global::Sekai.AssetBundleNames.GetMyRoomSkinAssetBundleName(resourceName);
				}
				else
				{
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
					bundleName = "mysekai/fixture/" + resourceName;
				}
			}
			else
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
				bundleName = global::Sekai.AssetBundleNames.GetMyRoomSkinAssetBundleName(resourceName);
			}
			global::Sekai.AssetBundleLoader assetBundleLoader = instance.LoadAssetBundle(bundleName);
			FixtureColorDataCollection result = CreateByResourceName(fixtureMaster, assetBundleLoader, resourceName, term);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetBundleLoader.BundleName);
			return result;
		}

		public static FixtureColorDataCollection CreateByResourceName([global::System.Diagnostics.CodeAnalysis.AllowNullAttribute] global::Sekai.ApiData.MasterMysekaiFixture fixtureMaster, global::Sekai.AssetBundleLoader fixtureLoader, string resourceName, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
		{
			return new FixtureColorDataCollection(GetMasterMysekaiFixtureToColors(fixtureMaster, fixtureLoader, "tex_" + resourceName.Substring("mdl_".Length), term).ToArray());
		}

		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureColorData> GetMasterMysekaiFixtureToColors(global::Sekai.ApiData.MasterMysekaiFixture fixtureMaster, global::Sekai.AssetBundleLoader fixtureLoader, string baseTextureName, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureColorData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureColorData>();
			if (fixtureMaster != null)
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint mysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprint(global::Sekai.MysekaiCraftType.mysekai_fixture, fixtureMaster.id);
				global::UnityEngine.Texture2D texture2D = MysekaiFixtureUtility.LoadTexture(fixtureLoader, baseTextureName, 1);
				global::System.Collections.Generic.Dictionary<global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType, global::System.Collections.Generic.List<global::UnityEngine.Texture2D>> additionalTexturesDict = MysekaiFixtureUtility.LoadAdditionalTextures(fixtureLoader, baseTextureName, 1);
				if (texture2D == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"テクスチャがnullです : fixtureId={fixtureMaster.id} textureId={1}");
				}
				bool flag = string.IsNullOrEmpty(fixtureMaster.colorCode);
				if (mysekaiBlueprint != null)
				{
					list.Add(new FixtureColorData(isSetDisableCover: MysekaiUserDataUtility.IsCreateCountLimit(mysekaiBlueprint, 1, term), texture: texture2D, additionalTexturesDict: additionalTexturesDict, colorCode: fixtureMaster.colorCode, colorTextureId: 1));
				}
				foreach (global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor anotherColor in fixtureMaster.AnotherColors)
				{
					global::UnityEngine.Texture2D texture2D2 = MysekaiFixtureUtility.LoadTexture(fixtureLoader, baseTextureName, anotherColor.textureId);
					if (texture2D2 == null)
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"カラバリのテクスチャがないです : fixtureId={fixtureMaster.id} textureId={anotherColor.textureId}");
					}
					bool flag2 = string.IsNullOrEmpty(anotherColor.colorCode);
					if (mysekaiBlueprint != null)
					{
						list.Add(new FixtureColorData(additionalTexturesDict: MysekaiFixtureUtility.LoadAdditionalTextures(fixtureLoader, baseTextureName, anotherColor.textureId), isSetDisableCover: MysekaiUserDataUtility.IsCreateCountLimit(mysekaiBlueprint, anotherColor.textureId, term), texture: texture2D2, colorCode: anotherColor.colorCode, colorTextureId: anotherColor.textureId));
					}
				}
			}
			return list;
		}
	}
}
