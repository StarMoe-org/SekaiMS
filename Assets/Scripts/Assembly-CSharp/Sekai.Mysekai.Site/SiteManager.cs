using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Event;
using UnityEngine;

namespace Sekai.Mysekai.Site
{
	public class SiteManager : global::UnityEngine.MonoBehaviour
	{
		private static SiteManager instance;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ISiteController> SiteList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ISiteController>();

		public global::Sekai.MysekaiSiteType CurrentSiteType { get; private set; }

		public global::Sekai.MysekaiSiteCategory CurrentSiteCategory { get; private set; }

		public global::Sekai.MysekaiSiteType PrevSiteType { get; private set; } = global::Sekai.MysekaiSiteType.first_floor;

		private global::Sekai.MysekaiSiteType _currentLoadedFloorType = global::Sekai.MysekaiSiteType.first_floor;

		private global::Sekai.MysekaiSiteType _lastVisitedFloorType = global::Sekai.MysekaiSiteType.first_floor;

		public static SiteManager Instance
		{
			get
			{
				if (instance == null)
				{
					global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("SiteRoot");
					if (gameObject == null)
					{
						return null;
					}
					instance = gameObject.GetComponent<SiteManager>();
					return instance;
				}
				return instance;
			}
		}

		public static bool IsExistInstance => !global::CP.GameObjectUtility.IsNull(instance);

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onLoadEnvironment)
		{
			SetupEnvironment();
			PrevSiteType = global::Sekai.MysekaiSiteType.first_floor;
			await LoadHousingSits();
			await AddSite(global::Sekai.MysekaiSiteType.first_floor);
			CurrentSiteType = global::Sekai.MysekaiSiteType.home_site;
			SetCurrentSiteCategory();
			_currentLoadedFloorType = global::Sekai.MysekaiSiteType.first_floor;
			onLoadEnvironment?.Invoke().Forget();
		}

