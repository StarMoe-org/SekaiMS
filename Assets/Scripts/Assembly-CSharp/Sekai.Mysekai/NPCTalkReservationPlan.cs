using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class NPCTalkReservationPlan
	{
		public long PlanId { get; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> ReservedMembers { get; }

		public NPCTalkReservationPlan(long planId, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> reservedMembers)
		{
			PlanId = planId;
			ReservedMembers = ((reservedMembers == null) ? new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>() : new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>(reservedMembers));
		}
	}
}
