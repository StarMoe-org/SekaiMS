using System;
using UnityEngine.Events;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeBlinkStateMixerBehaviour : MysekaiCharacterMixerBehaviour<ChangeBlinkStateClip>
	{
		private ChangeBlinkStateTrack track;

		private global::Sekai.Mysekai.NPCAvatarView NPCAvatarView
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

		public void Initialize(MysekaiCharacterTrackAsset<ChangeBlinkStateClip>.State state, ChangeBlinkStateTrack track)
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
			if (NPCAvatarView == null)
			{
				return null;
			}
			return NPCAvatarView;
		}

		public override void EnableProcess()
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
			if (!(nPCAvatarView == null))
			{
				nPCAvatarView.SetBlinkEnabled(blinkEnabled: true);
			}
		}

		public override void DisableProcess()
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
			if (!(nPCAvatarView == null))
			{
				nPCAvatarView.SetBlinkEnabled(blinkEnabled: false);
			}
		}
	}
}
