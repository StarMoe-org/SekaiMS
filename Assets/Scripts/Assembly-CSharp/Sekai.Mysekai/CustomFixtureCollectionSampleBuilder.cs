using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureCollectionSampleBuilder : CustomFixtureBuilderBase
	{
		public CustomFixtureCollectionSampleBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture)
			: base(fixtureController, customFixture)
		{
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			_ = string.Empty;
			float rawStackHeight = fixtureController.RawStackHeight;
			string attachModelBundleName;
			global::UnityEngine.GameObject gameObject;
			global::UnityEngine.Transform rotateTransform;
			switch (masterCustomFixture.MysekaiCustomFixtureType)
			{
			case global::Sekai.MysekaiCustomFixtureType.collection_stand:
				attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName("mdl_viewer_custom_stand");
				gameObject = await InstantiateAttachModel(fixtureController, attachModelBundleName, "mdl_viewer_custom_stand" + ".prefab", new global::UnityEngine.Vector3
				{
					y = rawStackHeight
				}, default);
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				rotateTransform = gameObject?.transform;
				fixtureController.ShowPreviewObject();
				break;
			default:
				attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName("mdl_viewer_custom_board");
				gameObject = await InstantiateAttachModel(fixtureController, attachModelBundleName, "mdl_viewer_custom_board" + ".prefab", global::UnityEngine.Vector3.zero, default);
				rotateTransform = GetWallRotateTransform(gameObject);
				fixtureController.ShowPreviewObject();
				break;
			case global::Sekai.MysekaiCustomFixtureType.collection_stage:
				attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName("mdl_viewer_custom_stage");
				gameObject = await InstantiateAttachModel(fixtureController, attachModelBundleName, "mdl_viewer_custom_stage" + ".prefab", new global::UnityEngine.Vector3
				{
					y = rawStackHeight
				}, default);
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				rotateTransform = gameObject?.transform;
				fixtureController.ShowPreviewObject();
				break;
			}
			MysekaiMaterialUtility.SetupSampleCustomFixtureAttach(gameObject, masterCustomFixture.MysekaiCustomFixtureType);
			fixtureController.AddUseAssetBundle(attachModelBundleName);
			fixtureController.SetupCustomFixtureView(gameObject, rotateTransform);
			fixtureController.SetupCustomFixtureResourceId(0);
		}
	}
}
