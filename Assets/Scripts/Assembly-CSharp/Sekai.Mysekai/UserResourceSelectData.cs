using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class UserResourceSelectData
	{
		public int Index { get; }

		public global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData Data { get; }

		public global::UnityEngine.Vector2 ScrollPosition { get; }

		public UserResourceSelectData(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data, int index, global::UnityEngine.Vector2 scrollPosition)
		{
			Data = data;
			Index = index;
			ScrollPosition = scrollPosition;
		}
	}
}
