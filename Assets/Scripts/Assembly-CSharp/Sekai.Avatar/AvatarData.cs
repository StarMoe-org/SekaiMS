using System.Collections.Generic;
using CP;
using Sekai.Multiplay;
using Sekai.Mysekai.Multi;

namespace Sekai.Avatar
{
	public class AvatarData
	{
		public global::Sekai.MasterAvatarCostume MasterAvatarCostume { get; set; }

		public global::Sekai.MasterAvatarAccessory MasterAvatarAccessory { get; set; }

		public global::Sekai.MasterAvatarSkinColor MasterAvatarSkinColor { get; set; }

		public global::Sekai.MasterAvatarCoordinate MasterAvatarCoordinate { get; set; }

		public global::Sekai.MasterPenlight MasterPenlight { get; set; }

		public AvatarData(int avatarCostumeId, int avatarAccessoryId, int avatarSkinColorId, int avatarCoordinateId, int penlightId)
		{
			MasterAvatarCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(avatarCostumeId);
			MasterAvatarAccessory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(avatarAccessoryId);
			MasterAvatarSkinColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarSkinColor(avatarSkinColorId);
			MasterAvatarCoordinate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(avatarCoordinateId);
			MasterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(penlightId);
		}

		public AvatarData(global::Sekai.UserAvatar userAvatar, int penlightId)
		{
			MasterAvatarCostume = ((!((int?)userAvatar.avatarCostumeId).HasValue) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(userAvatar.avatarCostumeId.Value));
			MasterAvatarAccessory = ((!((int?)userAvatar.avatarAccessoryId).HasValue) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(userAvatar.avatarAccessoryId.Value));
			MasterAvatarSkinColor = ((!((int?)userAvatar.avatarSkinColorId).HasValue) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarSkinColor(userAvatar.avatarSkinColorId.Value));
			MasterAvatarCoordinate = ((!((int?)userAvatar.avatarCoordinateId).HasValue) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(userAvatar.avatarCoordinateId.Value));
			MasterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(penlightId);
		}

		public AvatarData(global::Sekai.Multiplay.VirtualLiveAvatarInfoData avatarInfo)
		{
			MasterAvatarCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(avatarInfo.CostumeId);
			MasterAvatarAccessory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(avatarInfo.AccessoryId);
			MasterAvatarSkinColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarSkinColor(avatarInfo.SkinColorId);
			MasterAvatarCoordinate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(avatarInfo.CoordinateId);
			MasterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(avatarInfo.PenlightId);
		}

		public AvatarData(Sekai.SuperVirtualLive.AvatarInfoData avatarInfo)
		{
			Build(avatarInfo);
		}

		public AvatarData(Sekai.Mysekai.Multi.AvatarInfoData avatarInfo)
		{
			Build(avatarInfo);
		}

		public void Build(Sekai.SuperVirtualLive.AvatarInfoData avatarInfo)
		{
			MasterAvatarCostume = ((avatarInfo.CostumeId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(avatarInfo.CostumeId));
			MasterAvatarAccessory = ((avatarInfo.AccessoryId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(avatarInfo.AccessoryId));
			MasterAvatarSkinColor = ((avatarInfo.SkinColorId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarSkinColor(avatarInfo.SkinColorId));
			MasterAvatarCoordinate = ((avatarInfo.CoordinateId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(avatarInfo.CoordinateId));
			MasterPenlight = ((avatarInfo.PenlightId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(avatarInfo.PenlightId));
		}

		public void Build(Sekai.Mysekai.Multi.AvatarInfoData avatarInfo)
		{
			MasterAvatarCostume = ((avatarInfo.CostumeId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(avatarInfo.CostumeId));
			MasterAvatarAccessory = ((avatarInfo.AccessoryId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(avatarInfo.AccessoryId));
			MasterAvatarSkinColor = ((avatarInfo.SkinColorId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarSkinColor(avatarInfo.SkinColorId));
			MasterAvatarCoordinate = ((avatarInfo.CoordinateId == 0) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(avatarInfo.CoordinateId));
		}

		private AvatarData()
		{
		}

		public global::System.Collections.Generic.List<string> GetAssetBundleNames()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate = MasterAvatarCoordinate;
			if (masterAvatarCoordinate != null)
			{
				list.Add(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(masterAvatarCoordinate.costumeAssetbundleName));
				list.Add(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(MasterAvatarCoordinate.accessoryAssetbundleName));
			}
			else
			{
				global::Sekai.MasterAvatarCostume masterAvatarCostume = MasterAvatarCostume;
				if (masterAvatarCostume != null)
				{
					list.Add(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(masterAvatarCostume.assetbundleName));
				}
				else
				{
					list.Add("default");
				}
				global::Sekai.MasterAvatarAccessory masterAvatarAccessory = MasterAvatarAccessory;
				if (masterAvatarAccessory != null)
				{
					list.Add(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(masterAvatarAccessory.assetbundleName));
				}
			}
			global::Sekai.MasterPenlight masterPenlight = MasterPenlight;
			if (masterPenlight != null)
			{
				list.Add(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(masterPenlight.assetbundleName));
			}
			return list;
		}

		public static AvatarData CreateDefaultAvatar()
		{
			AvatarData avatarData = new AvatarData();
			avatarData.MasterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(1);
			return avatarData;
		}

		public bool CheckSameData(AvatarData target)
		{
			if (this != target)
			{
				global::Sekai.MasterAvatarCostume masterAvatarCostume = MasterAvatarCostume;
				global::Sekai.MasterAvatarCostume masterAvatarCostume2 = target.MasterAvatarCostume;
				if (masterAvatarCostume != null != (masterAvatarCostume2 == null) && (masterAvatarCostume == null || masterAvatarCostume.id == masterAvatarCostume2.id))
				{
					global::Sekai.MasterAvatarAccessory masterAvatarAccessory = MasterAvatarAccessory;
					global::Sekai.MasterAvatarAccessory masterAvatarAccessory2 = target.MasterAvatarAccessory;
					if (masterAvatarAccessory != null != (masterAvatarAccessory2 == null) && (masterAvatarAccessory == null || masterAvatarAccessory.id == masterAvatarAccessory2.id))
					{
						global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate = MasterAvatarCoordinate;
						global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate2 = target.MasterAvatarCoordinate;
						if (masterAvatarCoordinate != null != (masterAvatarCoordinate2 == null) && (masterAvatarCoordinate == null || masterAvatarCoordinate.id == masterAvatarCoordinate2.id))
						{
							global::Sekai.MasterAvatarSkinColor masterAvatarSkinColor = MasterAvatarSkinColor;
							global::Sekai.MasterAvatarSkinColor masterAvatarSkinColor2 = target.MasterAvatarSkinColor;
							if (masterAvatarSkinColor != null != (masterAvatarSkinColor2 == null) && (masterAvatarSkinColor == null || masterAvatarSkinColor.id == masterAvatarSkinColor2.id))
							{
								global::Sekai.MasterPenlight masterPenlight = MasterPenlight;
								global::Sekai.MasterPenlight masterPenlight2 = target.MasterPenlight;
								if (masterPenlight != null != (masterPenlight2 == null))
								{
									if (masterPenlight == null)
									{
										return true;
									}
									if (masterPenlight.id == masterPenlight2.id)
									{
										return true;
									}
								}
							}
						}
					}
				}
				return false;
			}
			return true;
		}
	}
}
