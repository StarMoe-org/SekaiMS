using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixturePenlightLayout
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

		[global::MessagePack.KeyAttribute("penlightId")]
		public int penlightId;

		public UserMysekaiCustomFixturePenlightLayout()
		{
		}

		public UserMysekaiCustomFixturePenlightLayout(global::Sekai.Mysekai.FixtureController target)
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
			penlightId = target.CustomData.ResourceId;
			mysekaiUniqueId = target.UId.ToString();
		}

		public UserMysekaiCustomFixturePenlightLayout Clone()
		{
			UserMysekaiCustomFixturePenlightLayout userMysekaiCustomFixturePenlightLayout = new UserMysekaiCustomFixturePenlightLayout();
			userMysekaiCustomFixturePenlightLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixturePenlightLayout.rotation = num;
			userMysekaiCustomFixturePenlightLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixturePenlightLayout.mysekaiUniqueId = mysekaiUniqueId;
			int num3 = ornamentRotation;
			int num4 = penlightId;
			userMysekaiCustomFixturePenlightLayout.ornamentRotation = num3;
			userMysekaiCustomFixturePenlightLayout.penlightId = num4;
			return userMysekaiCustomFixturePenlightLayout;
		}
	}
}
