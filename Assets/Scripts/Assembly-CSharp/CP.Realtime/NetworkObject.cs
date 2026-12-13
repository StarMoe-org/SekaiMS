using System.Collections.Generic;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NetworkObject
	{
		public const int TYPE_USER = 0;

		public const int TYPE_ROOM = 1;

		[global::MessagePack.KeyAttribute("ViewID")]
		public int viewId;

		[global::MessagePack.KeyAttribute("Type")]
		public byte type;

		[global::MessagePack.KeyAttribute("ObjectType")]
		public uint objectType;

		[global::MessagePack.KeyAttribute("Prefab")]
		public string prefab;

		[global::MessagePack.KeyAttribute("ObjectData")]
		public byte[] objectData;

		[global::MessagePack.KeyAttribute("Scenes")]
		public global::System.Collections.Generic.List<string> scenes;

		[global::MessagePack.KeyAttribute("OwnerUserID")]
		public string ownerUserId;

		[global::MessagePack.KeyAttribute("Position")]
		public Vec3D position;

		[global::MessagePack.KeyAttribute("Rotate")]
		public Vec4D rotate;

		[global::MessagePack.KeyAttribute("Scale")]
		public Vec3D scale;
	}
}
