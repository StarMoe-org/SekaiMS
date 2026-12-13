using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureHonorBuilder : CustomFixtureBuilderBase
	{
		private int honorMasterId;

		private int honorLevel;

		private int missionProgress;

		private int honorBackgroundId;

		private int honorWordId;

		public CustomFixtureHonorBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, int honorMasterId, int honorLevel, int missionProgress, int honorBackgroundId = 0, int honorWordId = 0)
			: base(fixtureController, customFixture)
		{
			this.honorMasterId = honorMasterId;
			this.honorLevel = honorLevel;
			this.missionProgress = missionProgress;
			this.honorBackgroundId = honorBackgroundId;
			this.honorWordId = honorWordId;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			string attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName(masterCustomFixture.ornamentAssetBundleName);
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			global::Sekai.MysekaiCustomFixtureType mysekaiCustomFixtureType = masterMysekaiCustomFixture.MysekaiCustomFixtureType;
			string ornamentAssetBundleName = masterMysekaiCustomFixture.ornamentAssetBundleName;
			FixtureController fixtureController = base.fixtureController;
			string assetBundleName = attachModelBundleName;
			global::UnityEngine.GameObject gameObject;
			global::UnityEngine.Transform rotateTransform;
			if (mysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.title_panel)
			{
				gameObject = await InstantiateAttachModel(fixtureController, assetBundleName, ornamentAssetBundleName + ".prefab", global::UnityEngine.Vector3.zero, default);
				rotateTransform = GetWallRotateTransform(gameObject);
			}
			else
			{
				string fileName = ornamentAssetBundleName + ".prefab";
				int y = masterCustomFixture.GridSize.y;
				float y2 = MysekaiConstants.TILE_SIZE.y;
				gameObject = await InstantiateAttachModel(fixtureController, assetBundleName, fileName, new global::UnityEngine.Vector3
				{
					y = y2 * (float)(y + -1)
				}, default);
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (gameObject is not null)
				{
					rotateTransform = gameObject.transform;
				}
				else
				{
					gameObject = null;
					rotateTransform = null;
				}
			}
			base.fixtureController.HidePreviewObject();
			global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(honorMasterId);
			if (masterHonor == null)
			{
				return;
			}
			global::UnityEngine.RenderTexture renderTexture = global::Sekai.HonorRenderStudio.CreateToSetupToStartCapture(masterHonor, honorLevel, missionProgress, new global::Sekai.HonorCustomize(honorBackgroundId, honorWordId));
			global::UnityEngine.MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.MeshRenderer>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.MeshRenderer meshRenderer = componentsInChildren[(nint)num];
					global::UnityEngine.Material[] materials = meshRenderer.materials;
					this.ReplaceTexture(materials, "main", (global::UnityEngine.Texture)renderTexture);
					meshRenderer.materials = materials;
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			base.fixtureController.AddUseAssetBundle(attachModelBundleName);
			base.fixtureController.AddUseRenderTexture(renderTexture);
			base.fixtureController.SetupCustomFixtureView(gameObject, rotateTransform);
			base.fixtureController.SetupCustomFixtureResourceId(honorMasterId);
			base.fixtureController.SetupCustomFixtureHonorCustomize(honorBackgroundId, honorWordId);
		}
	}
}
