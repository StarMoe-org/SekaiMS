using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureHonorSampleBuilder : CustomFixtureBuilderBase
	{
		public CustomFixtureHonorSampleBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture)
			: base(fixtureController, customFixture)
		{
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			_ = string.Empty;
			string attachModelBundleName;
			global::UnityEngine.GameObject gameObject;
			global::UnityEngine.Transform rotateTransform;
			if (masterCustomFixture.MysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.title_panel)
			{
				attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName("mdl_viewer_title1_board");
				gameObject = await InstantiateAttachModel(base.fixtureController, attachModelBundleName, "mdl_viewer_title1_board" + ".prefab", global::UnityEngine.Vector3.zero, default);
				rotateTransform = GetWallRotateTransform(gameObject);
				base.fixtureController.HidePreviewObject();
			}
			else
			{
				attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName("mdl_viewer_title1_stand");
				FixtureController fixtureController = base.fixtureController;
				string assetBundleName = attachModelBundleName;
				string fileName = "mdl_viewer_title1_stand" + ".prefab";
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
			base.fixtureController.AddUseAssetBundle(attachModelBundleName);
			base.fixtureController.SetupCustomFixtureView(gameObject, rotateTransform);
			base.fixtureController.SetupCustomFixtureResourceId(0);
		}
	}
}
