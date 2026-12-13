using System;
using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct NpcLeavePayload
	{
		public enum Type
		{
			None,
			BirthdayParty,
			MysekaiHousingCompetitionCapture
		}

		[global::MessagePack.KeyAttribute("type")]
		public int type;

		[global::MessagePack.IgnoreMemberAttribute]
		public Type LeaveType
		{
			get
			{
				System.Type typeFromHandle = typeof(Type);
				NpcLeavePayload npcLeavePayload = this;
				return (Type)((!global::System.Enum.IsDefined(typeFromHandle, npcLeavePayload.type)) ? default(NpcLeavePayload) : this).type;
			}
		}

		public NpcLeavePayload(Type type)
		{
			this.type = (int)type;
		}
	}
}
