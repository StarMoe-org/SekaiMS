using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMPlayerViewDataModel
	{
		public global::Sekai.MysekaiMusicTrackType MusicTrackType { get; }

		public string JacketAssetBundleName { get; }

		public string JacketAssetBundleFileName { get; }

		public global::Sekai.MusicInfoContent.ViewData MusicInfoContentViewData { get; }

		public bool IsSettingMusic { get; }

		public global::System.Action OnSwitchPlayStatus { get; }

		public bool IsAllowedToChangeVocal { get; }

		public global::System.Action OnChangeVocal { get; }

		public int MusicCollaborationId { get; }

		public global::Sekai.MasterMusicAllModel MasterMusicAll { get; }

		public MysekaiBGMPlayerViewDataModel(global::Sekai.MysekaiMusicTrackType musicTrackType, string jacketAssetBundleName, string jacketAssetBundleFileName, global::Sekai.MusicInfoContent.ViewData musicInfoContentViewData, bool isSettingMusic, global::System.Action onSwitchPlayStatus, bool isAllowedToChangeVocal, global::System.Action onChangeVocal, int musicCollaborationId, global::Sekai.MasterMusicAllModel masterMusicAll)
		{
			MusicTrackType = musicTrackType;
			JacketAssetBundleName = jacketAssetBundleName;
			JacketAssetBundleFileName = jacketAssetBundleFileName;
			MusicInfoContentViewData = musicInfoContentViewData;
			IsSettingMusic = isSettingMusic;
			OnSwitchPlayStatus = onSwitchPlayStatus;
			IsAllowedToChangeVocal = isAllowedToChangeVocal;
			OnChangeVocal = onChangeVocal;
			MasterMusicAll = masterMusicAll;
			MusicCollaborationId = musicCollaborationId;
		}
	}
}
