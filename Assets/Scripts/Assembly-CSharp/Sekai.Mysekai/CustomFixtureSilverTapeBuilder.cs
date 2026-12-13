using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.CustomProfile;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixtureSilverTapeBuilder : CustomFixtureBuilderBase
	{
		public const string UV_OFFSET_FILE = "FixtureBundleUVOffset";

		private int resourceId;

		private int _attachFixtureAngle;

		public CustomFixtureSilverTapeBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
			: base(fixtureController, customFixture)
		{
			this.resourceId = resourceId;
			_attachFixtureAngle = attachFixtureAngle;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Build(global::System.Threading.CancellationToken token)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixture;
			int num2 = default;
			int num = num2;
			string mysekaiCustomFixtureAttachName = global::Sekai.AssetBundleNames.GetMysekaiCustomFixtureAttachName(masterMysekaiCustomFixture.ornamentAssetBundleName);
			float rawStackHeight = fixtureController.RawStackHeight;
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(mysekaiCustomFixtureAttachName);
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(masterCustomFixture.ornamentAssetBundleName + ".prefab"), fixtureController.ViewObject.transform, worldPositionStays: false);
			global::UnityEngine.Transform rotateTransform;
			if (masterCustomFixture.MysekaiCustomFixtureType == global::Sekai.MysekaiCustomFixtureType.collection_board)
			{
				gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
				rotateTransform = GetWallRotateTransform(gameObject);
			}
			else
			{
				gameObject.transform.localPosition = new global::UnityEngine.Vector3
				{
					y = rawStackHeight
				};
				rotateTransform = GetFloorRotateTransform(gameObject);
				fixtureController.ShowPreviewObject();
			}
			FixtureBundleUVOffset fixtureBundleUVOffset = assetBundleLoader.LoadResource<FixtureBundleUVOffset>("FixtureBundleUVOffset");
			global::Sekai.CustomProfile.MasterResource masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[global::Sekai.CustomProfile.ResourceType.collection].Where((global::Sekai.CustomProfile.MasterResource item) => item.id == resourceId).FirstOrDefault();
			if (masterResource == null)
			{
				return;
			}
			global::Sekai.AssetBundleLoader assetBundleLoader2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(masterResource.resourceLoadVal);
			global::UnityEngine.MeshRenderer componentInChildren = gameObject.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
			global::UnityEngine.Material[] materials = componentInChildren.materials;
			int num3 = ReplaceTexture(materials, "main", assetBundleLoader2.LoadResource<global::UnityEngine.Texture2D>(masterResource.fileName));
			if ((uint)num3 >> 31 << 31 == 0 && fixtureBundleUVOffset != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureUVOffsetPattern> pattern = fixtureBundleUVOffset.pattern;
				if (pattern.Count >= 1)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureUVOffsetPattern>.Enumerator enumerator = pattern.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FixtureUVOffsetPattern current = enumerator.Current;
							string fileName = masterResource.fileName;
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.Text.RegularExpressions.Regex).TypeHandle);
							if (global::System.Text.RegularExpressions.Regex.IsMatch(fileName, current.regularExpression))
							{
								materials[num3].SetFloat("_MainTexOffsetX", current.offset.x);
								materials[num3].SetFloat("_MainTexOffsetY", current.offset.y);
							}
						}
					}
					finally
					{
						if ((uint)num >> 31 << 31 != 0)
						{
							enumerator.Dispose();
						}
					}
				}
			}
			componentInChildren.materials = materials;
			fixtureController.AddUseAssetBundle(mysekaiCustomFixtureAttachName);
			fixtureController.AddUseAssetBundle(assetBundleLoader2.BundleName);
			((FixtureView)fixtureController.CollisionObject).SetupCustomFixture(gameObject, rotateTransform);
			fixtureController.RotateCustomFixtureAttach(_attachFixtureAngle);
			fixtureController.SetupCustomFixtureResourceId(resourceId);
		}
	}
}
