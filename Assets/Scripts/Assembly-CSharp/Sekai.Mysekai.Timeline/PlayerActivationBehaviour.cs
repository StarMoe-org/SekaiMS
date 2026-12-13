using CP;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class PlayerActivationBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		public void Setup(global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playableDirector = playableDirector;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				global::Sekai.Mysekai.PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player != null && !(_playableDirector == null) && !(_playableDirector.time >= _playableDirector.duration))
				{
					player.PlayerAvatarView.SetVisible(isVisible: true);
				}
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			global::Sekai.Mysekai.PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null && !(_playableDirector == null) && !(_playableDirector.time >= _playableDirector.duration) && _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing)
			{
				player.PlayerAvatarView.SetVisible(isVisible: false);
			}
		}
	}
}
