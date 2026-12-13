using CP.Realtime;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct MysekaiPhotoModeTripodSyncData
	{
		[global::MessagePack.KeyAttribute("0")]
		public bool isActive;

		[global::MessagePack.KeyAttribute("1")]
		public string userId;

		[global::MessagePack.KeyAttribute("2")]
		public global::CP.Realtime.Vec3D position;

		[global::MessagePack.KeyAttribute("3")]
		public global::CP.Realtime.Vec3D rotation;
	}
}
