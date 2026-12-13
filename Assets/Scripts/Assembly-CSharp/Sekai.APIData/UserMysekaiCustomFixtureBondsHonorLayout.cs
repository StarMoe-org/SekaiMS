using System;
using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixtureBondsHonorLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureId")]
		public int mysekaiCustomFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		[global::MessagePack.KeyAttribute("ornamentRotation")]
		public int ornamentRotation;

		[global::MessagePack.KeyAttribute("bondsHonorId")]
		public int bondsHonorId;

		[global::MessagePack.KeyAttribute("isFullSize")]
		public bool isFullSize;

		[global::MessagePack.KeyAttribute("bondsHonorWordId")]
		public int bondsHonorWordId;

		[global::MessagePack.KeyAttribute("isInverse")]
		public bool isInverse;

		[global::MessagePack.KeyAttribute("isUnitVirtualSinger")]
		public bool isUnitVirtualSinger;

		public UserMysekaiCustomFixtureBondsHonorLayout()
		{
		}

		public UserMysekaiCustomFixtureBondsHonorLayout(global::Sekai.Mysekai.FixtureController target)
		{
			if (target != null)
			{
				if (target.CustomFixtureAttachBondsHonorData == null)
				{
					throw new global::System.ArgumentNullException("targetまたはCustomFixtureAttachBondsHonorDataがnullです");
				}
				position = global::Sekai.Mysekai.FieldUtility.ConvertPositionToWallPosition(target.LayoutData.LayoutType, target.GetGridPosition()).ToUserMysekaiFixturePosition();
				rotation = global::Sekai.Mysekai.MysekaiFixtureUtility.DirectionToRotation(target.FixtureDirection);
				mysekaiCustomFixtureId = target.CustomData.CustomFixtureId;
				float num = target.CustomData.Rotation;
				int num2;
				if (num == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = num;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				ornamentRotation = num2;
				global::Sekai.Mysekai.CustomFixtureAttachBondsHonorData customFixtureAttachBondsHonorData = target.CustomFixtureAttachBondsHonorData;
				bondsHonorId = customFixtureAttachBondsHonorData.BondsHonorId;
				bondsHonorWordId = customFixtureAttachBondsHonorData.BondsHonorWordId;
				isInverse = customFixtureAttachBondsHonorData.IsInverse;
				isUnitVirtualSinger = customFixtureAttachBondsHonorData.IsUnitVirtualSinger;
				isFullSize = target.CustomData.IsFullSize;
				mysekaiUniqueId = target.UId.ToString();
				return;
			}
			throw new global::System.ArgumentNullException("targetまたはCustomFixtureAttachBondsHonorDataがnullです");
		}

		public UserMysekaiCustomFixtureBondsHonorLayout Clone()
		{
			UserMysekaiCustomFixtureBondsHonorLayout userMysekaiCustomFixtureBondsHonorLayout = new UserMysekaiCustomFixtureBondsHonorLayout();
			userMysekaiCustomFixtureBondsHonorLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixtureBondsHonorLayout.rotation = num;
			userMysekaiCustomFixtureBondsHonorLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixtureBondsHonorLayout.mysekaiUniqueId = mysekaiUniqueId;
			int num3 = ornamentRotation;
			int num4 = bondsHonorId;
			userMysekaiCustomFixtureBondsHonorLayout.ornamentRotation = num3;
			userMysekaiCustomFixtureBondsHonorLayout.bondsHonorId = num4;
			userMysekaiCustomFixtureBondsHonorLayout.isFullSize = isFullSize;
			userMysekaiCustomFixtureBondsHonorLayout.bondsHonorWordId = bondsHonorWordId;
			userMysekaiCustomFixtureBondsHonorLayout.isInverse = isInverse;
			userMysekaiCustomFixtureBondsHonorLayout.isUnitVirtualSinger = isUnitVirtualSinger;
			return userMysekaiCustomFixtureBondsHonorLayout;
		}
	}
}
