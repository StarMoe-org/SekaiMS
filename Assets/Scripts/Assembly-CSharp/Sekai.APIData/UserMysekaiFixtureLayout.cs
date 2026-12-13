using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiFixtureLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("textureId")]
		public int textureId;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		public UserMysekaiFixtureLayout()
		{
		}

		public UserMysekaiFixtureLayout(global::Sekai.Mysekai.FixtureController target)
		{
			position = global::Sekai.Mysekai.FieldUtility.ConvertPositionToWallPosition(target.LayoutData.LayoutType, target.GetGridPosition()).ToUserMysekaiFixturePosition();
			mysekaiFixtureId = target.FixtureId;
			rotation = global::Sekai.Mysekai.MysekaiFixtureUtility.DirectionToRotation(target.FixtureDirection);
			textureId = target.ColorId;
			mysekaiUniqueId = target.UId.ToString();
		}

		public UserMysekaiFixtureLayout Clone()
		{
			UserMysekaiFixtureLayout userMysekaiFixtureLayout = new UserMysekaiFixtureLayout();
			userMysekaiFixtureLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiFixtureId;
			userMysekaiFixtureLayout.rotation = num;
			userMysekaiFixtureLayout.mysekaiFixtureId = num2;
			userMysekaiFixtureLayout.textureId = textureId;
			userMysekaiFixtureLayout.mysekaiUniqueId = mysekaiUniqueId;
			return userMysekaiFixtureLayout;
		}
	}
}
