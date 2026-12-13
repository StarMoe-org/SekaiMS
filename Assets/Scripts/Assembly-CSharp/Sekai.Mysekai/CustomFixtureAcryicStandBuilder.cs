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
	public class CustomFixtureAcryicStandBuilder : CustomFixtureBuilderBase
	{
		private int resourceId;

		private int _attachFixtureAngle;

		public CustomFixtureAcryicStandBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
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
			global::UnityEngine.GameObject attachModelObj;
			global::UnityEngine.Transform rotateTransform;
			if (mysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.collection_board)
			{
				attachModelObj = await InstantiateAttachModel(fixtureController, assetBundleName, ornamentAssetBundleName + ".prefab", global::UnityEngine.Vector3.zero, default);
				rotateTransform = GetWallRotateTransform(attachModelObj);
			}
			else
			{
				attachModelObj = await InstantiateAttachModel(fixtureController, assetBundleName, ornamentAssetBundleName + ".prefab", new global::UnityEngine.Vector3
				{
					y = rawStackHeight + 0.005f
				}, default);
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				rotateTransform = attachModelObj?.transform;
				base.fixtureController.ShowPreviewObject();
			}
			global::Sekai.CustomProfile.MasterResource master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[global::Sekai.CustomProfile.ResourceType.collection].Where((global::Sekai.CustomProfile.MasterResource item) => item.id == resourceId).FirstOrDefault();
			if (master == null)
			{
				return;
			}
			global::UnityEngine.MeshRenderer meshRenderer = attachModelObj.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
			global::Sekai.AssetBundleLoader assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync(global::Sekai.AssetBundleNames.GetMysekaiAcrylicStandTextureAttachName(master.fileName), token);
			global::UnityEngine.Texture mainTexture = assetBundleLoader.LoadResource<global::UnityEngine.Texture>(master.fileName);
			global::UnityEngine.Texture value = assetBundleLoader.LoadResource<global::UnityEngine.Texture>(master.fileName + "_parallax");
			global::UnityEngine.Material[] materials = meshRenderer.materials;
			if (materials.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Material material = materials[(nint)num];
					if (material.name.Contains("_parallax"))
					{
						material.mainTexture = mainTexture;
						material.SetTexture("_ParallaxHeightMap", value);
					}
					if (num2 + 1 >= materials.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			meshRenderer.materials = materials;
			base.fixtureController.AddUseAssetBundle(attachModelBundleName);
			base.fixtureController.AddUseAssetBundle(assetBundleLoader.BundleName);
			base.fixtureController.SetupCustomFixtureView(attachModelObj, rotateTransform);
			base.fixtureController.RotateCustomFixtureAttach(_attachFixtureAngle);
			base.fixtureController.SetupCustomFixtureResourceId(resourceId);
		}
	}
}
