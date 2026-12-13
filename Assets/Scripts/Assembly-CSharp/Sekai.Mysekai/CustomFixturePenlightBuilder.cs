using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CustomFixturePenlightBuilder : CustomFixtureBuilderBase
	{
		private static class PropertyId
		{
			public static readonly int LightColor = global::UnityEngine.Shader.PropertyToID("_LightColor");
		}

		private int resourceId;

		private int _attachFixtureAngle;

		public CustomFixturePenlightBuilder(FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCustomFixture customFixture, int resourceId, int attachFixtureAngle)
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
					y = rawStackHeight
				}, default);
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				rotateTransform = attachModelObj?.transform;
				base.fixtureController.ShowPreviewObject();
			}
			global::Sekai.MasterPenlight master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(resourceId);
			if (master == null)
			{
				return;
			}
			global::Sekai.MasterPenlightColor penlightColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(master.defaultPenlightColorId);
			if (penlightColor == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"指定IDのPenlightColorマスターが見つからないため、ペンライトのカラーが設定できません {master.defaultPenlightColorId}");
			}
			global::Sekai.AssetBundleLoader assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsync(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(master.assetbundleName), token);
			global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(master.assetbundleName);
			if (gameObject == null)
			{
				return;
			}
			global::UnityEngine.GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			global::Sekai.AssetBundleLoader assetBundleLoader2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/shader");
			if (assetBundleLoader2 != null)
			{
				global::UnityEngine.MeshRenderer[] componentsInChildren = gameObject2.GetComponentsInChildren<global::UnityEngine.MeshRenderer>();
				global::UnityEngine.Shader newShader = assetBundleLoader2.LoadResource<global::UnityEngine.Shader>("Mysekai-Fixture-Basic");
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.MeshRenderer meshRenderer = componentsInChildren[(nint)num];
						global::UnityEngine.Material[] sharedMaterials = meshRenderer.sharedMaterials;
						global::UnityEngine.Material[] materials = meshRenderer.materials;
						if (materials.Length >= 1)
						{
							long num3 = 0L;
							while (true)
							{
								global::UnityEngine.Material material = materials[(nint)num3];
								if (!(material == null))
								{
									MysekaiMaterialUtility.ReplaceMaterialShader(material, newShader);
								}
								if (num3 + 1L >= materials.Length)
								{
									break;
								}
								num3++;
							}
						}
						meshRenderer.materials = sharedMaterials;
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			}
			global::UnityEngine.Transform transform = attachModelObj.transform.FindDeep("Penlight_L");
			if (transform != null)
			{
				gameObject2.transform.SetParent(transform);
			}
			SetupPenlightOne(gameObject2, penlightColor);
			global::UnityEngine.Transform transform2 = attachModelObj.transform.FindDeep("Penlight_R");
			if (transform2 != null)
			{
				SetupPenlightOne(UnityEngine.Object.Instantiate(gameObject2, transform2, worldPositionStays: true), penlightColor);
			}
			base.fixtureController.AddUseAssetBundle(attachModelBundleName);
			base.fixtureController.AddUseAssetBundle(assetBundleLoader.BundleName);
			base.fixtureController.SetupCustomFixtureView(attachModelObj, rotateTransform);
			base.fixtureController.RotateCustomFixtureAttach(_attachFixtureAngle);
			base.fixtureController.SetupCustomFixtureResourceId(resourceId);
		}

		private void SetupPenlightOne(global::UnityEngine.GameObject obj, [global::JetBrains.Annotations.CanBeNullAttribute] global::Sekai.MasterPenlightColor penlightColor)
		{
			obj.transform.localPosition = global::UnityEngine.Vector3.zero;
			obj.transform.localRotation = global::UnityEngine.Quaternion.identity;
			bool flag = obj.transform.Find("light") == null;
			if (penlightColor != null && !flag)
			{
				obj.transform.Find("light").GetComponent<global::UnityEngine.MeshRenderer>().sharedMaterial.SetColor(PropertyId.LightColor, penlightColor.Color);
			}
		}
	}
}
