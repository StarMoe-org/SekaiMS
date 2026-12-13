using System;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiItemModel
	{
		private global::Sekai.ApiData.MasterMysekaiItem MasterMysekaiItem { get; }

		private global::Sekai.ApiData.UserMysekaiItem UserMysekaiItem { get; set; }

		public int MysekaiItemId { get; }

		public string ItemName { get; }

		public string Description { get; }

		public global::Sekai.MysekaiItemType MysekaiItemType { get; }

		public string IconAssetBundleName { get; }

		public global::Sekai.UserResource UserResource { get; private set; }

		public int Quantity { get; private set; }

		public bool InPossession { get; private set; }

		public global::System.DateTime LastObtainedAt { get; private set; }

		public MysekaiItemModel(global::Sekai.MysekaiItemType mysekaiItemType)
		{
			MasterMysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItems().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiItem x) => x.MysekaiItemType == mysekaiItemType);
			global::Sekai.ApiData.MasterMysekaiItem masterMysekaiItem = MasterMysekaiItem;
			if (masterMysekaiItem != null)
			{
				MysekaiItemId = masterMysekaiItem.id;
				ItemName = masterMysekaiItem.name;
				Description = MasterMysekaiItem.description;
				global::Sekai.ApiData.MasterMysekaiItem masterMysekaiItem2 = MasterMysekaiItem;
				MysekaiItemType = masterMysekaiItem2.MysekaiItemType;
				IconAssetBundleName = masterMysekaiItem2.iconAssetbundleName;
				SetupUserData();
			}
		}

		public MysekaiItemModel(int mysekaiItemId)
		{
			MysekaiItemId = mysekaiItemId;
			MasterMysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(mysekaiItemId);
			ItemName = MasterMysekaiItem.name;
			Description = MasterMysekaiItem.description;
			global::Sekai.ApiData.MasterMysekaiItem masterMysekaiItem = MasterMysekaiItem;
			MysekaiItemType = masterMysekaiItem.MysekaiItemType;
			IconAssetBundleName = masterMysekaiItem.iconAssetbundleName;
			SetupUserData();
		}

		public void SetupUserData()
		{
			UserMysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems?.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem x) => x.mysekaiItemId == MysekaiItemId);
			int num = (Quantity = UserMysekaiItem?.quantity ?? 0);
			InPossession = num > 0;
			UserResource = new global::Sekai.UserResource(MasterMysekaiItem, num);
			global::Sekai.ApiData.UserMysekaiItem userMysekaiItem = UserMysekaiItem;
			LastObtainedAt = ((userMysekaiItem == null) ? default(global::System.DateTime) : global::Sekai.TimeUtility.TimestampToDateTime(userMysekaiItem.lastObtainedAt));
		}
	}
}
