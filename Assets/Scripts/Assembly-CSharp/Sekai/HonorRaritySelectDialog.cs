using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai
{
	public class HonorRaritySelectDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform honorRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject honorCellPrefab;

		private HonorUtility.HonorGroupData data;

		private global::System.Collections.Generic.List<global::Sekai.HonorSettingCell> cellList;

		public HonorSettingCell SelectCell { get; private set; }

		public void Setup(HonorUtility.HonorGroupData data)
		{
			this.data = data;
			try
			{
				cellList = new global::System.Collections.Generic.List<global::Sekai.HonorSettingCell>();
				global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData> list = (from x in data.Honors
					orderby x.MasterData.seq descending, x.GetHonorRarity()
					select x).ToList();
				HonorUtility.ViewData viewData = list.LastOrDefault((HonorUtility.ViewData x) => x.UserData != null);
				if (viewData == null)
				{
					viewData = data.MainViewData;
				}
				global::System.Collections.Generic.List<global::Sekai.HonorUtility.ViewData>.Enumerator enumerator = list.GetEnumerator();
				float num = 0f;
				try
				{
					while (enumerator.MoveNext())
					{
						HonorUtility.ViewData current = enumerator.Current;
						MasterHonor masterData = current.MasterData;
						HonorSettingCell honorSettingCell = global::CP.GameObjectUtility.Instantiate<HonorSettingCell>(honorCellPrefab, honorRoot, masterData.id.ToString());
						honorSettingCell.Setup(data, current, current.EquipSlot);
						honorSettingCell.OnClick = OnSelectHonor;
						if (num <= 0f)
						{
							num = honorSettingCell.SizeY;
						}
						MasterHonor masterData2 = honorSettingCell.Data.MasterData;
						MasterHonor masterData3 = viewData.MasterData;
						if (masterData2.id == masterData3.id)
						{
							honorSettingCell.IsSelected = true;
							SelectCell = honorSettingCell;
						}
						cellList.Add(honorSettingCell);
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				int count = data.Honors.Count;
				global::UnityEngine.Transform transform = windowObject.transform;
				global::UnityEngine.Vector2 sizeDelta = (transform as global::UnityEngine.RectTransform).sizeDelta;
				((global::UnityEngine.RectTransform)transform).sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x,
					y = num * (float)((count & 1) + ((int)((uint)((count < 0) ? (count + 1) : count) >> 1 << 1) >> 1) + -1) + 463f
				};
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnSelectHonor(HonorSettingCell cell)
		{
			global::System.Collections.Generic.List<global::Sekai.HonorSettingCell> list = cellList;
			try
			{
				list.ForEach((HonorSettingCell x) =>
				{
					x.IsSelected = false;
				});
				cell.IsSelected = true;
				SelectCell = cell;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
