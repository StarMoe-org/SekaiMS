using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using SRF;
using Sekai.ApiData;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HomeSiteObstacleController
	{
		private readonly MysekaiSiteView _siteView;

		private readonly MysekaiSiteModel _siteModel;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiHomeObstacle> _obstacles;

		private bool isInitialized;

		public HomeSiteObstacleController(MysekaiSiteView siteView, MysekaiSiteModel siteModel)
		{
			_siteView = siteView;
			_siteModel = siteModel;
			_obstacles = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiHomeObstacle>();
			isInitialized = false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup()
		{
			LoadObstacle();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isInitialized);
			UpdateView(MysekaiUtility.GetMysekaiSiteUnlockedLevel(_siteModel.SiteId, _siteModel.SiteType));
		}

		private void LoadObstacle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync("mysekai/site/field/" + _siteModel.AssetBundleName, AddObstacle);
		}

		private void AddObstacle(global::Sekai.AssetBundleLoader loader)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiHomeObstacle> obstacles = _obstacles;
			int count = obstacles.Count;
			obstacles.Clear();
			int mysekaiRank = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRanks.Max((global::Sekai.ApiData.MasterMysekaiRank x) => x.mysekaiRank);
			int level = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(_siteModel.SiteId, mysekaiRank).level;
			if (level >= 1)
			{
				int num = 1;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = loader.LoadResource<global::UnityEngine.GameObject>(global::Sekai.AssetBundleNames.GetMysekaiHomeObstacleAssetName(num));
					if (!(gameObject == null))
					{
						MysekaiHomeObstacle item = new MysekaiHomeObstacle(num, UnityEngine.Object.Instantiate(gameObject, _siteView.transform));
						_obstacles.Add(item);
					}
					if (num + 1 > level)
					{
						break;
					}
					num++;
				}
				isInitialized = true;
			}
			else
			{
				isInitialized = true;
			}
		}

		public void UpdateView(int siteLevel)
		{
			foreach (MysekaiHomeObstacle obstacle in _obstacles)
			{
				obstacle.Obstacle.SetActive(obstacle.Level >= siteLevel);
				AttachSiteObjectView(obstacle.Obstacle.transform);
				if (!obstacle.Obstacle.activeSelf)
				{
					continue;
				}
				global::UnityEngine.MeshRenderer[] componentsInChildren = obstacle.Obstacle.transform.GetComponentsInChildren<global::UnityEngine.MeshRenderer>();
				if (componentsInChildren.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (componentsInChildren[(nint)num].gameObject.TryGetComponent<global::Sekai.Mysekai.Site.SiteObjectView>(out var component))
					{
						component.SetDitherActive(active: false);
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		public void SetDither(int siteLevel, float value)
		{
			foreach (MysekaiHomeObstacle obstacle in _obstacles)
			{
				if (obstacle.Level >= siteLevel)
				{
					continue;
				}
				global::UnityEngine.MeshRenderer[] componentsInChildren = obstacle.Obstacle.transform.GetComponentsInChildren<global::UnityEngine.MeshRenderer>();
				if (componentsInChildren.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (componentsInChildren[(nint)num].gameObject.TryGetComponent<global::Sekai.Mysekai.Site.SiteObjectView>(out var component))
					{
						if (value < 1f)
						{
							component.SetDitherActive(active: true);
						}
						else
						{
							component.SetDitherActive(active: false);
						}
						component.SetDitherAlpha(value);
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		private static void AttachSiteObjectView(global::UnityEngine.Transform root)
		{
			string hierarchyPath = global::CP.GameObjectUtility.GetHierarchyPath(root);
			global::UnityEngine.MeshRenderer[] componentsInChildren = root.GetComponentsInChildren<global::UnityEngine.MeshRenderer>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.MeshRenderer meshRenderer = componentsInChildren[(nint)num];
				if (meshRenderer.gameObject.name.Contains("hardwood", global::System.StringComparison.OrdinalIgnoreCase))
				{
					global::Sekai.Mysekai.Site.SiteObjectView componentOrAdd = meshRenderer.gameObject.GetComponentOrAdd<global::Sekai.Mysekai.Site.SiteObjectView>();
				}
				if (meshRenderer.gameObject.name.Contains("shrub", global::System.StringComparison.OrdinalIgnoreCase))
				{
					global::Sekai.Mysekai.Site.SiteObjectView componentOrAdd2 = meshRenderer.gameObject.GetComponentOrAdd<global::Sekai.Mysekai.Site.SiteObjectView>();
				}
				if (meshRenderer.gameObject.name.Contains("flower", global::System.StringComparison.OrdinalIgnoreCase))
				{
					global::Sekai.Mysekai.Site.SiteObjectView componentOrAdd3 = meshRenderer.gameObject.GetComponentOrAdd<global::Sekai.Mysekai.Site.SiteObjectView>();
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
