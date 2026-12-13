using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixturePhotoSampleBuilder : CustomFixtureBuilderBase
	{
		public CustomFixturePhotoSampleBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture)
			: base(fixtureController, customFixture)
		{
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			string attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName("mdl_viewer_photo_stand1small");
			global::UnityEngine.GameObject attachObject = await InstantiateAttachModel(fixtureController, attachModelBundleName, "mdl_viewer_photo_stand1small" + ".prefab", global::UnityEngine.Vector3.zero, default);
			global::UnityEngine.Transform wallRotateTransform = GetWallRotateTransform(attachObject);
			fixtureController.HidePreviewObject();
			fixtureController.AddUseAssetBundle(attachModelBundleName);
			fixtureController.SetupCustomFixtureView(attachObject, wallRotateTransform);
		}
	}
}
