using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	public interface ITimelineNPCView
	{
		global::Sekai.Mysekai.NPCAvatarView NpcAvatarView { get; }

		global::UnityEngine.Animator Animator { get; }
	}
}
