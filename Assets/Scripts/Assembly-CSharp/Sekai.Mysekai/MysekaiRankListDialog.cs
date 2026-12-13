using System.Collections.Generic;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiRankListDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cellRoot;

		[global::UnityEngine.SerializeField]
		private MysekaiRankReleaseCellGroup _rankReleaseCellGroupPrefab;

		public void Setup()
		{
			_cellRoot.DestroyAllChildren();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MysekaiReleaseConditionType[]> dictionary = MysekaiRankUtility.CreateMysekaiRankReleaseDataList();
			if (dictionary.IsNullOrEmpty())
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MysekaiReleaseConditionType[]> item in dictionary)
			{
				CreateCellGroupIfNeeded(item.Key, item.Value);
			}
		}

		private void CreateCellGroupIfNeeded(int rankLevel, global::Sekai.MysekaiReleaseConditionType[] releaseConditionTypes)
		{
			if (releaseConditionTypes.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MysekaiReleaseConditionType> list = new global::System.Collections.Generic.List<global::Sekai.MysekaiReleaseConditionType>();
			if (releaseConditionTypes.Length >= 1)
			{
				long num = 0L;
				bool flag = false;
				while (true)
				{
					global::Sekai.MysekaiReleaseConditionType mysekaiReleaseConditionType = releaseConditionTypes[(nint)num];
					if (mysekaiReleaseConditionType == global::Sekai.MysekaiReleaseConditionType.mysekai_fixture_release_put_limit)
					{
						if (!flag)
						{
							list.Add(global::Sekai.MysekaiReleaseConditionType.mysekai_fixture_release_put_limit);
						}
						flag = true;
					}
					else
					{
						list.Add(mysekaiReleaseConditionType);
					}
					if (num + 1L >= releaseConditionTypes.Length)
					{
						break;
					}
					num++;
				}
			}
			global::Sekai.MysekaiReleaseConditionType[] releaseConditionTypes2 = list.ToArray();
			global::UnityEngine.Object.Instantiate(_rankReleaseCellGroupPrefab, _cellRoot).Setup(rankLevel, releaseConditionTypes2);
		}
	}
}
