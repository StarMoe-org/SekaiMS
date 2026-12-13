using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct SyncTransformData : INetworkObjectSyncData
	{
		public const string KeyViewID = "ViewID";

		public const string KeyFlags = "Flags";

		public const string KeyPosition = "Position";

		public const string KeyRotate = "Rotate";

		public const string KeyScale = "Scale";

		public const string KeySpeed = "Speed";

		public const string KeyTurnSpeed = "TurnSpeed";

		public const string KeyBehavior = "B";

		public const byte BEHAVIOR_SMOOTH = 0;

		public const byte BEHAVIOR_WARP = 1;

		[global::MessagePack.KeyAttribute("ViewID")]
		public int viewId;

		[global::MessagePack.KeyAttribute("Flags")]
		public uint flags;

		[global::MessagePack.KeyAttribute("Position")]
		public Vec3D position;

		[global::MessagePack.KeyAttribute("Rotate")]
		public Vec4D rotate;

		[global::MessagePack.KeyAttribute("Scale")]
		public Vec3D scale;

		[global::MessagePack.KeyAttribute("Speed")]
		public Vec3D speed;

		[global::MessagePack.KeyAttribute("TurnSpeed")]
		public float turnSpeed;

		[global::MessagePack.KeyAttribute("B")]
		public byte behavior;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ViewId
		{
			get
			{
				return viewId;
			}
			set
			{
				viewId = value;
			}
		}

		public bool Set(SyncTransformData data)
		{
			int num = viewId;
			if (num == data.viewId)
			{
				flags = data.flags;
				position = data.position;
				rotate = data.rotate;
				scale = data.scale;
				speed = data.speed;
				turnSpeed = data.turnSpeed;
				behavior = data.behavior;
			}
			return num == data.viewId;
		}
	}
}
