using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Sekai.Mysekai
{
	public class HarvestObjectDataManager : global::System.IDisposable
	{
		private static HarvestObjectDataManager harvestObjectDataManager;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> _mysekaiAreaDropModelList;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter> _harvestObjectPresenterList;

		private readonly global::System.Collections.ObjectModel.ReadOnlyCollection<global::Sekai.Mysekai.HarvestObjectPresenter> _readonlyHarvestObjectPresenterList;

		public static HarvestObjectDataManager Instance
		{
			get
			{
				HarvestObjectDataManager harvestObjectDataManager = HarvestObjectDataManager.harvestObjectDataManager;
				if (harvestObjectDataManager == null)
				{
					harvestObjectDataManager = (HarvestObjectDataManager.harvestObjectDataManager = new HarvestObjectDataManager());
				}
				return harvestObjectDataManager;
			}
		}

		private HarvestObjectDataManager()
		{
			_mysekaiAreaDropModelList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>();
			_harvestObjectPresenterList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter>();
			_readonlyHarvestObjectPresenterList = _harvestObjectPresenterList.AsReadOnly();
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public HarvestObjectModel GetHarvestObjectModel(MysekaiUniqueID uid)
		{
			return GetHarvestObjectPresenter(uid)?.HarvestObjectModel;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public HarvestObjectPresenter GetHarvestObjectPresenter(MysekaiUniqueID uid)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter> harvestObjectPresenterList = _harvestObjectPresenterList;
			if (harvestObjectPresenterList.Count != 0)
			{
				foreach (HarvestObjectPresenter item in harvestObjectPresenterList)
				{
					if (item != null)
					{
						HarvestObjectModel harvestObjectModel = item.HarvestObjectModel;
						if (harvestObjectModel != null && harvestObjectModel.Uid == uid)
						{
							return item;
						}
					}
				}
				return null;
			}
			return null;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public HarvestObjectPresenter GetHarvestObjectPresenter(int siteId, int positionX, int positionZ)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter> harvestObjectPresenterList = _harvestObjectPresenterList;
			if (harvestObjectPresenterList.Count != 0)
			{
				foreach (HarvestObjectPresenter item in harvestObjectPresenterList)
				{
					if (item != null)
					{
						HarvestObjectModel harvestObjectModel = item.HarvestObjectModel;
						if (harvestObjectModel != null && harvestObjectModel.SiteId == siteId && harvestObjectModel.PositionX == positionX && harvestObjectModel.PositionZ == positionZ)
						{
							return item;
						}
					}
				}
				return null;
			}
			return null;
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.HarvestObjectPresenter> GetHarvestObjectPresenters()
		{
			return _readonlyHarvestObjectPresenterList;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public void AddHarvestObjectPresenter(HarvestObjectPresenter harvestObjectPresenter)
		{
			if (harvestObjectPresenter != null)
			{
				_harvestObjectPresenterList.Add(harvestObjectPresenter);
			}
		}

		public void RemoveHarvestObjectPresenter(HarvestObjectPresenter harvestObjectPresenter)
		{
			_harvestObjectPresenterList.Remove(harvestObjectPresenter);
		}

		public void RemoveAllHarvestObjectPresenter()
		{
			foreach (HarvestObjectPresenter harvestObjectPresenter in _harvestObjectPresenterList)
			{
				harvestObjectPresenter?.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter> harvestObjectPresenterList = _harvestObjectPresenterList;
			int count = harvestObjectPresenterList.Count;
			harvestObjectPresenterList.Clear();
		}

		public MysekaiDropItemModel GetMysekaiDropItemModel(MysekaiUniqueID uid)
		{
			return _mysekaiAreaDropModelList.Find((MysekaiDropItemModel x) => x.Uid == uid);
		}

		public void AddMysekaiDropItemModel(MysekaiDropItemModel mysekaiDropItemModel)
		{
			_mysekaiAreaDropModelList.Add(mysekaiDropItemModel);
		}

		public void RemoveMysekaiDropItemModels(HarvestObjectModel itemModel)
		{
			_mysekaiAreaDropModelList.RemoveAll((MysekaiDropItemModel x) =>
			{
				HarvestObjectModel harvestObjectModel = itemModel;
				return x.SiteId == harvestObjectModel.SiteId && x.PositionX == harvestObjectModel.PositionX && x.PositionZ == harvestObjectModel.PositionZ;
			});
		}

		public void RemoveAllDropItem()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> mysekaiAreaDropModelList = _mysekaiAreaDropModelList;
			int count = mysekaiAreaDropModelList.Count;
			mysekaiAreaDropModelList.Clear();
		}

		public void Dispose()
		{
			foreach (HarvestObjectPresenter harvestObjectPresenter in _harvestObjectPresenterList)
			{
				harvestObjectPresenter.Dispose();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter> harvestObjectPresenterList = _harvestObjectPresenterList;
			int count = harvestObjectPresenterList.Count;
			harvestObjectPresenterList.Clear();
			harvestObjectDataManager = null;
		}
	}
}
