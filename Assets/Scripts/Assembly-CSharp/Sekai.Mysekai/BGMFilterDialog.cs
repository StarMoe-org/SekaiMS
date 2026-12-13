using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BGMFilterDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _musicFilterGroup;

		[global::UnityEngine.SerializeField]
		private BGMVocalCharacterContent _characterFilterContent;

		private BGMFilterData _filterData;

		public void Setup()
		{
			BGMFilterData bGMFilterData = global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiBGMFilterData;
			if (bGMFilterData == null)
			{
				bGMFilterData = new BGMFilterData();
			}
			_filterData = bGMFilterData;
			BGMFilterData filterData = _filterData;
			_musicFilterGroup.SelectedIndex = (int)(filterData?.MusicSelectMusicFilterType ?? global::Sekai.MusicSelectMusicFilterType.None);
			_musicFilterGroup.OnSelectedIndexChanged = OnMusicFilterSelectedIndexChanged;
			BGMVocalCharacterContent characterFilterContent = _characterFilterContent;
			int[] array = _filterData?.UnCheckedCharacterIds;
			if (array == null)
			{
				array = global::System.Array.Empty<int>();
			}
			int[] enableCharacterIds = global::Sekai.CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(array);
			BGMFilterData filterData2 = _filterData;
			characterFilterContent.Setup(enableCharacterIds, null, filterData2 == null || filterData2.VirtualSingerOutSide);
			_characterFilterContent.SetCheckValueByToggleEnabled();
		}

		private void OnMusicFilterSelectedIndexChanged(int index)
		{
			_filterData.MusicSelectMusicFilterType = (global::Sekai.MusicSelectMusicFilterType)index;
		}

		protected override void OnClickOK()
		{
			BGMVocalCharacterContent characterFilterContent = _characterFilterContent;
			_filterData.UnCheckedCharacterIds = characterFilterContent.GetUnCheckedIds();
			BGMVocalCharacterContent characterFilterContent2 = _characterFilterContent;
			_filterData.VirtualSingerOutSide = characterFilterContent2.GetOtherChecked();
			BGMFilterData.SaveToStorage(_filterData);
			base.OnClickOK();
		}
	}
}
