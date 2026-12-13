using System.Collections.Generic;
using CP;

namespace Sekai.Mysekai
{
	public class HarvestSiteModel : MysekaiSiteModel
	{
		private bool _needHarvestRespawn;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter> _harvestObjects = new global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.HarvestObjectPresenter> HarvestObjects => _harvestObjects;

		public bool NeedHarvestRespawn => _needHarvestRespawn;

		public void AddHarvestObject(HarvestObjectPresenter harvestObject)
		{
			if (!_harvestObjects.Contains(harvestObject))
			{
				_harvestObjects.Add(harvestObject);
			}
		}

		public void RemoveHarvestObject(HarvestObjectPresenter harvestObject)
		{
			if (_harvestObjects.Contains(harvestObject))
			{
				_harvestObjects.Remove(harvestObject);
			}
		}

		public void ClearHarvestObjects()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.HarvestObjectPresenter> harvestObjects = _harvestObjects;
			int count = harvestObjects.Count;
			harvestObjects.Clear();
		}

		public void SetHarvestRespawn(bool isRespawn)
		{
			if (isRespawn)
			{
				if (!_harvestObjects.Any())
				{
					_needHarvestRespawn = isRespawn;
				}
				else
				{
					global::CP.LogUtility.LogError($"NeedHarvestRespawnは採取オブジェクトを全て削除した状態でしかTrueにできません。 現在の採取オブジェクト数: {_harvestObjects.Count}");
				}
			}
			else
			{
				_needHarvestRespawn = isRespawn;
			}
		}
	}
}
