using MessagePack;
using Sekai.Multiplay;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct LiveOtherActionData
	{
		[global::MessagePack.KeyAttribute(0)]
		public string UserId;

		[global::MessagePack.KeyAttribute(1)]
		public string UserName;

		[global::MessagePack.KeyAttribute(2)]
		public global::Sekai.Multiplay.ActionType ActionType;

		[global::MessagePack.KeyAttribute(3)]
		public int ActionId;

		[global::MessagePack.KeyAttribute(4)]
		public global::UnityEngine.Vector3 Vector;
	}
}
