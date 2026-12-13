using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.CustomProfile;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureTapestryBuilder : CustomFixtureBuilderBase
	{
		private int resourceId;

		private int _attachFixtureAngle;

		public CustomFixtureTapestryBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
			: base(fixtureController, customFixture)
		{
			this.resourceId = resourceId;
			_attachFixtureAngle = attachFixtureAngle;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			string attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName(masterCustomFixture.ornamentAssetBundleName);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			global::UnityEngine.GameObject gameObject;
			global::UnityEngine.Transform rotateTransform;
			if (masterMysekaiCustomFixture.MysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.collection_board)
			{
				gameObject = await InstantiateAttachModel(fixtureController, attachModelBundleName, masterMysekaiCustomFixture.ornamentAssetBundleName + ".prefab", global::UnityEngine.Vector3.zero, token);
				rotateTransform = GetWallRotateTransform(gameObject);
			}
			else
			{
				gameObject = null;
				rotateTransform = null;
			}
			global::Sekai.CustomProfile.MasterResource masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[global::Sekai.CustomProfile.ResourceType.collection].Where((global::Sekai.CustomProfile.MasterResource item) => item.id == resourceId).FirstOrDefault();
			if (masterResource != null)
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(masterResource.resourceLoadVal);
				global::UnityEngine.MeshRenderer componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
				global::UnityEngine.Material[] materials = componentInChildren.materials;
				ReplaceTexture(materials, "main", assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(masterResource.fileName));
				componentInChildren.materials = materials;
				fixtureController.AddUseAssetBundle(attachModelBundleName);
				fixtureController.AddUseAssetBundle(assetBundleLoader.BundleName);
				((FixtureView)fixtureController.CollisionObject).SetupCustomFixture(gameObject, rotateTransform);
				fixtureController.RotateCustomFixtureAttach(_attachFixtureAngle);
				fixtureController.SetupCustomFixtureResourceId(resourceId);
			}
		}
	}
}
