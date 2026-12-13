using System;
using System.Globalization;
using System.Linq;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public sealed class MysekaiMusicRecordModel : global::Sekai.MusicViewDataBase
	{
		private int? _MusicVocalId;

		public int? MusicVocalId
		{
			get
			{
				return _MusicVocalId;
			}
			private set
			{
				_MusicVocalId = value;
			}
		}

		public int? MusicAssetVariantId { get; private set; }

		public bool ExistsMultipleMusicVocals { get; private set; }

		public global::Sekai.MysekaiMusicTrackType MusicTrackType { get; private set; }

		public bool InPossession { get; private set; }

		public long ObtainedAt { get; private set; }

		public string RecordTitle => string.Format(global::Sekai.WordingManager.Get("WORD_FORMAT_RECORD_NAME"), MusicTitle);

		public string MusicTitle { get; private set; }

		public string MusicArtistName { get; private set; }

		public string MusicVocalName { get; private set; }

		public (string, string) JacketResourceInfo { get; private set; }

		public (string, string) BGMResourceInfo { get; private set; }

		public bool IsSoundTrack => MusicTrackType == global::Sekai.MysekaiMusicTrackType.music_sound_track;

		public int Seq { get; private set; }

		public string Pronunciation { get; private set; }

		public float FillerSec { get; private set; }

		public bool IsSettingBGM { get; set; }

		public bool IsMusicAssetVariant => ((int?)MusicAssetVariantId).HasValue;

		public MysekaiMusicRecordModel(int mysekaiMusicRecordId)
		{
			SetupMasterData(mysekaiMusicRecordId);
			SetupUserData();
		}

		public MysekaiMusicRecordModel(int mysekaiMusicRecordId, int vocalId)
		{
			int? num = null;
			_MusicVocalId = vocalId;
			SetupMasterData(mysekaiMusicRecordId);
			SetupUserData();
		}

		private void SetupMasterData(int mysekaiMusicRecordId)
		{
			global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(mysekaiMusicRecordId);
			if ((MusicTrackType = masterMysekaiMusicRecord.MusicTrackType) == global::Sekai.MysekaiMusicTrackType.music_sound_track)
			{
				SelectedId = mysekaiMusicRecordId;
				SetupMusicSoundtrack();
				return;
			}
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMysekaiMusicRecord.externalId);
			if (masterMusicAll != null && masterMusicAll.musicDifficulties != null)
			{
				MasterMusicAll = new global::Sekai.MasterMusicAllModel(masterMusicAll);
				SelectedId = MasterMusicAll.Id;
				SetupData(global::Sekai.MusicPlayType.solo, global::Sekai.LiveType.none, global::Sekai.ApplicationLocalSettings.LoadFromStorage().DefaultMusicType);
				SelectedId = mysekaiMusicRecordId;
				SetupMusic();
				return;
			}
			string text = $"楽曲が存在しないか↓。レコードの外部ID:{masterMysekaiMusicRecord.externalId} \n";
			int? num;
			if (masterMusicAll != null)
			{
				int id = masterMusicAll.id;
				num = null;
				num = id;
			}
			else
			{
				num = null;
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, text + $"楽曲難易度が存在しません。楽曲ID: {num}");
		}

		private void SetupMusic()
		{
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicId);
			if (masterMusicAll == null)
			{
				return;
			}
			global::Sekai.MasterMusicAllModel masterMusicAllModel = new global::Sekai.MasterMusicAllModel(masterMusicAll);
			MusicTitle = masterMusicAllModel.Music.Title;
			MusicArtistName = masterMusicAllModel.ArtistName;
			ExistsMultipleMusicVocals = masterMusicAllModel.ExistsMultipleMusicVocals;
			global::Sekai.MasterMusicVocalModel defaultMusicVocalModel = GetDefaultMusicVocalModel(masterMusicAllModel);
			if (defaultMusicVocalModel != null)
			{
				if (MusicTrackType != global::Sekai.MysekaiMusicTrackType.music_sound_track)
				{
					SetupMusicVocalInfo((!((int?)_MusicVocalId).HasValue) ? defaultMusicVocalModel.Id : ((int?)_MusicVocalId).GetValueOrDefault());
					bool flag = SetMasterMusicVocal((!((int?)_MusicVocalId).HasValue) ? defaultMusicVocalModel.Id : ((int?)_MusicVocalId).GetValueOrDefault());
				}
				Seq = masterMusicAllModel.Music.Seq;
				Pronunciation = masterMusicAllModel.Music.Pronunciation;
				FillerSec = masterMusicAllModel.Music.FillerSec;
			}
			else
			{
				global::CP.LogUtility.LogError($"デフォルトの楽曲ボーカルモデルの取得に失敗しました。楽曲ID: {masterMusicAllModel.Id}");
			}
		}

		private global::Sekai.MasterMusicVocalModel GetDefaultMusicVocalModel(global::Sekai.MasterMusicAllModel musicAllModel)
		{
			global::Sekai.MasterMusicVocalModel masterMusicVocalModel;
			try
			{
				if (musicAllModel.ExistsMultipleMusicVocals)
				{
					int vocalId = MysekaiRecordSettingDataList.GetOrCreateSettingDataList().GetOrCreateSettingData(SelectedId).VocalId;
					masterMusicVocalModel = musicAllModel.MusicVocals.FirstOrDefault((global::Sekai.MasterMusicVocalModel x) => x.Id == vocalId);
					if (masterMusicVocalModel == null)
					{
						masterMusicVocalModel = musicAllModel.MusicVocals.First();
					}
				}
				else
				{
					masterMusicVocalModel = musicAllModel.MusicVocals.First();
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				masterMusicVocalModel = null;
			}
			return masterMusicVocalModel;
		}

		public void SetupMusicVocalInfo(int vocalId)
		{
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicId);
			if (masterMusicAll == null)
			{
				return;
			}
			global::Sekai.MasterMusicAllModel masterMusicAllModel = new global::Sekai.MasterMusicAllModel(masterMusicAll);
			global::Sekai.MasterMusicVocalModel masterMusicVocalModel = masterMusicAllModel.MusicVocals.FirstOrDefault((global::Sekai.MasterMusicVocalModel x) => x.Id == vocalId);
			if (masterMusicVocalModel != null)
			{
				int value = vocalId;
				int? num = null;
				_MusicVocalId = value;
				MusicVocalName = global::Sekai.MusicUtility.GetVocalText(masterMusicVocalModel);
				string assetBundleName = masterMusicVocalModel.AssetBundleName;
				string liveMusicName = global::Sekai.AssetBundleNames.GetLiveMusicName(assetBundleName);
				(string, string) tuple = default;
				BGMResourceInfo = (liveMusicName, assetBundleName);
				JacketResourceInfo = global::Sekai.MusicUtility.GetJacketVariableResourceInfo(masterMusicAllModel.MasterMusicAll, ((int?)_MusicVocalId).Value);
				global::Sekai.MasterMusicAssetVariant masterMusicAssetVariant = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(vocalId, global::Sekai.MusicAssetType.jacket);
				int? num2;
				if (masterMusicAssetVariant != null)
				{
					int id = masterMusicAssetVariant.id;
					num2 = null;
					num2 = id;
				}
				else
				{
					num2 = null;
				}
				MusicAssetVariantId = num2;
			}
		}

		private void SetupMusicSoundtrack()
		{
			global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(SelectedId);
			if (masterMysekaiMusicRecord == null)
			{
				return;
			}
			global::Sekai.ApiData.MasterMusicSoundTrack masterMusicSoundTrack = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicSoundTrack(masterMysekaiMusicRecord.externalId);
			if (masterMusicSoundTrack != null)
			{
				MusicTitle = masterMusicSoundTrack.title;
				MusicArtistName = masterMusicSoundTrack.creator;
				string assetbundleName = masterMusicSoundTrack.assetbundleName;
				string assetbundleFileName = masterMusicSoundTrack.assetbundleFileName;
				(string, string) tuple = default;
				BGMResourceInfo = (assetbundleName, assetbundleFileName);
				Seq = masterMusicSoundTrack.seq;
				Pronunciation = masterMusicSoundTrack.pronunciation;
				global::Sekai.ApiData.MasterMusicSoundTrackCategory masterMusicSoundTrackCategory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicSoundTrackCategory(masterMusicSoundTrack.musicSoundTrackCategoryId);
				if (masterMusicSoundTrackCategory != null)
				{
					string mysekaiMusicRecordSoundtrackJacketName = global::Sekai.AssetBundleNames.GetMysekaiMusicRecordSoundtrackJacketName(masterMusicSoundTrackCategory.assetbundleName);
					string assetbundleName2 = masterMusicSoundTrackCategory.assetbundleName;
					(string, string) tuple2 = default;
					JacketResourceInfo = (mysekaiMusicRecordSoundtrackJacketName, assetbundleName2);
				}
				_MusicVocalId = null;
				ExistsMultipleMusicVocals = false;
				FillerSec = 0f;
			}
		}

		public void SetupUserData()
		{
			global::Sekai.ApiData.UserMysekaiMusicRecord[] userMysekaiMusicRecords = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMusicRecords;
			long num;
			if (userMysekaiMusicRecords != null)
			{
				global::Sekai.ApiData.UserMysekaiMusicRecord userMysekaiMusicRecord = userMysekaiMusicRecords.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMusicRecord x) => x.mysekaiMusicRecordId == SelectedId);
				InPossession = userMysekaiMusicRecord != null;
				num = userMysekaiMusicRecord?.obtainedAt ?? 0L;
			}
			else
			{
				InPossession = false;
				num = 0L;
			}
			ObtainedAt = num;
		}

		public bool ContainsWord(string word)
		{
			if (string.IsNullOrEmpty(word))
			{
				return false;
			}
			if (!MusicTitle.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
			{
				if (MusicArtistName.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth))
				{
					return true;
				}
				return MusicVocalName.RemoveSpace().ContainsOptions(word, global::System.Globalization.CompareOptions.IgnoreCase | global::System.Globalization.CompareOptions.IgnoreKanaType | global::System.Globalization.CompareOptions.IgnoreWidth);
			}
			return true;
		}
	}
}
