using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RoomCreateOption
	{
		[global::MessagePack.KeyAttribute("MaxMembers")]
		public int maxMembers;

		[global::MessagePack.KeyAttribute("AllowEmpty")]
		public bool allowEmpty;

		[global::MessagePack.KeyAttribute("JoinRoom")]
		public bool joinRoom;

		[global::MessagePack.KeyAttribute("RoomTTL")]
		public int roomTtl;

		[global::MessagePack.KeyAttribute("Interval")]
		public int interval;

		[global::MessagePack.KeyAttribute("IsPrivate")]
		public bool isPrivate;

		public void SetupDefault()
		{
			maxMembers = 5;
			allowEmpty = false;
			joinRoom = true;
			roomTtl = 30;
			interval = 200;
			isPrivate = false;
		}

		public override string ToString()
		{
			object[] array = new object[6] { maxMembers, allowEmpty, joinRoom, roomTtl, interval, null };
			object obj = isPrivate;
			if (obj != null)
			{
				array[5] = obj;
				return string.Format("=====RoomCreateOption=====\nmaxMembers: {0}\nallowEmpty: {1}\njoinRoom: {2}\nroomTTL: {3}\ninterval: {4}\nisPrivate: {5}", array);
			}
			array[5] = obj;
			return string.Format("=====RoomCreateOption=====\nmaxMembers: {0}\nallowEmpty: {1}\njoinRoom: {2}\nroomTTL: {3}\ninterval: {4}\nisPrivate: {5}", array);
		}
	}
}
