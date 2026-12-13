using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiCustomFixturePhotoLayout
	{
		[global::MessagePack.KeyAttribute("position")]
		public UserMysekaiFixturePosition position;

		[global::MessagePack.KeyAttribute("rotation")]
		public int rotation;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureId")]
		public int mysekaiCustomFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiUniqueId")]
		public string mysekaiUniqueId;

		[global::MessagePack.KeyAttribute("userMysekaiPhotoSeq")]
		public int userMysekaiPhotoSeq;

		public UserMysekaiCustomFixturePhotoLayout()
		{
		}

		public UserMysekaiCustomFixturePhotoLayout(global::Sekai.Mysekai.FixtureController target)
		{
			position = global::Sekai.Mysekai.FieldUtility.ConvertPositionToWallPosition(target.LayoutData.LayoutType, target.GetGridPosition()).ToUserMysekaiFixturePosition();
			rotation = global::Sekai.Mysekai.MysekaiFixtureUtility.DirectionToRotation(target.FixtureDirection);
			mysekaiCustomFixtureId = target.CustomData.CustomFixtureId;
			userMysekaiPhotoSeq = target.CustomData.ResourceId;
			mysekaiUniqueId = target.UId.ToString();
		}

		public UserMysekaiCustomFixturePhotoLayout Clone()
		{
			UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout = new UserMysekaiCustomFixturePhotoLayout();
			userMysekaiCustomFixturePhotoLayout.position = position.Clone();
			int num = rotation;
			int num2 = mysekaiCustomFixtureId;
			userMysekaiCustomFixturePhotoLayout.rotation = num;
			userMysekaiCustomFixturePhotoLayout.mysekaiCustomFixtureId = num2;
			userMysekaiCustomFixturePhotoLayout.mysekaiUniqueId = mysekaiUniqueId;
			userMysekaiCustomFixturePhotoLayout.userMysekaiPhotoSeq = userMysekaiPhotoSeq;
			return userMysekaiCustomFixturePhotoLayout;
		}
	}
}
