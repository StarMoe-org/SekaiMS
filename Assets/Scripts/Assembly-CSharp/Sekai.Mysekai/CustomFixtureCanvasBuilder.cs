using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureCanvasBuilder : CustomFixtureBuilderBase
	{
		private int resourceId;

		private bool isTraining;

		public CustomFixtureCanvasBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, int resourceId, bool isTraining)
			: base(fixtureController, customFixture)
		{
			this.resourceId = resourceId;
			this.isTraining = isTraining;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(resourceId);
			if (masterCard != null)
			{
				global::UnityEngine.MeshRenderer componentInChildren = fixtureController.ViewObject.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
				global::UnityEngine.Material[] materials = componentInChildren.materials;
				global::Sekai.AssetBundleLoader assetBundleLoader;
				global::UnityEngine.Texture2D texture;
				switch (MysekaiFixtureUtility.GetCanvasTextureType(masterCustomFixture.ornamentAssetBundleName))
				{
				case CanvasSizeType.L:
					assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetMemberSmallName(masterCard.assetbundleName));
					texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(isTraining ? "card_after_training" : "card_normal");
					break;
				default:
					texture = null;
					assetBundleLoader = null;
					break;
				case CanvasSizeType.M:
					assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetMemberCutOutName(masterCard.assetbundleName));
					texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(isTraining ? "after_training" : "normal");
					break;
				case CanvasSizeType.S:
					assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetCharacterThumbnailName());
					texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetCardAssetBundleName(masterCard.assetbundleName, isTraining));
					break;
				}
				ReplaceTexture(materials, "main", texture);
				componentInChildren.materials = materials;
				fixtureController.AddUseAssetBundle(assetBundleLoader.BundleName);
				fixtureController.SetupCustomFixtureResourceId(resourceId);
				fixtureController.SetupCanvasData(resourceId, isTraining);
			}
		}
	}
}
