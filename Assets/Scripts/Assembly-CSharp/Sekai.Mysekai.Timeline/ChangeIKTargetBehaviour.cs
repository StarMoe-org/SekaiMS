using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeIKTargetBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Mysekai.NPCAvatarView _view;

		private ChangeIKTargetTrack _track;

		private int _characterUnitId;

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			_view = _track.GetBindingCharacter();
			if (_view == null)
			{
				return;
			}
			_view.SetCharacterIsEnableIK(isOn: true);
			float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
			global::UnityEngine.Timeline.TimelineClip timelineClip = _track.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
			{
				float num = time;
				return clip.start < (double)num && clip.end > (double)time;
			});
			if (timelineClip != null)
			{
				global::UnityEngine.Object asset = timelineClip.asset;
				ChangeIKTargetClip changeIKTargetClip = ((asset is null) ? null : (asset as ChangeIKTargetClip));
				if (changeIKTargetClip == null)
				{
					return;
				}
				ChangeIKTargetType changeIKTargetType = changeIKTargetClip.ChangeIKTargetType;
				if ((uint)changeIKTargetType > 3u)
				{
					return;
				}
				switch (changeIKTargetType)
				{
				case ChangeIKTargetType.GameObject:
					SetIKTargetIfGameObject(changeIKTargetClip);
					return;
				case ChangeIKTargetType.Player:
					SetIKTargetIfPlayer(null);
					return;
				case ChangeIKTargetType.Character:
					SetIKTargetIfCharacter(changeIKTargetClip);
					return;
				}
			}
			_view.SetCharaIKTarget(null);
		}

		private void SetIKTargetIfNone(ChangeIKTargetClip clip)
		{
			_view.SetCharaIKTarget(null);
		}

		private void SetIKTargetIfPlayer(ChangeIKTargetClip clip)
		{
			global::Sekai.Mysekai.PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				_view.SetCharacterIsEnableIK(isOn: true);
				_view.SetCharaIKTarget(player.GetViewTransform());
			}
		}

		private void SetIKTargetIfCharacter(ChangeIKTargetClip clip)
		{
			int targetCharacterUnitId = clip.TargetCharacterUnitId;
			global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(targetCharacterUnitId);
			if (nPCAvatarPresenter != null)
			{
				_view.SetCharacterIsEnableIK(isOn: true);
				_view.SetCharaIKTarget(nPCAvatarPresenter.GetViewTransform());
			}
		}

		private void SetIKTargetIfGameObject(ChangeIKTargetClip clip)
		{
			if (!(clip.TargetGameObject.exposedName == null))
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = _track.PlayableDirector;
				global::UnityEngine.GameObject gameObject = clip.TargetGameObject.Resolve(playableDirector);
				bool flag = gameObject == null;
				global::Sekai.Mysekai.NPCAvatarView view = _view;
				global::UnityEngine.Transform charaIKTarget;
				if (flag)
				{
					charaIKTarget = null;
				}
				else
				{
					view.SetCharacterIsEnableIK(isOn: true);
					view = _view;
					charaIKTarget = gameObject.transform;
				}
				view.SetCharaIKTarget(charaIKTarget);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			_view = _track.GetBindingCharacter();
			if (!(_view == null))
			{
				_view.SetCharacterIsEnableIK(isOn: false);
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_view.CharacterUnitId);
				_view.SetCharacterIsEnableIK(isOn: false);
				nPCAvatarPresenter.SetIKTarget(null);
			}
		}

		public void SetTrack(ChangeIKTargetTrack track)
		{
			_track = track;
		}
	}
}
