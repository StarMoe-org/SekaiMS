using Sekai.Mysekai.Timeline;
using UnityEngine.Playables;

namespace Sekai.Mysekai
{
	public class ChangeLipSyncPresetBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Mysekai.Timeline.ChangeLipSyncPresetTrack _changeLipSyncPresetTrack;

		private global::Sekai.Mysekai.Timeline.ChangeLipSyncPresetClip _clip;

		private NPCAvatarView NpcAvatarView
		{
			get
			{
				if (_changeLipSyncPresetTrack == null)
				{
					return null;
				}
				return _changeLipSyncPresetTrack.GetBindingCharacter();
			}
		}

		public void Initialize(global::Sekai.Mysekai.Timeline.ChangeLipSyncPresetClip clip, global::Sekai.Mysekai.Timeline.ChangeLipSyncPresetTrack track)
		{
			_changeLipSyncPresetTrack = track;
			_clip = clip;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			NPCAvatarView nPCAvatarView = TryGetMaterialController();
			if (!(nPCAvatarView == null) && !(_clip == null) && _clip.IsChangeLipSyncPreset)
			{
				nPCAvatarView.ChangeLipSyncPattern(_clip.NpcAvatarLipSyncPatternName);
			}
		}

		private NPCAvatarView TryGetMaterialController()
		{
			if (NpcAvatarView == null)
			{
				return null;
			}
			return NpcAvatarView;
		}
	}
}
