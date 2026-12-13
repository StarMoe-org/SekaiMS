using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct RoomInitialData
	{
		[global::MessagePack.KeyAttribute("CreateOption")]
		public RoomCreateOption createOption;

		[global::MessagePack.KeyAttribute("RoomProperty")]
		public DynamicPropertyPayload roomProperty;

		[global::MessagePack.KeyAttribute("PlayerProperty")]
		public DynamicPropertyPayload playerProperty;

		public override string ToString()
		{
			return $"=====RoomInitialData=====\ncreateOption: {createOption}\nroomProperty: {roomProperty}\nplayerProperty: {playerProperty}";
		}
	}
}
