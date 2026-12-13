using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class EmoticonBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private EmoticonClip _clip;

		private int _characterUnitId;

		private global::Sekai.Mysekai.NPCAvatarView _view;

		private global::Sekai.Mysekai.NPCAvatarEmoticonPresenter _emoticonPresenter;

		private EmoticonTrack _track;

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!global::UnityEngine.Application.isPlaying || _clip == null)
			{
				return;
			}
			_view = _track.GetBindingCharacter();
			if (!(_view == null))
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_view.CharacterUnitId);
				global::Cysharp.Threading.Tasks.UniTask task;
				if (nPCAvatarPresenter != null)
				{
					task = nPCAvatarPresenter.ShowEmoticonAsync(_clip.EmoticonName, null, isPlaySE: true, default, isSendMultiplay: true, _clip.UseRootTransform);
				}
				else
				{
					_characterUnitId = _view.CharacterUnitId;
					_emoticonPresenter = new global::Sekai.Mysekai.NPCAvatarEmoticonPresenter();
					EmoticonClip clip = _clip;
					task = _emoticonPresenter.ShowEmoticonAsync(clip.EmoticonName, view: _view, useRootTransform: _clip.UseRootTransform, ct: default);
				}
				task.Forget();
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (!global::UnityEngine.Application.isPlaying)
			{
				return;
			}
			_view = _track.GetBindingCharacter();
			if (!(_view == null))
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(_view.CharacterUnitId);
				if (nPCAvatarPresenter == null)
				{
					_emoticonPresenter?.HideEmoticon().Forget();
				}
				else
				{
					nPCAvatarPresenter.HideEmoticonAsync().Forget();
				}
			}
		}

		public void SetClip(EmoticonClip emoticonClip)
		{
			_clip = emoticonClip;
		}

		public void SetTrack(EmoticonTrack track)
		{
			_track = track;
		}
	}
}
