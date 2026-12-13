using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	public interface IFixtureTimelineView
	{
		global::Sekai.Mysekai.FixtureView ViewObject { get; }

		global::UnityEngine.Animator Animator { get; }
	}
}
