using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiFixtureTagUtility
	{
		public static void ShowMysekaiFixtureSearchDialog(global::System.Action onApplyFilter, bool isShowNotCreatedFilter, MysekaiFixtureFilteredData.SearchTargetType type)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiFixtureSearchDialog>(global::Sekai.DialogType.MysekaiFixtureSearchDialog, string.Empty, "WORD_DECIDE", "WORD_CANCEL", null, null, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Medium).Setup(onApplyFilter, isShowNotCreatedFilter, type);
		}

		public static global::Sekai.UI.UIPartsHashTagViewModel[] CreateHashTagViewModels(global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiFixtureTag> masterMysekaiFixtureTags, int[] selectedTagIds, global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> onSelect)
		{
			return masterMysekaiFixtureTags.Select((global::Sekai.ApiData.MasterMysekaiFixtureTag x) => new global::Sekai.UI.UIPartsHashTagViewModel(x, selectedTagIds?.Contains(x.id) ?? false, onSelect)).ToArray();
		}

		public static global::Sekai.UI.UIPartsHashTagViewModel CreateHashTagViewModel(int tagId, bool isHighlighted, global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> onSelect)
		{
			return new global::Sekai.UI.UIPartsHashTagViewModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTag(tagId), isHighlighted, onSelect);
		}

		public static global::Sekai.UI.UIPartsHashTagViewModel[] CreateHashTagViewModel(int[] tagId, bool isHighlighted, global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> onSelect)
		{
			if (tagId.IsNullOrEmpty())
			{
				return global::System.Array.Empty<global::Sekai.UI.UIPartsHashTagViewModel>();
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTags?.Where((global::Sekai.ApiData.MasterMysekaiFixtureTag x) => tagId.Contains(x.id)).ToArray()?.Select((global::Sekai.ApiData.MasterMysekaiFixtureTag x) => new global::Sekai.UI.UIPartsHashTagViewModel(x, isHighlighted, onSelect)).ToArray();
		}

		public static global::Sekai.UI.UIPartsHashTagViewModel[] CreateHashTagViewModels(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture, int[] selectedTagIds, global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> onSelect)
		{
			return masterMysekaiFixture?.FixtureTagIds?.Select((int x) => CreateHashTagViewModel(x, selectedTagIds?.Contains(x) ?? false, onSelect)).ToArray();
		}

		public static global::Sekai.UI.UIPartsHashTagViewModel[] CreateHashTagViewModels(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture)
		{
			return masterMysekaiFixture?.FixtureTagIds?.Select((int x) => CreateHashTagViewModel(x, isHighlighted: false, null)).ToArray();
		}

		public static global::Sekai.ApiData.MasterMysekaiFixtureTag[] GetMasterMysekaiFixtureTags(string word)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTags.Where((global::Sekai.ApiData.MasterMysekaiFixtureTag x) => ContainsWord(x, word)).ToArray();
		}

		private static bool ContainsWord(global::Sekai.ApiData.MasterMysekaiFixtureTag masterMysekaiFixtureTag, string word)
		{
			if (!string.IsNullOrEmpty(word))
			{
				if (masterMysekaiFixtureTag.name.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				return masterMysekaiFixtureTag.pronunciation.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth);
			}
			return true;
		}
	}
}
