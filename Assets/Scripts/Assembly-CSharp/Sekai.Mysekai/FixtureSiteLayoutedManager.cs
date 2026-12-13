using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.CustomProfile;

namespace Sekai.Mysekai
{
	public sealed class FixtureSiteLayoutedManager : MysekaiSingletonMonoBehaviour<FixtureSiteLayoutedManager>
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureSiteLayoutedData> _fixtureSiteLayoutedDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureSiteLayoutedData>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.CanvasSiteLayoutedData> _canvasSiteLayoutedDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.CanvasSiteLayoutedData>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.CustomProfileCollectionResourceSiteLayoutedData> _customProfileCollectionResourceSiteLayoutedDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.CustomProfileCollectionResourceSiteLayoutedData>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.CustomPhotoSiteLayoutedData> _customPhotoSiteLayoutedDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.CustomPhotoSiteLayoutedData>();

		public void SyncByUserData()
		{
			Clear();
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] userMysekaiSiteHousingLayouts = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts;
			if (userMysekaiSiteHousingLayouts.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData mysekaiSiteHousingLayout in userMysekaiSiteHousingLayouts[(nint)num].mysekaiSiteHousingLayouts)
				{
					foreach (global::Sekai.ApiData.UserMysekaiFixtureLayout mysekaiFixture in mysekaiSiteHousingLayout.mysekaiFixtures)
					{
						AddFixtureSiteLayoutedData(mysekaiFixture.mysekaiFixtureId, mysekaiFixture.textureId);
					}
					foreach (global::Sekai.ApiData.UserMysekaiCanvasLayout mysekaiCanvase in mysekaiSiteHousingLayout.mysekaiCanvases)
					{
						AddCanvasSiteLayoutedData(mysekaiCanvase.mysekaiFixtureId, mysekaiCanvase.cardId, mysekaiCanvase.isSpecialTraining);
					}
					foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout mysekaiCustomFixtureCollection in mysekaiSiteHousingLayout.mysekaiCustomFixtureCollections)
					{
						AddCustomFixtureSiteLayoutedData(mysekaiCustomFixtureCollection.mysekaiCustomFixtureId);
						AddCustomProfileCollectionResourceSiteLayoutedData(mysekaiCustomFixtureCollection.customProfileResourceId);
					}
					foreach (global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout mysekaiCustomFixturePenlight in mysekaiSiteHousingLayout.mysekaiCustomFixturePenlights)
					{
						AddCustomFixtureSiteLayoutedData(mysekaiCustomFixturePenlight.mysekaiCustomFixtureId);
					}
					foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout mysekaiCustomFixtureHonor in mysekaiSiteHousingLayout.mysekaiCustomFixtureHonors)
					{
						AddCustomFixtureSiteLayoutedData(mysekaiCustomFixtureHonor.mysekaiCustomFixtureId);
					}
					foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout mysekaiCustomFixtureBondsHonor in mysekaiSiteHousingLayout.mysekaiCustomFixtureBondsHonors)
					{
						AddCustomFixtureSiteLayoutedData(mysekaiCustomFixtureBondsHonor.mysekaiCustomFixtureId);
					}
					foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout mysekaiCustomFixtureRecordJacket in mysekaiSiteHousingLayout.mysekaiCustomFixtureRecordJackets)
					{
						AddCustomFixtureSiteLayoutedData(mysekaiCustomFixtureRecordJacket.mysekaiCustomFixtureId);
					}
					foreach (global::Sekai.ApiData.UserMysekaiGrowingPlantLayout mysekaiGrowingPlant in mysekaiSiteHousingLayout.mysekaiGrowingPlants)
					{
						AddGrowingPlantSiteLayoutedData(mysekaiGrowingPlant.mysekaiFixtureId);
					}
					foreach (global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout mysekaiCustomFixturePhoto in mysekaiSiteHousingLayout.mysekaiCustomFixturePhotos)
					{
						AddCustomFixtureSiteLayoutedData(mysekaiCustomFixturePhoto.mysekaiCustomFixtureId);
						AddCustomPhotoSiteLayoutedData(mysekaiCustomFixturePhoto.userMysekaiPhotoSeq);
					}
				}
				if (num2 + 1 >= userMysekaiSiteHousingLayouts.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void AddSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController.FixtureType == global::Sekai.MysekaiFixtureType.canvas)
			{
				AddCanvasSiteLayoutedData(fixtureController);
			}
			else
			{
				AddFixtureSiteLayoutedData(fixtureController);
			}
			if (fixtureController.FixtureType == global::Sekai.MysekaiFixtureType.custom)
			{
				AddCustomProfileCollectionResourceSiteLayoutedData(fixtureController);
				AddCustomPhotoSiteLayoutedData(fixtureController);
			}
		}

		public void AddFixtureSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController != null)
			{
				AddFixtureSiteLayoutedData(fixtureController.FixtureId, fixtureController.ColorId);
			}
		}

		private void AddFixtureSiteLayoutedData(int fixtureId, int textureId)
		{
			FixtureSiteLayoutedData fixtureSiteLayoutedData = GetFixtureSiteLayoutedData(fixtureId, textureId);
			if (fixtureSiteLayoutedData == null)
			{
				FixtureSiteLayoutedData fixtureSiteLayoutedData2 = new FixtureSiteLayoutedData(fixtureId, textureId);
				_fixtureSiteLayoutedDataList.Add(fixtureSiteLayoutedData2);
				fixtureSiteLayoutedData2.IncrementLayoutedCount();
			}
			else
			{
				fixtureSiteLayoutedData.IncrementLayoutedCount();
			}
		}

		private void AddCustomFixtureSiteLayoutedData(int customFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
			if (masterCustomFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(masterCustomFixture.mysekaiFixtureId);
				if (masterFixture != null)
				{
					AddFixtureSiteLayoutedData(masterFixture.id, 1);
				}
			}
		}

		private void AddGrowingPlantSiteLayoutedData(int fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				AddFixtureSiteLayoutedData(masterFixture.id, 1);
			}
		}

		private void AddCanvasSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController != null && fixtureController.CanvasData != null)
			{
				int fixtureId = fixtureController.FixtureId;
				FixtureCanvasData canvasData = fixtureController.CanvasData;
				AddCanvasSiteLayoutedData(fixtureId, canvasData.CardID, canvasData.IsTraining);
			}
		}

		private void AddCanvasSiteLayoutedData(int fixtureId, int cardId, bool isSpecialTraining)
		{
			CanvasSiteLayoutedData canvasSiteLayoutedData = GetCanvasSiteLayoutedData(fixtureId, cardId, isSpecialTraining);
			if (canvasSiteLayoutedData == null)
			{
				CanvasSiteLayoutedData canvasSiteLayoutedData2 = new CanvasSiteLayoutedData(fixtureId, cardId, isSpecialTraining);
				_canvasSiteLayoutedDataList.Add(canvasSiteLayoutedData2);
				canvasSiteLayoutedData2.IncrementLayoutedCount();
			}
			else
			{
				canvasSiteLayoutedData.IncrementLayoutedCount();
			}
		}

		private void AddCustomProfileCollectionResourceSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController != null && fixtureController.CustomData != null)
			{
				AddCustomProfileCollectionResourceSiteLayoutedData(fixtureController.CustomData.ResourceId);
			}
		}

		private void AddCustomProfileCollectionResourceSiteLayoutedData(int resourceId)
		{
			CustomProfileCollectionResourceSiteLayoutedData customProfileCollectionResourceSiteLayoutedData = GetCustomProfileCollectionResourceSiteLayoutedData(resourceId);
			if (customProfileCollectionResourceSiteLayoutedData == null)
			{
				CustomProfileCollectionResourceSiteLayoutedData customProfileCollectionResourceSiteLayoutedData2 = new CustomProfileCollectionResourceSiteLayoutedData(resourceId);
				_customProfileCollectionResourceSiteLayoutedDataList.Add(customProfileCollectionResourceSiteLayoutedData2);
				customProfileCollectionResourceSiteLayoutedData2.IncrementLayoutedCount();
			}
			else
			{
				customProfileCollectionResourceSiteLayoutedData.IncrementLayoutedCount();
			}
		}

		private void AddCustomPhotoSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController != null && fixtureController.CustomData != null)
			{
				AddCustomPhotoSiteLayoutedData(fixtureController.CustomData.ResourceId);
			}
		}

		private void AddCustomPhotoSiteLayoutedData(int photoSeq)
		{
			CustomPhotoSiteLayoutedData customPhotoSiteLayoutedData = GetCustomPhotoSiteLayoutedData(photoSeq);
			if (customPhotoSiteLayoutedData == null)
			{
				CustomPhotoSiteLayoutedData customPhotoSiteLayoutedData2 = new CustomPhotoSiteLayoutedData(photoSeq);
				_customPhotoSiteLayoutedDataList.Add(customPhotoSiteLayoutedData2);
				customPhotoSiteLayoutedData2.IncrementLayoutedCount();
			}
			else
			{
				customPhotoSiteLayoutedData.IncrementLayoutedCount();
			}
		}

		public void RemoveSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController.FixtureType == global::Sekai.MysekaiFixtureType.canvas)
			{
				RemoveCanvasSiteLayoutedData(fixtureController);
			}
			else
			{
				RemoveFixtureSiteLayoutedData(fixtureController);
			}
			RemoveCustomProfileCollectionResourceSiteLayoutedData(fixtureController);
			RemoveCustomPhotoSiteLayoutedData(fixtureController);
		}

		private void RemoveFixtureSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController == null)
			{
				return;
			}
			FixtureSiteLayoutedData fixtureSiteLayoutedData = GetFixtureSiteLayoutedData(fixtureController.FixtureId, fixtureController.ColorId);
			if (fixtureSiteLayoutedData != null)
			{
				fixtureSiteLayoutedData.DecrementLayoutedCount();
				if (fixtureSiteLayoutedData.LayoutedCount <= 0)
				{
					_fixtureSiteLayoutedDataList.Remove(fixtureSiteLayoutedData);
				}
			}
		}

		private void RemoveCanvasSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController == null || fixtureController.CanvasData == null)
			{
				return;
			}
			int fixtureId = fixtureController.FixtureId;
			FixtureCanvasData canvasData = fixtureController.CanvasData;
			CanvasSiteLayoutedData canvasSiteLayoutedData = GetCanvasSiteLayoutedData(fixtureId, canvasData.CardID, canvasData.IsTraining);
			if (canvasSiteLayoutedData != null)
			{
				canvasSiteLayoutedData.DecrementLayoutedCount();
				if (canvasSiteLayoutedData.LayoutedCount <= 0)
				{
					_canvasSiteLayoutedDataList.Remove(canvasSiteLayoutedData);
				}
			}
		}

		private void RemoveCustomProfileCollectionResourceSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController == null || fixtureController.CustomData == null)
			{
				return;
			}
			CustomProfileCollectionResourceSiteLayoutedData customProfileCollectionResourceSiteLayoutedData = GetCustomProfileCollectionResourceSiteLayoutedData(fixtureController.CustomData.ResourceId);
			if (customProfileCollectionResourceSiteLayoutedData != null)
			{
				customProfileCollectionResourceSiteLayoutedData.DecrementLayoutedCount();
				if (customProfileCollectionResourceSiteLayoutedData.LayoutedCount <= 0)
				{
					_customProfileCollectionResourceSiteLayoutedDataList.Remove(customProfileCollectionResourceSiteLayoutedData);
				}
			}
		}

		private void RemoveCustomPhotoSiteLayoutedData(FixtureController fixtureController)
		{
			if (fixtureController == null || fixtureController.CustomData == null)
			{
				return;
			}
			CustomPhotoSiteLayoutedData customPhotoSiteLayoutedData = GetCustomPhotoSiteLayoutedData(fixtureController.CustomData.ResourceId);
			if (customPhotoSiteLayoutedData != null)
			{
				customPhotoSiteLayoutedData.DecrementLayoutedCount();
				if (customPhotoSiteLayoutedData.LayoutedCount <= 0)
				{
					_customPhotoSiteLayoutedDataList.Remove(customPhotoSiteLayoutedData);
				}
			}
		}

		public int GetLayoutedCount()
		{
			return _fixtureSiteLayoutedDataList.OfType<SiteLayoutedDataBase>().Concat(_canvasSiteLayoutedDataList).Sum((SiteLayoutedDataBase x) => x.LayoutedCount);
		}

		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SiteLayoutedDataBase> GetLayoutedDataList()
		{
			return _fixtureSiteLayoutedDataList.OfType<SiteLayoutedDataBase>().Concat(_canvasSiteLayoutedDataList);
		}

		public int GetFixturePlaceableCount(int fixtureId, int fixtureColorId)
		{
			FixtureSiteLayoutedData fixtureSiteLayoutedData = GetFixtureSiteLayoutedData(fixtureId, fixtureColorId);
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(fixtureId, fixtureColorId)?.quantity ?? 0;
			if (fixtureSiteLayoutedData != null)
			{
				num -= fixtureSiteLayoutedData.LayoutedCount;
			}
			return num;
		}

		public int GetFixturePlaceableCount(int fixtureId)
		{
			FixtureSiteLayoutedData fixtureSiteLayoutedData = GetFixtureSiteLayoutedData(fixtureId);
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(fixtureId)?.quantity ?? 0;
			if (fixtureSiteLayoutedData != null)
			{
				num -= fixtureSiteLayoutedData.LayoutedCount;
			}
			return num;
		}

		public int GetFixturePlacedCount(int fixtureId, int fixtureColorId)
		{
			return GetFixtureSiteLayoutedData(fixtureId, fixtureColorId)?.LayoutedCount ?? 0;
		}

		public int GetCanvasPlaceableCount(int fixtureId, int cardId, bool isSpecialTraining)
		{
			CanvasSiteLayoutedData canvasSiteLayoutedData = GetCanvasSiteLayoutedData(fixtureId, cardId, isSpecialTraining);
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiCanvas(fixtureId, cardId, isSpecialTraining)?.quantity ?? 0;
			if (canvasSiteLayoutedData != null)
			{
				num -= canvasSiteLayoutedData.LayoutedCount;
			}
			return num;
		}

		public int GetCanvasPlacedCount(int fixtureId, int cardId, bool isSpecialTraining)
		{
			return GetCanvasSiteLayoutedData(fixtureId, cardId, isSpecialTraining)?.LayoutedCount ?? 0;
		}

		public int GetCustomProfileCollectionResourcePlaceableCount(int resourceId)
		{
			int resourceId2 = resourceId;
			CustomProfileCollectionResourceSiteLayoutedData customProfileCollectionResourceSiteLayoutedData = GetCustomProfileCollectionResourceSiteLayoutedData(resourceId);
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResources.FirstOrDefault((global::Sekai.CustomProfile.UserCustomProfileResource x) => x.customProfileResourceId == resourceId2)?.quantity ?? 0;
			if (customProfileCollectionResourceSiteLayoutedData != null)
			{
				num -= customProfileCollectionResourceSiteLayoutedData.LayoutedCount;
			}
			return num;
		}

		public bool IsPlaceableCustomProfileCollectionResource(int resourceId)
		{
			return GetCustomProfileCollectionResourcePlaceableCount(resourceId) > 0;
		}

		public int GetCustomProfileCollectionResourcePlacedCount(int resourceId)
		{
			return GetCustomProfileCollectionResourceSiteLayoutedData(resourceId)?.LayoutedCount ?? 0;
		}

		public bool IsPlaceableCustomPhoto(int photoSeq)
		{
			return GetCustomPhotoSiteLayoutedData(photoSeq) == null;
		}

		private FixtureSiteLayoutedData GetFixtureSiteLayoutedData(int fixtureId, int fixtureColorId)
		{
			return _fixtureSiteLayoutedDataList.FirstOrDefault((FixtureSiteLayoutedData x) => x.Id == fixtureId && x.FixtureColorId == fixtureColorId);
		}

		private FixtureSiteLayoutedData GetFixtureSiteLayoutedData(int fixtureId)
		{
			return _fixtureSiteLayoutedDataList.FirstOrDefault((FixtureSiteLayoutedData x) => x.Id == fixtureId);
		}

		private CanvasSiteLayoutedData GetCanvasSiteLayoutedData(int fixtureId, int cardId, bool isSpecialTraining)
		{
			return _canvasSiteLayoutedDataList.FirstOrDefault((CanvasSiteLayoutedData x) => x.Id == fixtureId && x.CardId == cardId && x.IsSpecialTraining == isSpecialTraining);
		}

		private CustomProfileCollectionResourceSiteLayoutedData GetCustomProfileCollectionResourceSiteLayoutedData(int resourceId)
		{
			return _customProfileCollectionResourceSiteLayoutedDataList.FirstOrDefault((CustomProfileCollectionResourceSiteLayoutedData x) => x.Id == resourceId);
		}

		private CustomPhotoSiteLayoutedData GetCustomPhotoSiteLayoutedData(int photoSeq)
		{
			return _customPhotoSiteLayoutedDataList.FirstOrDefault((CustomPhotoSiteLayoutedData x) => x.Id == photoSeq);
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureSiteLayoutedData> fixtureSiteLayoutedDataList = _fixtureSiteLayoutedDataList;
			int count = fixtureSiteLayoutedDataList.Count;
			fixtureSiteLayoutedDataList.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.CanvasSiteLayoutedData> canvasSiteLayoutedDataList = _canvasSiteLayoutedDataList;
			int count2 = canvasSiteLayoutedDataList.Count;
			canvasSiteLayoutedDataList.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.CustomProfileCollectionResourceSiteLayoutedData> customProfileCollectionResourceSiteLayoutedDataList = _customProfileCollectionResourceSiteLayoutedDataList;
			int count3 = customProfileCollectionResourceSiteLayoutedDataList.Count;
			customProfileCollectionResourceSiteLayoutedDataList.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.CustomPhotoSiteLayoutedData> customPhotoSiteLayoutedDataList = _customPhotoSiteLayoutedDataList;
			int count4 = customPhotoSiteLayoutedDataList.Count;
			customPhotoSiteLayoutedDataList.Clear();
		}

		public override bool IsDontDestroy()
		{
			return false;
		}
	}
}
