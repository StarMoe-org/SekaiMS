using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBlueprintRandomBoxCategoryGroup : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_CATEGORY_COUNT_PER_ROW = 4;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup[] _layoutGroups;

		[global::UnityEngine.SerializeField]
		private MysekaiBlueprintRandomBoxCategoryCell _categoryCellPrefab;

		public void Setup(int choiceId = 0)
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
			global::Sekai.ApiData.MasterMysekaiFixtureMainGenre[] array = GetSurplusBlueprintChoices(choiceId).SelectMany((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenreList(x.mysekaiFixtureMainGenreGroupId)).ToArray();
			int num3 = array.Length;
			if (num3 < 1)
			{
				return;
			}
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				global::UnityEngine.UI.HorizontalLayoutGroup[] layoutGroups2 = _layoutGroups;
				if ((uint)(((ulong)num4 >> 2) & 0x3FFFFFFFL) >= (uint)layoutGroups2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				UnityEngine.Object.Instantiate(_categoryCellPrefab, layoutGroups2[(nuint)(((ulong)num4 >> 2) & 0x3FFFFFFFL)].transform).Setup(array[(nint)num4].assetbundleName, (MysekaiBlueprintRandomBoxCategoryCell.SizeType)(((num3 < 5) ? 1 : 0) & 1));
				if (num5 + 1 >= array.Length)
				{
					break;
				}
				num4++;
				num5++;
			}
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice> GetSurplusBlueprintChoices(int choiceId = 0)
		{
			int choiceId2 = choiceId;
			global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice[] masterMysekaiConvertItemObtainMysekaiBlueprintChoices = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices;
			return ((choiceId >= 1) ? masterMysekaiConvertItemObtainMysekaiBlueprintChoices.Where((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice x) => x.id == choiceId2) : masterMysekaiConvertItemObtainMysekaiBlueprintChoices).OrderBy((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice x) => x.mysekaiFixtureMainGenreGroupId);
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
