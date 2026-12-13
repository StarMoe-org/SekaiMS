using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureInventoryFixtureSelectData
	{
		public object Obj;

		public int Index;

		public global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData Data;

		public global::UnityEngine.Vector2 ScrollPosition;

		public FixtureInventoryFixtureSelectData(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data, object obj, int index, global::UnityEngine.Vector2 scrollPosition)
		{
			Obj = obj;
			Data = data;
			Index = index;
			ScrollPosition = scrollPosition;
		}
	}
}
