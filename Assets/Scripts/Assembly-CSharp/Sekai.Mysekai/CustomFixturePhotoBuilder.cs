using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixturePhotoBuilder : CustomFixtureBuilderBase
	{
		private readonly int _photoSeq;

		private readonly string _texturePath;

		private readonly int _photoFilmId;

		public CustomFixturePhotoBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, string texturePath, int photoSeq, int photoFilmId)
			: base(fixtureController, customFixture)
		{
			_texturePath = texturePath;
			_photoSeq = photoSeq;
			_photoFilmId = photoFilmId;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			string attachModelBundleName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName(masterCustomFixture.ornamentAssetBundleName);
			global::UnityEngine.GameObject attachModelObj = await InstantiateAttachModel(fixtureController, attachModelBundleName, masterCustomFixture.ornamentAssetBundleName + ".prefab", global::UnityEngine.Vector3.zero, default);
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Transform rotateTransform = attachModelObj?.transform;
			global::Sekai.UIPartsPhotoThumbnail.ViewData viewData = MysekaiPhotoUtility.CreatePhotoThumbnailViewData(_photoSeq, _texturePath, _photoFilmId);
			global::UnityEngine.RenderTexture renderTexture = await PhotoRenderStudio.Instance.ExecuteAsync(viewData);
			global::UnityEngine.MeshRenderer componentInChildren = attachModelObj.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
			global::UnityEngine.Material[] materials = componentInChildren.materials;
			ReplaceTexture(materials, "main", renderTexture);
			componentInChildren.materials = materials;
			fixtureController.AddUseAssetBundle(attachModelBundleName);
			fixtureController.AddUseRenderTexture(renderTexture);
			fixtureController.SetupCustomFixtureView(attachModelObj, rotateTransform);
			fixtureController.SetupCustomFixtureResourceId(_photoSeq);
			PhotoRenderStudio.Instance.CaptureFinish();
		}
	}
}
