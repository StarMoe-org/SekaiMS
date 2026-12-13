using System;

namespace Sekai.Mysekai.Multi
{
	[global::System.SerializableAttribute]
	public class AvatarInfoData
	{
		public int CostumeId;

		public int SkinColorId;

		public int AccessoryId;

		public int CoordinateId;

		public AvatarInfoData()
		{
		}

		public AvatarInfoData(global::Sekai.UserAvatar userAvatar)
		{
			if (userAvatar != null)
			{
				CostumeId = (((int?)userAvatar.avatarCostumeId).HasValue ? userAvatar.avatarCostumeId.Value : 0);
				SkinColorId = (((int?)userAvatar.avatarSkinColorId).HasValue ? userAvatar.avatarSkinColorId.Value : 0);
				AccessoryId = (((int?)userAvatar.avatarAccessoryId).HasValue ? userAvatar.avatarAccessoryId.Value : 0);
				CoordinateId = (((int?)userAvatar.avatarCoordinateId).HasValue ? userAvatar.avatarCoordinateId.Value : 0);
			}
		}
	}
}
