using System;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.CustomProfile;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureKeyholderBuilder : CustomFixtureBuilderBase
	{
		private int resourceId;

		private int _attachFixtureAngle;

		public CustomFixtureKeyholderBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
			: base(fixtureController, customFixture)
		{
			this.resourceId = resourceId;
			_attachFixtureAngle = attachFixtureAngle;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			string attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName(masterCustomFixture.ornamentAssetBundleName);
			float rawStackHeight = base.fixtureController.RawStackHeight;
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			global::Sekai.MysekaiCustomFixtureType mysekaiCustomFixtureType = masterMysekaiCustomFixture.MysekaiCustomFixtureType;
			string ornamentAssetBundleName = masterMysekaiCustomFixture.ornamentAssetBundleName;
			FixtureController fixtureController = base.fixtureController;
			string assetBundleName = attachModelBundleName;
			global::UnityEngine.GameObject gameObject;
			global::UnityEngine.Transform rotateTransform;
			if (mysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.collection_board)
			{
				gameObject = await InstantiateAttachModel(fixtureController, assetBundleName, ornamentAssetBundleName + ".prefab", global::UnityEngine.Vector3.zero, default);
				rotateTransform = GetWallRotateTransform(gameObject);
			}
			else
			{
				gameObject = await InstantiateAttachModel(fixtureController, assetBundleName, ornamentAssetBundleName + ".prefab", new global::UnityEngine.Vector3
				{
					y = rawStackHeight
				}, default);
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				rotateTransform = gameObject?.transform;
				base.fixtureController.ShowPreviewObject();
			}
			global::Sekai.CustomProfile.MasterResource masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[global::Sekai.CustomProfile.ResourceType.collection].Where((global::Sekai.CustomProfile.MasterResource item) => item.id == resourceId).FirstOrDefault();
			if (masterResource != null)
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(masterResource.resourceLoadVal);
				global::UnityEngine.MeshRenderer componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
				global::UnityEngine.Material[] materials = componentInChildren.materials;
				this.ReplaceTexture(materials, "main", (global::UnityEngine.Texture)assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(masterResource.fileName));
				componentInChildren.materials = materials;
				base.fixtureController.AddUseAssetBundle(attachModelBundleName);
				base.fixtureController.AddUseAssetBundle(assetBundleLoader.BundleName);
				base.fixtureController.SetupCustomFixtureView(gameObject, rotateTransform);
				base.fixtureController.RotateCustomFixtureAttach(_attachFixtureAngle);
				base.fixtureController.SetupCustomFixtureResourceId(resourceId);
			}
		}
	}
}
