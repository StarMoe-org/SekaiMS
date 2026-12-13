using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixtureHonorLayout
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

		[global::MessagePack.KeyAttribute("honorId")]
		public int honorId;

		[global::MessagePack.KeyAttribute("isFullSize")]
		public bool isFullSize;

		[global::MessagePack.KeyAttribute("honorBackgroundId")]
		public int? honorBackgroundId;

		[global::MessagePack.KeyAttribute("honorWordId")]
		public int? honorWordId;

		public UserMysekaiCustomFixtureHonorLayout()
		{
		}

		public UserMysekaiCustomFixtureHonorLayout(global::Sekai.Mysekai.FixtureController target)
		{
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
			honorId = target.CustomData.ResourceId;
			isFullSize = target.CustomData.IsFullSize;
			int? num4;
			if (target.CustomData.HonorBackgroundId >= 1)
			{
				int value = target.CustomData.HonorBackgroundId;
				num4 = null;
				num4 = value;
			}
			else
			{
				num4 = null;
			}
			honorBackgroundId = num4;
			int? num5;
			if (target.CustomData.HonorWordId >= 1)
			{
				int value2 = target.CustomData.HonorWordId;
				num5 = null;
				num5 = value2;
			}
			else
			{
				num5 = null;
			}
			honorWordId = num5;
			mysekaiUniqueId = target.UId.ToString();
		}

		public UserMysekaiCustomFixtureHonorLayout Clone()
		{
			UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout = new UserMysekaiCustomFixtureHonorLayout();
			userMysekaiCustomFixtureHonorLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixtureHonorLayout.rotation = num;
			userMysekaiCustomFixtureHonorLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixtureHonorLayout.mysekaiUniqueId = mysekaiUniqueId;
			int num3 = ornamentRotation;
			int num4 = honorId;
			userMysekaiCustomFixtureHonorLayout.ornamentRotation = num3;
			userMysekaiCustomFixtureHonorLayout.honorId = num4;
			userMysekaiCustomFixtureHonorLayout.isFullSize = isFullSize;
			userMysekaiCustomFixtureHonorLayout.honorBackgroundId = honorBackgroundId;
			userMysekaiCustomFixtureHonorLayout.honorWordId = honorWordId;
			return userMysekaiCustomFixtureHonorLayout;
		}
	}
}
