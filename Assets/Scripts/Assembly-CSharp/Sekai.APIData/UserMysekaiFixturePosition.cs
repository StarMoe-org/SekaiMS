using MessagePack;
using Sekai.Mysekai;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiFixturePosition
	{
		[global::MessagePack.KeyAttribute("x")]
		public int x;

		[global::MessagePack.KeyAttribute("y")]
		public int y;

		[global::MessagePack.KeyAttribute("z")]
		public int z;

		public global::Sekai.Mysekai.GridPosition ToGridPosition()
		{
			int num = x;
			int num2 = y;
			int num3 = z;
			global::Sekai.Mysekai.GridPosition gridPosition = default;
			return new global::Sekai.Mysekai.GridPosition(num, num2, num3);
		}

		public UserMysekaiFixturePosition Clone()
		{
			UserMysekaiFixturePosition userMysekaiFixturePosition = new UserMysekaiFixturePosition();
			int num = x;
			int num2 = y;
			userMysekaiFixturePosition.x = num;
			userMysekaiFixturePosition.y = num2;
			userMysekaiFixturePosition.z = z;
			return userMysekaiFixturePosition;
		}
	}
}