		private void SetupEnvironment()
		{
			global::Sekai.Mysekai.SiteEnvironmentViewController componentInChildren = GetComponentInChildren<global::Sekai.Mysekai.SiteEnvironmentViewController>();
			if (componentInChildren == null)
			{
				global::CP.LogUtility.LogError("EnvironmentViewControllerの取得に失敗しました。 SiteManagerの子にEnvironmentViewControllerが存在するかを確認してください");
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.Setup(componentInChildren, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadHousingSits()
		{
			await AddSite(global::Sekai.MysekaiSiteType.home_site);
			global::Sekai.Mysekai.ISiteController site = GetSite(global::Sekai.MysekaiSiteType.home_site);
			global::Sekai.ApiData.MasterMysekaiPhenomena siteEnvironment = global::Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironment(site.SiteModel.SiteId);
			if (siteEnvironment != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CreateEnvironmentAsync(site.SiteView, site.SiteModel.AssetBundleName, siteEnvironment.id).Forget();
			}
			else
			{
				global::CP.LogUtility.LogError($"サイトの環境が見つかりませんでした。siteId: {site.SiteModel.SiteId}");
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.SyncByUserData();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.RefreshFenceMatrix(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture());
		}

		public async global::Cysharp.Threading.Tasks.UniTask AddSite(global::Sekai.MysekaiSiteType siteType)
		{
			if (!SiteList.Any((global::Sekai.Mysekai.ISiteController site) => site.SiteModel.SiteType == siteType))
			{
				global::Sekai.Mysekai.ISiteController siteController = AddSiteController(siteType);
				if (siteController != null)
				{
					SiteList.Add(siteController);
					await siteController.Initialize(siteType);
				}
			}
		}

		private global::Sekai.Mysekai.ISiteController AddSiteController(global::Sekai.MysekaiSiteType siteType)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
			gameObject.name = siteType.ToString();
			gameObject.transform.SetParent(transform);
			if ((uint)siteType <= 8u)
			{
				switch (siteType)
				{
				case global::Sekai.MysekaiSiteType.festival_garden:
					return gameObject.AddComponent<global::Sekai.Mysekai.DeliverySiteController>();
				case global::Sekai.MysekaiSiteType.grassland:
				case global::Sekai.MysekaiSiteType.shore:
				case global::Sekai.MysekaiSiteType.flower_garden:
				case global::Sekai.MysekaiSiteType.memorial_place:
					return gameObject.AddComponent<global::Sekai.Mysekai.HarvestSiteController>();
				case global::Sekai.MysekaiSiteType.first_floor:
				case global::Sekai.MysekaiSiteType.second_floor:
				case global::Sekai.MysekaiSiteType.third_floor:
					return gameObject.AddComponent<global::Sekai.Mysekai.MyRoomSiteController>();
				default:
					return gameObject.AddComponent<global::Sekai.Mysekai.HomeSiteController>();
				}
			}
			global::CP.LogUtility.LogError($"未定義のサイトタイプです： {siteType}");
			return null;
		}

		public bool CanRemoveSite(global::Sekai.MysekaiSiteType siteType)
		{
			if (siteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if ((uint)(siteType + -1) <= 2u)
				{
					if (_currentLoadedFloorType != siteType)
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private global::Sekai.MysekaiSiteType GetRequiredFloorType(global::Sekai.MysekaiSiteType playerLocation)
		{
			if ((uint)playerLocation <= 8u)
			{
				switch (playerLocation)
				{
				case global::Sekai.MysekaiSiteType.second_floor:
					return playerLocation;
				case global::Sekai.MysekaiSiteType.third_floor:
					return global::Sekai.MysekaiSiteType.third_floor;
				default:
					return _lastVisitedFloorType;
				case global::Sekai.MysekaiSiteType.first_floor:
					break;
				}
			}
			return global::Sekai.MysekaiSiteType.first_floor;
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateLoadedFloor(global::Sekai.MysekaiSiteType newSiteType)
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.MysekaiSiteType mysekaiSiteType;
			global::Sekai.MysekaiSiteType requiredFloorType;
			if ((uint)newSiteType > 8u)
			{
				mysekaiSiteType = global::Sekai.MysekaiSiteType.first_floor;
			}
			else
			{
				switch (newSiteType)
				{
				case global::Sekai.MysekaiSiteType.first_floor:
					break;
				case global::Sekai.MysekaiSiteType.second_floor:
					mysekaiSiteType = newSiteType;
					goto IL_0103;
				case global::Sekai.MysekaiSiteType.third_floor:
					mysekaiSiteType = global::Sekai.MysekaiSiteType.third_floor;
					goto IL_0103;
				default:
					mysekaiSiteType = _lastVisitedFloorType;
					goto IL_0126;
					IL_0103:
					requiredFloorType = mysekaiSiteType;
					_lastVisitedFloorType = newSiteType;
					goto IL_0170;
				}
				mysekaiSiteType = global::Sekai.MysekaiSiteType.first_floor;
			}
			goto IL_0126;
			IL_0170:
			global::Sekai.MysekaiSiteType currentLoadedFloorType = _currentLoadedFloorType;
			if (currentLoadedFloorType != mysekaiSiteType)
			{
				await RemoveSite(currentLoadedFloorType);
				_currentLoadedFloorType = requiredFloorType;
			}
			return;
			IL_0126:
			requiredFloorType = mysekaiSiteType;
			if ((uint)(newSiteType + -1) >= 3u)
			{
				goto IL_0170;
			}
			_lastVisitedFloorType = newSiteType;
			goto IL_0170;
		}

		private bool IsFloorSite(global::Sekai.MysekaiSiteType siteType)
		{
			return (uint)(siteType + -1) < 3u;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.ISiteController> ChangeSite(global::Sekai.MysekaiSiteType nextType)
		{
			global::Sekai.Mysekai.ISiteController site = GetSite(PrevSiteType = CurrentSiteType);
			if (!global::CP.GameObjectUtility.IsNull(site))
			{
				await site.OnExitSite();
				global::Sekai.MysekaiSiteType mysekaiSiteType = PrevSiteType;
				if (mysekaiSiteType != global::Sekai.MysekaiSiteType.home_site && ((uint)(mysekaiSiteType + -1) > 2u || _currentLoadedFloorType != mysekaiSiteType))
				{
					await RemoveSite(mysekaiSiteType);
				}
			}
			await UpdateLoadedFloor(nextType);
			await AddSite(nextType);
			global::Sekai.Mysekai.ISiteController nextSite = GetSite(nextType);
			CurrentSiteType = nextType;
			SetCurrentSiteCategory();
			await nextSite.OnEnterSite();
			OnCompleteChangedSite();
			return nextSite;
		}

		public async global::Cysharp.Threading.Tasks.UniTask RemoveSite(global::Sekai.MysekaiSiteType siteType)
		{
			global::Sekai.Mysekai.ISiteController site = GetSite(siteType);
			global::Sekai.Mysekai.ISiteController siteController = site;
			if (siteController == null)
			{
				global::CP.LogUtility.LogError($"サイトの削除に失敗しました。サイトが見つかりません: {siteType}");
				return;
			}
			await siteController.OnPreRemoveSite(global::System.Threading.CancellationToken.None);
			SiteList.Remove(site);
			site.DestroyObject();
		}

		private void OnCompleteChangedSite()
		{
			global::Sekai.Mysekai.Event.OnCompleteChangedSiteEventData eventData = new global::Sekai.Mysekai.Event.OnCompleteChangedSiteEventData(CurrentSiteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.OnCompleteChangedSite, eventData);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SetupRoom(global::Sekai.Mysekai.ISiteController nextSite)
		{
			await SetupRoom(nextSiteModel: nextSite.SiteModel, nextSiteView: nextSite.SiteView);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SetupRoom(global::Sekai.Mysekai.MysekaiSiteView nextSiteView, global::Sekai.Mysekai.MysekaiSiteModel nextSiteModel)
		{
			int mysekaiSiteUnlockedLevel = global::Sekai.Mysekai.MysekaiUtility.GetMysekaiSiteUnlockedLevel(nextSiteModel.SiteId, nextSiteModel.SiteType);
			nextSiteModel.ResetSurfaceAppearanceFloorData();
			nextSiteModel.ResetSurfaceAppearanceWallData();
			SetCurrentFloorAppearanceId(nextSiteModel);
			SetCurrentWallAppearanceId(nextSiteModel);
			await nextSiteView.SetupRoom(mysekaiSiteUnlockedLevel, nextSiteModel.SurfaceAppearanceFloorData.mysekaiFixtureId, nextSiteModel.SurfaceAppearanceWallData.mysekaiFixtureId, nextSiteModel.SurfaceAppearanceFloorData.textureId, nextSiteModel.SurfaceAppearanceWallData.textureId);
			nextSiteView.ShowDoor();
		}

		private static void SetCurrentFloorAppearanceId(global::Sekai.Mysekai.MysekaiSiteModel siteModel)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = global::Sekai.Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(siteModel.SiteId);
			if (userMysekaiSiteHousingLayout != null)
			{
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData floorAppearanceData = userMysekaiSiteHousingLayout.GetFloorAppearanceData();
				if (floorAppearanceData != null)
				{
					siteModel.SetSurfaceAppearanceFloorId(floorAppearanceData.mysekaiFixtureId, floorAppearanceData.textureId);
				}
				else
				{
					global::Sekai.Mysekai.SiteLayoutUtility.SetFloorAppearanceIdFromFirstFloor(siteModel);
				}
			}
			else if (siteModel.SiteType != global::Sekai.MysekaiSiteType.first_floor)
			{
				global::Sekai.Mysekai.SiteLayoutUtility.SetFloorAppearanceIdFromFirstFloor(siteModel);
			}
			else
			{
				global::Sekai.Mysekai.SiteLayoutUtility.SetDefaultFloorAppearanceId(siteModel);
			}
		}

		private static void SetCurrentWallAppearanceId(global::Sekai.Mysekai.MysekaiSiteModel siteModel)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = global::Sekai.Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(siteModel.SiteId);
			if (userMysekaiSiteHousingLayout != null)
			{
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData wallAppearanceData = userMysekaiSiteHousingLayout.GetWallAppearanceData();
				if (wallAppearanceData != null)
				{
					siteModel.SetSurfaceAppearanceWallId(wallAppearanceData.mysekaiFixtureId, wallAppearanceData.textureId);
				}
				else
				{
					global::Sekai.Mysekai.SiteLayoutUtility.SetWallAppearanceIdFromFirstFloor(siteModel);
				}
			}
			else if (siteModel.SiteType != global::Sekai.MysekaiSiteType.first_floor)
			{
				global::Sekai.Mysekai.SiteLayoutUtility.SetWallAppearanceIdFromFirstFloor(siteModel);
			}
			else
			{
				global::Sekai.Mysekai.SiteLayoutUtility.SetDefaultWallAppearanceId(siteModel);
			}
		}

		public void ChangeCurrentSiteOnlyData(global::Sekai.MysekaiSiteType siteType)
		{
			global::Sekai.MysekaiSiteType mysekaiSiteType = CurrentSiteType;
			CurrentSiteType = siteType;
			PrevSiteType = mysekaiSiteType;
			SetCurrentSiteCategory();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.Mysekai.ISiteController GetSite(global::Sekai.MysekaiSiteType type)
		{
			foreach (global::Sekai.Mysekai.ISiteController site in SiteList)
			{
				if (site.SiteModel.SiteType != type)
				{
					continue;
				}
				return site;
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public global::Sekai.Mysekai.ISiteController GetSite(int siteId)
		{
			foreach (global::Sekai.Mysekai.ISiteController site in SiteList)
			{
				if (site.SiteModel.SiteId != siteId)
				{
					continue;
				}
				return site;
			}
			return null;
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.ISiteController> GetSiteControllerAll()
		{
			return SiteList;
		}

		public global::Sekai.Mysekai.ISiteController GetCurrentSite()
		{
			return GetSite(CurrentSiteType);
		}

		public int GetCurrentSiteId()
		{
			return GetSite(CurrentSiteType)?.SiteModel.SiteId ?? 0;
		}

		public global::Sekai.Mysekai.GridData[] GetGridDataAll(int siteId)
		{
			return GetSite(siteId)?.GetGridDataAll();
		}

		public bool IsInHarvestSite()
		{
			return (uint)CurrentSiteType >> 2 << 2 == 4;
		}

		public bool IsDeliverySite()
		{
			return CurrentSiteCategory == global::Sekai.MysekaiSiteCategory.delivery;
		}

		public global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Camera> GetMysekaiHousingCompetitionCamera(global::Sekai.MysekaiSiteType siteType)
		{
			global::Sekai.Mysekai.ISiteController site = GetSite(siteType);
			if (site == null)
			{
				return null;
			}
			return (global::System.Collections.Generic.List<global::UnityEngine.Camera>)site.SiteView.MysekaiHousingCompetitionCameras;
		}

		public void HideOtherSite(global::Sekai.MysekaiSiteType siteType)
		{
			foreach (global::Sekai.Mysekai.ISiteController site in SiteList)
			{
				if (site.SiteModel.SiteType != siteType)
				{
					site.HideSite();
				}
			}
		}

		private void SetCurrentSiteCategory()
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(Instance.CurrentSiteType);
			if (masterMysekaiSite != null)
			{
				CurrentSiteCategory = masterMysekaiSite.SiteCategory;
			}
		}
	}
}
