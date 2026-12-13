using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectListCellCommonData
	{
		public int RecordId { get; }

		public string Title { get; }

		public global::Sekai.MysekaiMusicTrackType MusicTrackType { get; }

		public string ThumbnailAssetBundleName { get; }

		public string ThumbnailFileName { get; }

		public bool IsPlaying { get; }

		public bool IsSelected { get; }

		public bool ShouldShowJacket { get; }

		public bool ShowsInSetting
		{
			get
			{
				if (IsPlaying)
				{
					return IsSelected;
				}
				return false;
			}
		}

		public global::System.Action<int> OnSelected { get; }

		public MysekaiBGMSelectListCellCommonData(int recordId, string title, global::Sekai.MysekaiMusicTrackType musicTrackType, string thumbnailAssetBundleName, string thumbnailFileName, bool isPlaying, bool isSelected, bool shouldShowJacket, global::System.Action<int> onSelected)
		{
			RecordId = recordId;
			Title = title;
			MusicTrackType = musicTrackType;
			ThumbnailAssetBundleName = thumbnailAssetBundleName;
			ThumbnailFileName = thumbnailFileName;
			OnSelected = onSelected;
			IsPlaying = isPlaying;
			IsSelected = isSelected;
			ShouldShowJacket = shouldShowJacket;
		}
	}
}
