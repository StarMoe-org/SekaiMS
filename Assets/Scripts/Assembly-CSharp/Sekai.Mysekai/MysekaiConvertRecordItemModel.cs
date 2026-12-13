using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertRecordItemModel : MysekaiConvertItemModelBase
	{
		private global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord _masterMysekaiConvertItemObtainMysekaiMusicRecord;

		public (string, string) ThumbnailAssetBundleName { get; }

		public global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType ObtainMysekaiMusicRecordType { get; }

		public MysekaiConvertRecordItemModel(global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem, global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord masterMysekaiConvertItemObtainMysekaiMusicRecord, int choiceId = 0)
			: base(masterMysekaiConvertItem)
		{
			if (masterMysekaiConvertItemObtainMysekaiMusicRecord != null)
			{
				_masterMysekaiConvertItemObtainMysekaiMusicRecord = masterMysekaiConvertItemObtainMysekaiMusicRecord;
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord masterMysekaiConvertItemObtainMysekaiMusicRecord2 = _masterMysekaiConvertItemObtainMysekaiMusicRecord;
				ChoiceId = choiceId;
				global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType mysekaiConvertItemObtainMysekaiMusicRecordType = (ObtainMysekaiMusicRecordType = masterMysekaiConvertItemObtainMysekaiMusicRecord2.ObtainMysekaiMusicRecordType);
				string key;
				if (mysekaiConvertItemObtainMysekaiMusicRecordType != global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.mysekai_music_record_category_choice)
				{
					if (mysekaiConvertItemObtainMysekaiMusicRecordType != global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.random)
					{
						throw new global::System.ArgumentOutOfRangeException(string.Format("{0} is not defined in {1}", mysekaiConvertItemObtainMysekaiMusicRecordType, "MysekaiConvertItemObtainMysekaiMusicRecordType"));
					}
					key = "WORD_CONVERT_ITEM_SURPLUS_RECORD_RANDOM";
				}
				else
				{
					key = "WORD_CONVERT_ITEM_SURPLUS_RECORD_CATEGORY_CHOICE";
				}
				ObtainedItemName = global::Sekai.WordingManager.Get(key);
				ObtainedItemDescription = GetObtainedItemDescription();
				mysekaiConvertItemObtainMysekaiMusicRecordType = ObtainMysekaiMusicRecordType;
				string item = mysekaiConvertItemObtainMysekaiMusicRecordType switch
				{
					global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.random => "record_randombox_all", 
					global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.mysekai_music_record_category_choice => $"record_randombox_{ChoiceId}", 
					_ => throw new global::System.ArgumentOutOfRangeException(string.Format("{0} is not defined in {1}", mysekaiConvertItemObtainMysekaiMusicRecordType, "MysekaiConvertItemObtainMysekaiMusicRecordType")), 
				};
				(string, string) tuple = default;
				ThumbnailAssetBundleName = ("mysekai/ui/mysekai_convert_furniture", item);
				Setup(1);
				return;
			}
			throw new global::System.ArgumentNullException("masterMysekaiConvertItemObtainMysekaiMusicRecord is null");
		}

		protected override string GetObtainedItemDescription()
		{
			try
			{
				global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType mysekaiConvertItemObtainMysekaiMusicRecordType = ObtainMysekaiMusicRecordType;
				return mysekaiConvertItemObtainMysekaiMusicRecordType switch
				{
					global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.random => global::Sekai.WordingManager.Get("MSG_CONVERT_RECORD_RANDOM_BOX_DESCRIPTION"), 
					global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.mysekai_music_record_category_choice => string.Format(global::Sekai.WordingManager.Get("MSG_CONVERT_RECORD_RANDOM_BOX_CHOICE_DESCRIPTION"), global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiMusicRecordCategories.First((global::Sekai.ApiData.MasterMysekaiMusicRecordCategory x) => x.id == ChoiceId).name), 
					_ => throw new global::System.ArgumentOutOfRangeException(string.Format("{0} is not defined in {1}", mysekaiConvertItemObtainMysekaiMusicRecordType, "MysekaiConvertItemObtainMysekaiMusicRecordType")), 
				};
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return string.Empty;
			}
		}

		public override void Setup(int convertCount)
		{
			base.Setup(convertCount);
			ObtainedItemQuantity = _masterMysekaiConvertItemObtainMysekaiMusicRecord.quantity * convertCount;
		}
	}
}
