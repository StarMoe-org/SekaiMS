using System.Collections.Generic;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class LayoutedPutCostData
	{
		public const int ADJUST_COLOR_ID_VALUE = 1000000;

		private int _fixtureId;

		private int _colorId;

		private int _firstPutCost;

		private int _secondPutCost;

		private int _cost;

		private global::System.Collections.Generic.HashSet<string> _uniqueIDList;

		public int FixtureId => _fixtureId;

		public int ColorId => _colorId;

		public int PutCost => _cost;

		public global::System.Collections.Generic.HashSet<string> UniqueIDList => _uniqueIDList;

		public int LayoutedDataIndex => _fixtureId + _colorId * 1000000;

		public LayoutedPutCostData(int fixtureId, int colorId)
		{
			_fixtureId = fixtureId;
			_colorId = colorId;
			_uniqueIDList = new global::System.Collections.Generic.HashSet<string>();
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureId);
			if (masterFixture != null)
			{
				int firstPutCost = masterFixture.firstPutCost;
				int secondPutCost = masterFixture.secondPutCost;
				_firstPutCost = firstPutCost;
				_secondPutCost = secondPutCost;
			}
		}

		public void AddUniqueID(string uid)
		{
			bool flag = _uniqueIDList.Add(uid);
			CalculatePutCost();
		}

		public void RemoveUniqueID(string uid)
		{
			bool flag = _uniqueIDList.Remove(uid);
			CalculatePutCost();
		}

		private void CalculatePutCost()
		{
			int count = _uniqueIDList.Count;
			_cost = ((count >= 1) ? (_firstPutCost + _secondPutCost * (count + -1)) : 0);
		}
	}
}
