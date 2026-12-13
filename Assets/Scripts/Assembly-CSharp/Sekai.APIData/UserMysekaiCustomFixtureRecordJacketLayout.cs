using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixtureRecordJacketLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureId")]
		public int mysekaiCustomFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		[global::MessagePack.KeyAttribute("mysekaiMusicRecordId")]
		public int mysekaiMusicRecordId;

		[global::MessagePack.KeyAttribute("musicAssetVariantId")]
		public int? musicAssetVariantId;

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static UserMysekaiCustomFixtureRecordJacketLayout CreateUserMysekaiRecordJacketLayout(global::Sekai.Mysekai.FixtureController target)
		{
			int? num = target.CustomData.MusicAssetVariantId;
			UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout;
			object arg;
			object arg2;
			string format;
			if (num.HasValue)
			{
				global::Sekai.MasterMusicAssetVariant masterMusicVariant = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(num);
				if (masterMusicVariant != null)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterMusicAll> masterMusicAllMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAllMap();
					if (masterMusicAllMap != null)
					{
						global::Sekai.MasterMusicAll masterMusicAll = masterMusicAllMap.Values.FirstOrDefault((global::Sekai.MasterMusicAll musicAll) => musicAll.musicVocals.Any((global::Sekai.MasterMusicVocal vocal) =>
						{
							global::Sekai.MasterMusicAssetVariant masterMusicAssetVariant = masterMusicVariant;
							return vocal.id == masterMusicAssetVariant.musicVocalId;
						}));
						if (masterMusicAll != null)
						{
							global::Sekai.MasterMusic music = masterMusicAll.music;
							if (music != null)
							{
								MasterMysekaiMusicRecord masterMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(music.id, global::Sekai.MysekaiMusicTrackType.music);
								if (masterMysekaiMusicRecord != null)
								{
									userMysekaiCustomFixtureRecordJacketLayout = new UserMysekaiCustomFixtureRecordJacketLayout();
									userMysekaiCustomFixtureRecordJacketLayout.position = global::Sekai.Mysekai.FieldUtility.ConvertPositionToWallPosition(target.LayoutData.LayoutType, target.GetGridPosition()).ToUserMysekaiFixturePosition();
									userMysekaiCustomFixtureRecordJacketLayout.rotation = global::Sekai.Mysekai.MysekaiFixtureUtility.DirectionToRotation(target.FixtureDirection);
									userMysekaiCustomFixtureRecordJacketLayout.mysekaiCustomFixtureId = target.CustomData.CustomFixtureId;
									userMysekaiCustomFixtureRecordJacketLayout.mysekaiMusicRecordId = masterMysekaiMusicRecord.id;
									goto IL_03dc;
								}
								arg = music.id;
								arg2 = num;
								format = "楽曲のID({0})にマッチする楽曲マスタが見つからなかったため、レコードジャケット情報が作成できませんでした musicAssetVariantId={1}";
								goto IL_02bf;
							}
						}
						arg = masterMusicVariant.musicVocalId;
						arg2 = num;
						format = "ボーカルID({0})にマッチする楽曲マスタが見つからなかったため、レコードジャケット情報が作成できませんでした musicAssetVariantId={1}";
						goto IL_02bf;
					}
					userMysekaiCustomFixtureRecordJacketLayout = null;
				}
				else
				{
					userMysekaiCustomFixtureRecordJacketLayout = null;
				}
				return userMysekaiCustomFixtureRecordJacketLayout;
			}
			userMysekaiCustomFixtureRecordJacketLayout = new UserMysekaiCustomFixtureRecordJacketLayout();
			userMysekaiCustomFixtureRecordJacketLayout.position = global::Sekai.Mysekai.FieldUtility.ConvertPositionToWallPosition(target.LayoutData.LayoutType, target.GetGridPosition()).ToUserMysekaiFixturePosition();
			userMysekaiCustomFixtureRecordJacketLayout.rotation = global::Sekai.Mysekai.MysekaiFixtureUtility.DirectionToRotation(target.FixtureDirection);
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiCustomFixtureId = target.CustomData.CustomFixtureId;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiMusicRecordId = target.CustomData.ResourceId;
			IL_03dc:
			userMysekaiCustomFixtureRecordJacketLayout.musicAssetVariantId = target.CustomData.MusicAssetVariantId;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiUniqueId = target.UId.ToString();
			return userMysekaiCustomFixtureRecordJacketLayout;
			IL_02bf:
			global::CP.LogUtility.LogError(string.Format(format, arg, arg2));
			userMysekaiCustomFixtureRecordJacketLayout = null;
			return userMysekaiCustomFixtureRecordJacketLayout;
		}

		public UserMysekaiCustomFixtureRecordJacketLayout Clone()
		{
			UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout = new UserMysekaiCustomFixtureRecordJacketLayout();
			userMysekaiCustomFixtureRecordJacketLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixtureRecordJacketLayout.rotation = num;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiUniqueId = mysekaiUniqueId;
			userMysekaiCustomFixtureRecordJacketLayout.mysekaiMusicRecordId = mysekaiMusicRecordId;
			userMysekaiCustomFixtureRecordJacketLayout.musicAssetVariantId = musicAssetVariantId;
			return userMysekaiCustomFixtureRecordJacketLayout;
		}
	}
}
