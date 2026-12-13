using System;
using CP;
using UnityEngine.Events;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeEyePresetMixerBehaviour : MysekaiCharacterMixerBehaviour<ChangeEyePresetClip>
	{
		private ChangeEyePresetTrack track;

		private global::Sekai.Mysekai.NPCAvatarView NPCAvatarViewReference
		{
			get
			{
				if (track == null)
				{
					return null;
				}
				return track.GetBindingCharacter();
			}
		}

		public void Initialize(MysekaiCharacterTrackAsset<ChangeEyePresetClip>.State state, ChangeEyePresetTrack track)
		{
			this.track = track;
			base.state = state;
			global::System.Delegate obj = global::System.Delegate.Combine(enableProcessAction, new global::UnityEngine.Events.UnityAction(EnableProcess));
			if (obj is not null)
			{
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				enableProcessAction = obj as global::UnityEngine.Events.UnityAction;
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				enableProcessAction = null;
			}
			global::System.Delegate obj2 = global::System.Delegate.Combine(disableProcessAction, new global::UnityEngine.Events.UnityAction(DisableProcess));
			if (obj2 is not null)
			{
				if (!(obj2 is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				disableProcessAction = obj2 as global::UnityEngine.Events.UnityAction;
				if (!(obj2 is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				disableProcessAction = null;
			}
		}

		private global::Sekai.Mysekai.NPCAvatarView GetNPCAvatarView()
		{
			if (NPCAvatarViewReference == null)
			{
				return null;
			}
			return NPCAvatarViewReference;
		}

		public override void EnableProcess()
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
			if (!global::CP.GameObjectUtility.IsNull(nPCAvatarView))
			{
				ChangeEyePresetClip clip = state.Clip;
				global::Sekai.Mysekai.NPCAvatarEyeData[] eyeDataList = clip.EyeDataList;
				if (eyeDataList != null && eyeDataList.Length != 0)
				{
					nPCAvatarView.ChangeEyePattern(clip.NpcAvatarEyePatternName);
				}
			}
		}

		public override void DisableProcess()
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
			if (!global::CP.GameObjectUtility.IsNull(nPCAvatarView) && !(state.Clip == null))
			{
				nPCAvatarView.ChangeEyePattern(state.Clip.NpcAvatarEyePatternName);
			}
		}
	}
}
