using System.Collections.Generic;
using System.Linq;

namespace Sekai.Mysekai.Timeline
{
	public class FixtureTimelineData
	{
		public global::Sekai.Mysekai.NPCAvatarPresenter MainCharacter { get; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> ActionPresenters { get; }

		public NPCFixtureTimelineController Controller { get; }

		public FixtureTimelineData(global::Sekai.Mysekai.NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> presenters, NPCFixtureTimelineController controller)
		{
			MainCharacter = mainCharacter;
			ActionPresenters = presenters.ToList();
			Controller = controller;
		}
	}
}
