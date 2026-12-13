using System;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSkinModel
	{
		public int MysekaiGateSkinId { get; }

		public string GateSkinName { get; }

		public global::Sekai.UnitType UnitType { get; }

		public string AssetBundleName { get; }

		public bool IsReleased { get; private set; }

		public bool IsAbleToRelease { get; private set; }

		public MysekaiGateMaterialGroupModel[] MaterialGroupModels { get; private set; }

		public MysekaiGateSkinModel(global::Sekai.ApiData.MasterMysekaiGate masterMysekaiGate)
		{
			MysekaiGateSkinId = 0;
			GateSkinName = masterMysekaiGate.name;
			UnitType = masterMysekaiGate.UnitType;
			AssetBundleName = masterMysekaiGate.assetbundleName;
			IsReleased = true;
			IsAbleToRelease = false;
		}

		public MysekaiGateSkinModel(int mysekaiGateSkinId)
		{
			MysekaiGateSkinId = mysekaiGateSkinId;
			global::Sekai.ApiData.MasterMysekaiGateSkin mysekaiGateSkin = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateSkin(MysekaiGateSkinId);
			object obj = mysekaiGateSkin.GateSkinType switch
			{
				global::Sekai.MysekaiGateSkinType.common => (object)global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateCommonSkin(mysekaiGateSkin.mysekaiGateSkinTypeId), 
				global::Sekai.MysekaiGateSkinType.unit => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateUnitSkin(mysekaiGateSkin.mysekaiGateSkinTypeId), 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
			GateSkinName = ((global::Sekai.ApiData.IMasterMysekaiGateSkin)obj).Name;
			UnitType = ((global::Sekai.ApiData.IMasterMysekaiGateSkin)obj).Unit;
			AssetBundleName = ((global::Sekai.ApiData.IMasterMysekaiGateSkin)obj).AssetBundleName;
			SetupUserData();
		}

		public void SetupUserData()
		{
			global::Sekai.ApiData.MasterMysekaiGateSkin mysekaiGateSkin = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiGateSkin(MysekaiGateSkinId);
			if (mysekaiGateSkin == null)
			{
				return;
			}
			int mysekaiGateMaterialGroupId = mysekaiGateSkin.mysekaiGateMaterialGroupId;
			MaterialGroupModels = (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiGateMaterialGroups(mysekaiGateMaterialGroupId)
				select new MysekaiGateMaterialGroupModel(x.id)).ToArray();
			bool flag = (IsReleased = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGateSkin.mysekaiGateSkinIds.Contains(MysekaiGateSkinId));
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				flag2 = MaterialGroupModels.All((MysekaiGateMaterialGroupModel x) => x.IsMeetRequiredCount);
				if (this == null || flag)
				{
					throw new global::System.NullReferenceException();
				}
			}
			IsAbleToRelease = flag2;
		}
	}
}
