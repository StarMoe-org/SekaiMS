using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiRankReleaseCellGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _getObject;

		[global::UnityEngine.SerializeField]
		private MysekaiRankReleaseCell _cellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cellRoot;

		public void Setup(int rankLevel, global::System.Collections.Generic.IEnumerable<global::Sekai.MysekaiReleaseConditionType> releaseConditionTypes)
		{
			_getObject.SetActive(MysekaiUtility.GetMysekaiRank() >= rankLevel);
			_titleText.SetText(global::Sekai.WordingManager.Get("WORD_MYSEKAI_RANK") + (int)rankLevel);
			_cellRoot.DestroyAllChildren();
			foreach (global::Sekai.MysekaiReleaseConditionType releaseConditionType in releaseConditionTypes)
			{
				CreateCell(releaseConditionType);
			}
		}

		private void CreateCell(global::Sekai.MysekaiReleaseConditionType releaseConditionType)
		{
			MysekaiRankReleaseCell mysekaiRankReleaseCell = global::UnityEngine.Object.Instantiate(_cellPrefab, _cellRoot);
			string assetBundleName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiReleaseConditionIcon(releaseConditionType)?.assetbundleName;
			string mysekaiRankReleaseWord = MysekaiRankUtility.GetMysekaiRankReleaseWord(releaseConditionType);
			mysekaiRankReleaseCell.Setup(new MysekaiRankReleaseCell.CellData
			{
				AssetBundleName = assetBundleName,
				Description = mysekaiRankReleaseWord
			});
		}
	}
}
