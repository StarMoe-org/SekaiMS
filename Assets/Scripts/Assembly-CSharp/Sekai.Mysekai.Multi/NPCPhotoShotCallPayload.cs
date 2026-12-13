using CP.Realtime;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NPCPhotoShotCallPayload
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("cameraPosition")]
		public global::CP.Realtime.Vec3D cameraPosition;

		[global::MessagePack.KeyAttribute("seqNo")]
		public int seqNo;
	}
}
