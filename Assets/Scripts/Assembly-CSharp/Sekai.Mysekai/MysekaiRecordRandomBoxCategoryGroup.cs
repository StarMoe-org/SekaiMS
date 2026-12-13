using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiRecordRandomBoxCategoryGroup : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_CATEGORY_COUNT_PER_ROW = 4;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup[] _layoutGroups;

		[global::UnityEngine.SerializeField]
		private MysekaiRecordRandomBoxCategoryCell _categoryCellPrefab;

		public void Setup(int categoryId = 0)
		{
			global::UnityEngine.UI.HorizontalLayoutGroup[] layoutGroups = _layoutGroups;
			if (layoutGroups.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					layoutGroups[(nint)num].transform.DestroyAllChildren();
					if (num2 + 1 >= layoutGroups.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.ApiData.MasterMysekaiMusicRecordCategory[] array = GetMysekaiMusicRecordCategories(categoryId).ToArray();
			int num3 = array.Length;
			if (num3 < 1)
			{
				return;
			}
			long num4 = 0L;
			while (true)
			{
				global::UnityEngine.UI.HorizontalLayoutGroup[] layoutGroups2 = _layoutGroups;
				if ((uint)(((ulong)num4 >> 2) & 0x3FFFFFFFL) >= (uint)layoutGroups2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MysekaiRecordRandomBoxCategoryCell mysekaiRecordRandomBoxCategoryCell = UnityEngine.Object.Instantiate(_categoryCellPrefab, layoutGroups2[(nuint)(((ulong)num4 >> 2) & 0x3FFFFFFFL)].transform);
				if ((uint)num4 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (mysekaiRecordRandomBoxCategoryCell is null)
				{
					throw new global::System.NullReferenceException();
				}
				mysekaiRecordRandomBoxCategoryCell.Setup(array[(nint)num4], (MysekaiRecordRandomBoxCategoryCell.SizeType)(((num3 < 5) ? 1 : 0) & 1));
				if (num4 + 1L >= array.Length)
				{
					break;
				}
				num4++;
			}
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory> GetMysekaiMusicRecordCategories(int categoryId = 0)
		{
			int categoryId2 = categoryId;
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory> source = MysekaiConvertUtility.GetValidMusicRecordCategories();
			if (categoryId >= 1)
			{
				source = source.Where((global::Sekai.ApiData.MasterMysekaiMusicRecordCategory x) => x.id == categoryId2);
			}
			return source.OrderBy((global::Sekai.ApiData.MasterMysekaiMusicRecordCategory x) => x.seq);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
