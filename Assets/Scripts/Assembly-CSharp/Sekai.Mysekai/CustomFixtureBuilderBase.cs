using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class CustomFixtureBuilderBase
	{
		protected global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture;

		protected global::Sekai.ApiData.MasterMysekaiFixture masterFixture;

		protected FixtureController fixtureController;

		public FixtureController FixtureController => fixtureController;

		public CustomFixtureBuilderBase(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture)
		{
			this.fixtureController = fixtureController;
			this.masterCustomFixture = masterCustomFixture;
			masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(masterCustomFixture.mysekaiFixtureId);
		}

		public abstract global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token);

		public void Destroy()
		{
			fixtureController?.Dispose();
		}

		protected async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> InstantiateAttachModel(FixtureController fixtureController, string assetBundleName, string fileName, global::UnityEngine.Vector3 position, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.GameObject gameObject2;
			try
			{
				global::UnityEngine.GameObject gameObject = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName).LoadResource<global::UnityEngine.GameObject>(fileName);
				bool flag = gameObject == null;
				if (flag)
				{
					throw new global::System.Exception($"プレハブが見つかりませんでした. fixtureId = {fixtureController.FixtureId}, assetBundleName = {assetBundleName}, fileName = {fileName}");
				}
				gameObject2 = UnityEngine.Object.Instantiate(original: (!flag) ? gameObject : null, parent: fixtureController.ViewObject.transform, worldPositionStays: false);
				gameObject2.transform.localPosition = position;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				gameObject2 = null;
			}
			return gameObject2;
		}

		protected internal int ReplaceTexture(global::UnityEngine.Material[] materials, string materialName, global::UnityEngine.Texture texture)
		{
			int num = global::System.Array.FindIndex(materials, (global::UnityEngine.Material x) => x.name.Contains(materialName));
			if ((uint)num >> 31 << 31 == 0)
			{
				materials[num].mainTexture = texture;
			}
			else
			{
				num = -1;
			}
			return num;
		}

		protected global::UnityEngine.Transform GetFloorRotateTransform(global::UnityEngine.GameObject attachObject)
		{
			return attachObject?.transform;
		}

		protected global::UnityEngine.Transform GetWallRotateTransform(global::UnityEngine.GameObject attachObject)
		{
			global::UnityEngine.Transform transform = attachObject.transform.Find("Loc_rotat");
			if (transform == null)
			{
				return attachObject.transform;
			}
			return transform;
		}
	}
}
