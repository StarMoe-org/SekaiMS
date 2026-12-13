using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureRecordJacketBuilder : CustomFixtureBuilderBase
	{
		private string jacketFileName;

		private int resourceID;

		public CustomFixtureRecordJacketBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, string jacketFileName, int resourceID)
			: base(fixtureController, customFixture)
		{
			this.jacketFileName = jacketFileName;
			this.resourceID = resourceID;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			string attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName(masterCustomFixture.ornamentAssetBundleName);
			global::UnityEngine.GameObject gameObject = await InstantiateAttachModel(fixtureController, attachModelBundleName, masterCustomFixture.ornamentAssetBundleName + ".prefab", global::UnityEngine.Vector3.zero, token);
			global::UnityEngine.Transform wallRotateTransform = GetWallRotateTransform(gameObject);
			fixtureController.HidePreviewObject();
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetMusicJacketThumbnailName());
			global::UnityEngine.MeshRenderer componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
			global::UnityEngine.Material[] materials = componentInChildren.materials;
			ReplaceTexture(materials, "main", assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(jacketFileName));
			componentInChildren.materials = materials;
			fixtureController.AddUseAssetBundle(attachModelBundleName);
			fixtureController.AddUseAssetBundle(assetBundleLoader.BundleName);
			((FixtureView)fixtureController.CollisionObject).SetupCustomFixture(gameObject, wallRotateTransform);
			fixtureController.SetupCustomFixtureResourceId(resourceID);
		}
	}
}
