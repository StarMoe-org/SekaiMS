using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureRecordJacketSampleBuilder : CustomFixtureBuilderBase
	{
		public CustomFixtureRecordJacketSampleBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture)
			: base(fixtureController, customFixture)
		{
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			string attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName("mdl_viewer_viewer_record1_board");
			global::UnityEngine.GameObject attachObject = await InstantiateAttachModel(fixtureController, attachModelBundleName, "mdl_viewer_viewer_record1_board" + ".prefab", global::UnityEngine.Vector3.zero, token);
			global::UnityEngine.Transform wallRotateTransform = GetWallRotateTransform(attachObject);
			fixtureController.HidePreviewObject();
			fixtureController.AddUseAssetBundle(attachModelBundleName);
			((FixtureView)fixtureController.CollisionObject).SetupCustomFixture(attachObject, wallRotateTransform);
		}
	}
}
