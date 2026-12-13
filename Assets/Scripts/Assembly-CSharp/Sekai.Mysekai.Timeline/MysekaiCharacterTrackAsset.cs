using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Mysekai.NPCAvatarView))]
	public class MysekaiCharacterTrackAsset<TClip> : global::UnityEngine.Timeline.TrackAsset
	{
		public class State
		{
			public bool IsProcessClip { get; private set; }

			public TClip Clip { get; private set; }

			public void BeforeProcessTrack()
			{
				Clip = default;
				IsProcessClip = false;
			}

			public void OnProcessClip(TClip clip)
			{
				Clip = clip;
				IsProcessClip = true;
			}
		}

		protected State state = new State();
	}
}
