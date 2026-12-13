using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	public interface ITimelinePlayerView
	{
		global::Sekai.Mysekai.PlayerAvatarView ViewObject { get; }

		global::UnityEngine.Animator Animator { get; }
	}
}
